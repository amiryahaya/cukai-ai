#!/usr/bin/env bash
# ==============================================================================
# CukaiAI — Deployment Script
# Pulls latest images, runs docker-compose up, and performs health checks.
#
# Usage:
#   bash infra/deploy/deploy.sh                  # Deploy latest
#   bash infra/deploy/deploy.sh v1.2.0           # Deploy specific version
#   APP_VERSION=v1.2.0 bash infra/deploy/deploy.sh
# ==============================================================================

set -euo pipefail

# ── Configuration ────────────────────────────
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_ROOT="$(cd "${SCRIPT_DIR}/../.." && pwd)"
APP_VERSION="${1:-${APP_VERSION:-latest}}"
COMPOSE_FILE="-f ${PROJECT_ROOT}/docker-compose.yml -f ${PROJECT_ROOT}/infra/docker/docker-compose.prod.yml"
ENV_FILE="${PROJECT_ROOT}/.env"
HEALTH_URL="http://localhost/health"
MAX_RETRIES=30
RETRY_DELAY=5
VERSIONS_DIR="${PROJECT_ROOT}/.deploy-history"

echo "=============================================="
echo "CukaiAI Deployment"
echo "=============================================="
echo "Version:      ${APP_VERSION}"
echo "Project root: ${PROJECT_ROOT}"
echo "=============================================="

# ── Pre-flight Checks ───────────────────────
echo ""
echo ">>> Running pre-flight checks..."

if [ ! -f "${ENV_FILE}" ]; then
    echo "ERROR: .env file not found at ${ENV_FILE}"
    echo "Copy .env.production.example to .env and fill in secrets."
    exit 1
fi

if ! command -v docker &>/dev/null; then
    echo "ERROR: Docker is not installed"
    exit 1
fi

if ! docker compose version &>/dev/null; then
    echo "ERROR: Docker Compose is not available"
    exit 1
fi

echo "  Pre-flight checks passed"

# ── Save Current State for Rollback ──────────
echo ""
echo ">>> Saving current state for rollback..."
mkdir -p "${VERSIONS_DIR}"

TIMESTAMP=$(date +%Y%m%d_%H%M%S)
CURRENT_VERSION=$(cat "${PROJECT_ROOT}/.deploy-version" 2>/dev/null || echo "unknown")

# Save current image tags
docker compose ${COMPOSE_FILE} --env-file "${ENV_FILE}" ps --format json > "${VERSIONS_DIR}/state_${TIMESTAMP}.json" 2>/dev/null || true
echo "${CURRENT_VERSION}" > "${VERSIONS_DIR}/version_${TIMESTAMP}.txt"
echo "  Saved state: ${CURRENT_VERSION} -> ${VERSIONS_DIR}/version_${TIMESTAMP}.txt"

# ── Pull Images ──────────────────────────────
echo ""
echo ">>> Pulling Docker images (version: ${APP_VERSION})..."
export APP_VERSION
docker compose ${COMPOSE_FILE} --env-file "${ENV_FILE}" pull api frontend
echo "  Images pulled"

# ── Run Database Migrations ──────────────────
echo ""
echo ">>> Running EF Core migrations..."
docker compose ${COMPOSE_FILE} --env-file "${ENV_FILE}" up -d postgres redis qdrant
sleep 5  # Wait for DB to be ready
docker compose ${COMPOSE_FILE} --env-file "${ENV_FILE}" run --rm api \
    dotnet ef database update --project /app 2>/dev/null || {
    echo "  WARNING: EF Core migration failed or not available — manual migration may be needed"
}
echo "  Database migrations complete"

# ── Deploy ───────────────────────────────────
echo ""
echo ">>> Starting services..."
docker compose ${COMPOSE_FILE} --env-file "${ENV_FILE}" up -d --no-build --remove-orphans
echo "  Services started"

# ── Record Deployed Version ──────────────────
echo "${APP_VERSION}" > "${PROJECT_ROOT}/.deploy-version"
echo "${TIMESTAMP} ${APP_VERSION}" >> "${VERSIONS_DIR}/deploy-log.txt"

# ── Health Check ─────────────────────────────
echo ""
echo ">>> Running health checks..."

for i in $(seq 1 ${MAX_RETRIES}); do
    HTTP_CODE=$(curl -sf -o /dev/null -w "%{http_code}" "${HEALTH_URL}" 2>/dev/null || echo "000")

    if [ "${HTTP_CODE}" = "200" ]; then
        echo "  Health check passed (attempt ${i}/${MAX_RETRIES})"
        break
    fi

    if [ "${i}" -eq "${MAX_RETRIES}" ]; then
        echo ""
        echo "ERROR: Health check failed after ${MAX_RETRIES} attempts"
        echo "Checking container status..."
        docker compose ${COMPOSE_FILE} --env-file "${ENV_FILE}" ps
        echo ""
        echo "Recent API logs:"
        docker compose ${COMPOSE_FILE} --env-file "${ENV_FILE}" logs --tail=50 api
        echo ""
        echo "Run 'bash infra/deploy/rollback.sh' to rollback"
        exit 1
    fi

    echo "  Waiting for health check (HTTP ${HTTP_CODE}), attempt ${i}/${MAX_RETRIES}..."
    sleep ${RETRY_DELAY}
done

# ── Clean Up ─────────────────────────────────
echo ""
echo ">>> Cleaning up old Docker images..."
docker image prune -f --filter "until=48h" 2>/dev/null || true

# Keep only last 10 deployment states
cd "${VERSIONS_DIR}" && ls -t version_*.txt 2>/dev/null | tail -n +11 | xargs rm -f 2>/dev/null || true
cd "${VERSIONS_DIR}" && ls -t state_*.json 2>/dev/null | tail -n +11 | xargs rm -f 2>/dev/null || true

# ── Summary ──────────────────────────────────
echo ""
echo "=============================================="
echo "Deployment successful!"
echo "=============================================="
echo "Version:  ${APP_VERSION}"
echo "Health:   ${HEALTH_URL} -> 200 OK"
echo ""
echo "Service status:"
docker compose ${COMPOSE_FILE} --env-file "${ENV_FILE}" ps --format "table {{.Name}}\t{{.Status}}\t{{.Ports}}"
echo "=============================================="
