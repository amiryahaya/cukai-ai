#!/usr/bin/env bash
# ==============================================================================
# CukaiAI — PostgreSQL Backup Script
# Creates a compressed PostgreSQL backup and uploads to Hetzner Object Storage.
#
# Prerequisites:
#   - AWS CLI configured with Hetzner Object Storage credentials
#   - Docker running with cukai-postgres container
#
# Usage:
#   bash infra/deploy/backup.sh                  # Manual backup
#
# Cron (daily at 3 AM):
#   0 3 * * * /opt/cukai-ai/infra/deploy/backup.sh >> /var/log/cukai-backup.log 2>&1
# ==============================================================================

set -euo pipefail

# ── Configuration ────────────────────────────
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_ROOT="$(cd "${SCRIPT_DIR}/../.." && pwd)"
ENV_FILE="${PROJECT_ROOT}/.env"

# Load environment variables
if [ -f "${ENV_FILE}" ]; then
    set -a
    # shellcheck disable=SC1090
    source "${ENV_FILE}"
    set +a
fi

POSTGRES_CONTAINER="${POSTGRES_CONTAINER:-cukai-postgres}"
POSTGRES_DB="${POSTGRES_DB:-cukai_ai}"
POSTGRES_USER="${POSTGRES_USER:-cukai}"
BACKUP_DIR="${BACKUP_DIR:-/opt/cukai-ai/backups}"
S3_BUCKET="${S3_BUCKET:-cukai-backups}"
S3_ENDPOINT="${S3_ENDPOINT:-https://fsn1.your-objectstorage.com}"
RETENTION_DAYS="${RETENTION_DAYS:-30}"

TIMESTAMP=$(date +%Y%m%d_%H%M%S)
BACKUP_FILE="cukai_ai_${TIMESTAMP}.sql.gz"
BACKUP_PATH="${BACKUP_DIR}/${BACKUP_FILE}"

echo "=============================================="
echo "CukaiAI PostgreSQL Backup"
echo "=============================================="
echo "Timestamp:  ${TIMESTAMP}"
echo "Database:   ${POSTGRES_DB}"
echo "Container:  ${POSTGRES_CONTAINER}"
echo "Backup dir: ${BACKUP_DIR}"
echo "=============================================="

# ── Pre-flight Checks ───────────────────────
echo ""
echo ">>> Running pre-flight checks..."

if ! docker ps --format '{{.Names}}' | grep -q "^${POSTGRES_CONTAINER}$"; then
    echo "ERROR: PostgreSQL container '${POSTGRES_CONTAINER}' is not running"
    echo "Running containers:"
    docker ps --format "table {{.Names}}\t{{.Status}}"
    exit 1
fi

mkdir -p "${BACKUP_DIR}"
echo "  Pre-flight checks passed"

# ── Create Backup ────────────────────────────
echo ""
echo ">>> Creating PostgreSQL backup..."

docker exec "${POSTGRES_CONTAINER}" pg_dump \
    -U "${POSTGRES_USER}" \
    -d "${POSTGRES_DB}" \
    --no-owner \
    --no-privileges \
    --clean \
    --if-exists \
    --format=plain \
    | gzip > "${BACKUP_PATH}"

BACKUP_SIZE=$(du -sh "${BACKUP_PATH}" | cut -f1)
echo "  Backup created: ${BACKUP_FILE} (${BACKUP_SIZE})"

# ── Verify Backup ────────────────────────────
echo ""
echo ">>> Verifying backup integrity..."

if ! gzip -t "${BACKUP_PATH}" 2>/dev/null; then
    echo "ERROR: Backup file is corrupted"
    rm -f "${BACKUP_PATH}"
    exit 1
fi

# Check if backup has meaningful content (at least 1KB)
BACKUP_BYTES=$(stat -f%z "${BACKUP_PATH}" 2>/dev/null || stat -c%s "${BACKUP_PATH}" 2>/dev/null || echo "0")
if [ "${BACKUP_BYTES}" -lt 1024 ]; then
    echo "WARNING: Backup file is suspiciously small (${BACKUP_BYTES} bytes)"
fi

echo "  Backup verified: ${BACKUP_SIZE}, ${BACKUP_BYTES} bytes"

# ── Upload to Object Storage ────────────────
echo ""
echo ">>> Uploading to Hetzner Object Storage..."

if command -v aws &>/dev/null && [ -n "${AWS_ACCESS_KEY_ID:-}" ]; then
    aws s3 cp "${BACKUP_PATH}" \
        "s3://${S3_BUCKET}/postgres/${BACKUP_FILE}" \
        --endpoint-url "${S3_ENDPOINT}" \
        --quiet

    echo "  Uploaded to s3://${S3_BUCKET}/postgres/${BACKUP_FILE}"

    # ── Clean Up Remote Old Backups ──────────
    echo ""
    echo ">>> Cleaning up remote backups older than ${RETENTION_DAYS} days..."

    CUTOFF_DATE=$(date -d "-${RETENTION_DAYS} days" +%Y%m%d 2>/dev/null || date -v-"${RETENTION_DAYS}"d +%Y%m%d 2>/dev/null || echo "")

    if [ -n "${CUTOFF_DATE}" ]; then
        aws s3 ls "s3://${S3_BUCKET}/postgres/" \
            --endpoint-url "${S3_ENDPOINT}" 2>/dev/null \
            | while read -r line; do
                FILE_DATE=$(echo "${line}" | grep -oP 'cukai_ai_\K\d{8}' || echo "")
                FILE_NAME=$(echo "${line}" | awk '{print $NF}')
                if [ -n "${FILE_DATE}" ] && [ "${FILE_DATE}" -lt "${CUTOFF_DATE}" ]; then
                    echo "  Deleting old backup: ${FILE_NAME}"
                    aws s3 rm "s3://${S3_BUCKET}/postgres/${FILE_NAME}" \
                        --endpoint-url "${S3_ENDPOINT}" \
                        --quiet 2>/dev/null || true
                fi
            done
        echo "  Remote cleanup complete"
    fi
