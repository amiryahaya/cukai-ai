#!/usr/bin/env bash
# ==============================================================================
# CukaiAI — Rollback Script
# Rolls back to the previous deployed version.
#
# Usage:
#   bash infra/deploy/rollback.sh               # Rollback to previous version
#   bash infra/deploy/rollback.sh v1.1.0         # Rollback to specific version
# ==============================================================================

set -euo pipefail

# ── Configuration ────────────────────────────
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_ROOT="$(cd "${SCRIPT_DIR}/../.." && pwd)"
COMPOSE_FILE="-f ${PROJECT_ROOT}/docker-compose.yml -f ${PROJECT_ROOT}/infra/docker/docker-compose.prod.yml"
ENV_FILE="${PROJECT_ROOT}/.env"
VERSIONS_DIR="${PROJECT_ROOT}/.deploy-history"
HEALTH_URL="http://localhost/health"
MAX_RETRIES=20
RETRY_DELAY=5

CURRENT_VERSION=$(cat "${PROJECT_ROOT}/.deploy-version" 2>/dev/null || echo "unknown")

# ── Determine Rollback Target ────────────────
if [ -n "${1:-}" ]; then
    ROLLBACK_VERSION="$1"
    echo "Rolling back to specified version: ${ROLLBACK_VERSION}"
else
    # Find the previous version from deploy history
    if [ -f "${VERSIONS_DIR}/deploy-log.txt" ]; then
        # Get the second-to-last entry (previous deployment)
        ROLLBACK_VERSION=$(tail -2 "${VERSIONS_DIR}/deploy-log.txt" | head -1 | awk '{print $2}')
    fi

    if [ -z "${ROLLBACK_VERSION:-}" ] || [ "${ROLLBACK_VERSION}" = "${CURRENT_VERSION}" ]; then
        echo "ERROR: Cannot determine previous version for rollback."
        echo "Current version: ${CURRENT_VERSION}"
        echo ""
        echo "Available versions in deploy history:"
        cat "${VERSIONS_DIR}/deploy-log.txt" 2>/dev/null || echo "  No deploy history found"
        echo ""
        echo "Usage: bash infra/deploy/rollback.sh <version>"
        exit 1
    fi
fi

echo "=============================================="
echo "CukaiAI Rollback"
echo "=============================================="
echo "Current version:  ${CURRENT_VERSION}"
echo "Rollback target:  ${ROLLBACK_VERSION}"
echo "=============================================="

# ── Confirmation ─────────────────────────────
if [ -t 0 ]; then
    read -rp "Proceed with rollback? [y/N] " confirm
    if [ "${confirm}" != "y" ] && [ "${confirm}" != "Y" ]; then
        echo "Rollback cancelled."
        exit 0
    fi
fi

# ── Pull Rollback Images ────────────────────
echo ""
echo ">>> Pulling rollback images (version: ${ROLLBACK_VERSION})..."
export APP_VERSION="${ROLLBACK_VERSION}"
docker compose ${COMPOSE_FILE} --env-file "${ENV_FILE}" pull api frontend 2>/dev/null || {
    echo "WARNING: Could not pull images for version ${ROLLBACK_VERSION}."
    echo "Attempting to use locally cached images..."
}

# ── Deploy Rollback ──────────────────────────
echo ""
echo ">>> Deploying rollback version..."
docker compose ${COMPOSE_FILE} --env-file "${ENV_FILE}" up -d --no-build --remove-orphans
echo "  Services restarted with version: ${ROLLBACK_VERSION}"

# ── Update Version File ──────────────────────
echo "${ROLLBACK_VERSION}" > "${PROJECT_ROOT}/.deploy-version"
TIMESTAMP=$(date +%Y%m%d_%H%M%S)
echo "${TIMESTAMP} ${ROLLBACK_VERSION} (rollback from ${CURRENT_VERSION})" >> "${VERSIONS_DIR}/deploy-log.txt"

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
        echo "ERROR: Health check failed after rollback!"
        echo "Manual intervention required."
        echo ""
        echo "Container status:"
        docker compose ${COMPOSE_FILE} --env-file "${ENV_FILE}" ps
        echo ""
        echo "API logs:"
        docker compose ${COMPOSE_FILE} --env-file "${ENV_FILE}" logs --tail=50 api
        exit 1
    fi

    echo "  Waiting for health check (HTTP ${HTTP_CODE}), attempt ${i}/${MAX_RETRIES}..."
    sleep ${RETRY_DELAY}
done

# ── Summary ──────────────────────────────────
echo ""
echo "=============================================="
echo "Rollback successful!"
echo "=============================================="
echo "Rolled back: ${CURRENT_VERSION} -> ${ROLLBACK_VERSION}"
echo "Health:      ${HEALTH_URL} -> 200 OK"
echo ""
echo "Service status:"
docker compose ${COMPOSE_FILE} --env-file "${ENV_FILE}" ps --format "table {{.Name}}\t{{.Status}}\t{{.Ports}}"
echo "=============================================="