else
    echo "  WARNING: AWS CLI not configured or credentials missing."
    echo "  Backup stored locally only at: ${BACKUP_PATH}"
    echo "  Configure AWS_ACCESS_KEY_ID, AWS_SECRET_ACCESS_KEY, and install AWS CLI for remote backups."
fi

# ── Qdrant Snapshot Backup ─────────────────
echo ""
echo ">>> Creating Qdrant snapshot backup..."

QDRANT_HOST="${QDRANT_HOST:-localhost}"
QDRANT_PORT="${QDRANT_HTTP_PORT:-6333}"
QDRANT_BACKUP_FILE="cukai_qdrant_${TIMESTAMP}.snapshot.tar.gz"
QDRANT_BACKUP_PATH="${BACKUP_DIR}/${QDRANT_BACKUP_FILE}"

# Create snapshots for each collection
for COLLECTION in cukai-e-invoicing cukai-personal-tax cukai-business-tax; do
    SNAPSHOT_RESPONSE=$(curl -sf -X POST "http://${QDRANT_HOST}:${QDRANT_PORT}/collections/${COLLECTION}/snapshots" 2>/dev/null || echo "")
    if [ -n "${SNAPSHOT_RESPONSE}" ]; then
        echo "  Created snapshot for collection: ${COLLECTION}"
    else
        echo "  WARNING: Failed to snapshot collection: ${COLLECTION}"
    fi
done

# Download Qdrant full snapshot
FULL_SNAPSHOT=$(curl -sf -X POST "http://${QDRANT_HOST}:${QDRANT_PORT}/snapshots" 2>/dev/null || echo "")
if [ -n "${FULL_SNAPSHOT}" ]; then
    SNAPSHOT_NAME=$(echo "${FULL_SNAPSHOT}" | grep -oP '"name"\s*:\s*"\K[^"]+' || echo "")
    if [ -n "${SNAPSHOT_NAME}" ]; then
        curl -sf "http://${QDRANT_HOST}:${QDRANT_PORT}/snapshots/${SNAPSHOT_NAME}" -o "${QDRANT_BACKUP_PATH}" 2>/dev/null || true
        if [ -f "${QDRANT_BACKUP_PATH}" ]; then
            QDRANT_SIZE=$(du -sh "${QDRANT_BACKUP_PATH}" | cut -f1)
            echo "  Qdrant snapshot saved: ${QDRANT_BACKUP_FILE} (${QDRANT_SIZE})"

            # Upload to S3 if available
            if command -v aws &>/dev/null && [ -n "${AWS_ACCESS_KEY_ID:-}" ]; then
                aws s3 cp "${QDRANT_BACKUP_PATH}" \
                    "s3://${S3_BUCKET}/qdrant/${QDRANT_BACKUP_FILE}" \
                    --endpoint-url "${S3_ENDPOINT}" \
                    --quiet 2>/dev/null || true
                echo "  Uploaded to s3://${S3_BUCKET}/qdrant/${QDRANT_BACKUP_FILE}"
            fi
        fi
    fi
else
    echo "  WARNING: Qdrant snapshot creation failed — is Qdrant running?"
fi

# ── Clean Up Local Old Backups ───────────────
echo ""
echo ">>> Cleaning up local backups (keeping last 7)..."
cd "${BACKUP_DIR}" && ls -t cukai_ai_*.sql.gz 2>/dev/null | tail -n +8 | xargs rm -f 2>/dev/null || true
cd "${BACKUP_DIR}" && ls -t cukai_qdrant_*.snapshot.tar.gz 2>/dev/null | tail -n +8 | xargs rm -f 2>/dev/null || true
LOCAL_COUNT=$(ls -1 "${BACKUP_DIR}"/cukai_ai_*.sql.gz "${BACKUP_DIR}"/cukai_qdrant_*.snapshot.tar.gz 2>/dev/null | wc -l)
echo "  Local backups remaining: ${LOCAL_COUNT}"

# ── Summary ──────────────────────────────────
echo ""
echo "=============================================="
echo "Backup complete!"
echo "=============================================="
echo "File:    ${BACKUP_FILE}"
echo "Size:    ${BACKUP_SIZE}"
echo "Local:   ${BACKUP_PATH}"
if command -v aws &>/dev/null && [ -n "${AWS_ACCESS_KEY_ID:-}" ]; then
    echo "Remote:  s3://${S3_BUCKET}/postgres/${BACKUP_FILE}"
fi
echo "=============================================="
