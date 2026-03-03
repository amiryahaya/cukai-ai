# CukaiAI Operations Runbook

**Last updated:** 2026-03-03
**Target server:** Hetzner CPX31 (4 vCPU, 8GB RAM, 80GB SSD)
**Domain:** cukai.ai

---

## Table of Contents

1. [Server Access](#1-server-access)
2. [Deployment Procedures](#2-deployment-procedures)
3. [Monitoring Dashboards](#3-monitoring-dashboards)
4. [Common Issues and Fixes](#4-common-issues-and-fixes)
5. [Backup and Restore](#5-backup-and-restore)
6. [Scaling Guide](#6-scaling-guide)
7. [Emergency Procedures](#7-emergency-procedures)
8. [Service Architecture](#8-service-architecture)

---

## 1. Server Access

### SSH Access

```bash
# Production server
ssh deploy@<PRODUCTION_IP> -p 22

# Using SSH config (~/.ssh/config)
Host cukai-prod
    HostName <PRODUCTION_IP>
    User deploy
    Port 22
    IdentityFile ~/.ssh/cukai_deploy_key
```

### Application Directory

```
/opt/cukai-ai/                    # Project root
  ├── .env                        # Production secrets (not in git)
  ├── .deploy-version             # Currently deployed version
  ├── .deploy-history/            # Deployment log and rollback states
  ├── backups/                    # Local PostgreSQL backups
  ├── docker-compose.yml          # Base infrastructure services
  ├── infra/docker/docker-compose.prod.yml  # Full production stack
  └── infra/deploy/               # Deployment scripts
```

### Docker Commands

```bash
# View all running containers
docker compose -f docker-compose.yml -f infra/docker/docker-compose.prod.yml ps

# View logs for a specific service
docker compose -f docker-compose.yml -f infra/docker/docker-compose.prod.yml logs --tail=100 -f api

# Enter a container shell
docker exec -it cukai-api /bin/bash
docker exec -it cukai-postgres psql -U cukai -d cukai_ai

# Restart a single service
docker compose -f docker-compose.yml -f infra/docker/docker-compose.prod.yml restart api
```

---

## 2. Deployment Procedures

### Automatic Deployment (CD Pipeline)

Deployments are triggered automatically when code is pushed to the `main` branch:

1. GitHub Actions builds and pushes Docker images to GHCR
2. SSH into production server
3. Pull new images
4. `docker compose up -d`
5. Health check (up to 12 retries, 5s interval)
6. Automatic rollback on health check failure

Monitor at: `https://github.com/<org>/cukai-ai/actions`

### Manual Deployment

```bash
cd /opt/cukai-ai

# Deploy latest
bash infra/deploy/deploy.sh

# Deploy specific version
bash infra/deploy/deploy.sh v1.2.0
```

### Rollback

```bash
cd /opt/cukai-ai

# Rollback to previous version
bash infra/deploy/rollback.sh

# Rollback to specific version
bash infra/deploy/rollback.sh v1.1.0

# Check deployment history
cat .deploy-history/deploy-log.txt
```

### SSL Certificate Renewal

Certbot auto-renewal is enabled via systemd timer. To manually renew:

```bash
# Test renewal
sudo certbot renew --dry-run

# Force renewal
sudo certbot renew --force-renewal

# Restart nginx to pick up new certs
docker compose -f docker-compose.yml -f infra/docker/docker-compose.prod.yml restart nginx
```

---

## 3. Monitoring Dashboards

### Health Endpoint

```bash
# Local health check
curl -s http://localhost/health | jq .

# External health check
curl -s https://cukai.ai/health | jq .
```

Expected response:
```json
{
  "Status": "Healthy",
  "PostgreSQL": "Healthy",
  "Redis": "Healthy",
  "Qdrant": "Healthy"
}
```

### Sentry Error Tracking

- **Backend errors:** Sentry project dashboard (configured via `SENTRY_DSN` env var)
- **Frontend errors:** Sentry project dashboard (configured via `NEXT_PUBLIC_SENTRY_DSN` env var)
- Alert rules: Configure in Sentry for error spikes, new issue types

### Resource Monitoring

```bash
# Server resource usage
htop

# Docker container resource usage
docker stats

# Disk usage
df -h

# Docker disk usage
docker system df
```

### Log Monitoring

```bash
# All service logs
docker compose -f docker-compose.yml -f infra/docker/docker-compose.prod.yml logs --tail=100 -f

# API logs only
docker compose -f docker-compose.yml -f infra/docker/docker-compose.prod.yml logs --tail=100 -f api

# Nginx access logs
docker exec cukai-nginx tail -f /var/log/nginx/access.log

# Nginx error logs
docker exec cukai-nginx tail -f /var/log/nginx/error.log

# Search for errors in API logs
docker compose -f docker-compose.yml -f infra/docker/docker-compose.prod.yml logs api | grep -i error
```

### Load Testing

```bash
# Smoke test (quick sanity check)
k6 run infra/load-tests/smoke-test.js

# Load test (50 concurrent users)
k6 run infra/load-tests/load-test.js

# Stress test (20 concurrent uploads)
k6 run infra/load-tests/stress-test.js

# Test against staging
BASE_URL=https://staging.cukai.ai k6 run infra/load-tests/smoke-test.js
```

---

## 4. Common Issues and Fixes

### API Not Responding (502/504)

**Symptoms:** Nginx returns 502 Bad Gateway or 504 Gateway Timeout.

**Diagnosis:**
```bash
# Check if API container is running
docker ps | grep cukai-api

# Check API logs
docker compose -f docker-compose.yml -f infra/docker/docker-compose.prod.yml logs --tail=50 api

# Check API health
docker exec cukai-api curl -sf http://localhost:8080/health
```

**Fix:**
```bash
# Restart API
docker compose -f docker-compose.yml -f infra/docker/docker-compose.prod.yml restart api

# If OOM killed, check memory
docker inspect cukai-api | jq '.[0].State.OOMKilled'
```

### Database Connection Failures

**Symptoms:** API logs show `Npgsql.NpgsqlException` or connection timeouts.

**Diagnosis:**
```bash
# Check PostgreSQL container
docker ps | grep cukai-postgres

# Check PostgreSQL logs
docker compose -f docker-compose.yml -f infra/docker/docker-compose.prod.yml logs --tail=50 postgres

# Test connection
docker exec cukai-postgres pg_isready -U cukai -d cukai_ai
```

**Fix:**
```bash
# Restart PostgreSQL
docker compose -f docker-compose.yml -f infra/docker/docker-compose.prod.yml restart postgres

# If disk full
df -h
docker system prune -f
```

### Redis Connection Failures

**Symptoms:** Rate limiting or session issues.

```bash
# Check Redis
docker exec cukai-redis redis-cli -a ${REDIS_PASSWORD} ping

# Check Redis memory
docker exec cukai-redis redis-cli -a ${REDIS_PASSWORD} info memory

# Flush if needed (CAUTION: clears all sessions)
docker exec cukai-redis redis-cli -a ${REDIS_PASSWORD} FLUSHALL
```

### SSL Certificate Expired

**Symptoms:** Browser shows certificate warning, HTTPS connections fail.

```bash
# Check certificate expiry
echo | openssl s_client -servername cukai.ai -connect cukai.ai:443 2>/dev/null | openssl x509 -noout -dates

# Renew certificate
sudo certbot renew

# Restart nginx
docker compose -f docker-compose.yml -f infra/docker/docker-compose.prod.yml restart nginx
```

### Disk Space Full

**Symptoms:** Services fail to write, PostgreSQL stops accepting writes.

```bash
# Check disk usage
df -h
du -sh /opt/cukai-ai/*
du -sh /var/lib/docker/*

# Clean up Docker (safe — only removes dangling images, NOT named volumes)
docker image prune -f
# WARNING: Do NOT use "docker system prune --volumes" — it deletes named volumes
# including PostgreSQL data. Only prune images and build cache.

# Clean old backups
ls -la /opt/cukai-ai/backups/
# Keep only recent backups
cd /opt/cukai-ai/backups && ls -t | tail -n +8 | xargs rm -f
```

### Rate Limiting (429 Too Many Requests)

**Symptoms:** Users receive 429 responses.

Nginx rate limits:
- General: 10 req/s per IP (burst 20)
- API: 20 req/s per IP (burst 40)
- Auth: 5 req/s per IP (burst 10)
- Upload: 2 req/s per IP (burst 5)

**Temporary fix:** Increase limits in `infra/nginx/nginx.conf` and restart nginx.

---

## 5. Backup and Restore

### Automated Backups

Cron job runs daily at 3 AM:
```bash
# Edit crontab
crontab -e

# Add this line
0 3 * * * /opt/cukai-ai/infra/deploy/backup.sh >> /var/log/cukai-backup.log 2>&1
```

### Manual Backup

```bash
cd /opt/cukai-ai
bash infra/deploy/backup.sh
```

### Restore from Backup

```bash
# List available backups
ls -la /opt/cukai-ai/backups/

# Restore from local backup
gunzip -c /opt/cukai-ai/backups/cukai_ai_20260303_030000.sql.gz | \
  docker exec -i cukai-postgres psql -U cukai -d cukai_ai

# Restore from remote backup
aws s3 cp s3://cukai-backups/postgres/cukai_ai_20260303_030000.sql.gz /tmp/ \
  --endpoint-url https://fsn1.your-objectstorage.com
gunzip -c /tmp/cukai_ai_20260303_030000.sql.gz | \
  docker exec -i cukai-postgres psql -U cukai -d cukai_ai
```

### Backup Verification

```bash
# List remote backups
aws s3 ls s3://cukai-backups/postgres/ --endpoint-url https://fsn1.your-objectstorage.com

# Check backup file integrity
gunzip -t /opt/cukai-ai/backups/cukai_ai_*.sql.gz
```

---

## 6. Scaling Guide

### Current Resource Allocation (Hetzner CPX31)

| Service    | CPU Limit | Memory Limit | CPU Reserved | Memory Reserved |
|------------|-----------|-------------|-------------|-----------------|
| API        | 2.0       | 1536M       | 0.5         | 512M            |
| Frontend   | 1.0       | 512M        | 0.25        | 128M            |
| PostgreSQL | 2.0       | 2G          | 0.5         | 512M            |
| Redis      | 1.0       | 256M        | 0.25        | 64M             |
| Qdrant     | 2.0       | 2G          | 0.5         | 512M            |
| Nginx      | 0.5       | 128M        | 0.1         | 64M             |
| **Total**  | **8.5**   | **6.4G**    | **2.1**     | **1.8G**        |

### Vertical Scaling (upgrade server)

When you hit resource limits:

1. **CPX31 -> CPX41** (8 vCPU, 16GB RAM, 160GB SSD)
   - Increase API memory to 2G, PostgreSQL to 4G, Qdrant to 4G
   - Edit resource limits in `infra/docker/docker-compose.prod.yml`

2. **CPX41 -> CPX51** (16 vCPU, 32GB RAM, 240GB SSD)
   - Add API replicas (requires load balancer configuration)

### Horizontal Scaling (when needed)

1. **Separate database server:** Move PostgreSQL to a dedicated Hetzner server or managed database
2. **Separate Qdrant server:** Move Qdrant to dedicated instance when vector DB grows
3. **CDN for static assets:** Add Cloudflare or Hetzner CDN in front of nginx
4. **API replicas:** Scale API containers with `docker compose up --scale api=3`

### Database Scaling

```bash
# Check database size
docker exec cukai-postgres psql -U cukai -d cukai_ai -c "SELECT pg_size_pretty(pg_database_size('cukai_ai'));"

# Check table sizes
docker exec cukai-postgres psql -U cukai -d cukai_ai -c "
SELECT schemaname, tablename,
       pg_size_pretty(pg_total_relation_size(schemaname||'.'||tablename)) AS size
FROM pg_tables
WHERE schemaname = 'public'
ORDER BY pg_total_relation_size(schemaname||'.'||tablename) DESC
LIMIT 20;
"
```

---

## 7. Emergency Procedures

### Complete Service Outage

1. **Check server is reachable:**
   ```bash
   ping <PRODUCTION_IP>
   ssh deploy@<PRODUCTION_IP>
   ```

2. **Check all services:**
   ```bash
   docker compose -f docker-compose.yml -f infra/docker/docker-compose.prod.yml ps
   docker compose -f docker-compose.yml -f infra/docker/docker-compose.prod.yml logs --tail=50
   ```

3. **Restart all services:**
   ```bash
   docker compose -f docker-compose.yml -f infra/docker/docker-compose.prod.yml down
   docker compose -f docker-compose.yml -f infra/docker/docker-compose.prod.yml --env-file .env up -d
   ```

4. **If server is unresponsive:** Use Hetzner Cloud Console to access via VNC or reboot.

### Data Corruption

1. **Stop API immediately** to prevent further writes:
   ```bash
   docker compose -f docker-compose.yml -f infra/docker/docker-compose.prod.yml stop api frontend
   ```

2. **Assess damage:**
   ```bash
   docker exec cukai-postgres psql -U cukai -d cukai_ai -c "SELECT count(*) FROM users;"
   ```

3. **Restore from backup** (see Section 5).

4. **Restart services:**
   ```bash
   docker compose -f docker-compose.yml -f infra/docker/docker-compose.prod.yml --env-file .env up -d
   ```

### Security Incident

1. **Isolate:** Block all traffic except SSH:
   ```bash
   sudo ufw default deny incoming
   sudo ufw allow 22/tcp
   sudo ufw reload
   ```

2. **Assess:** Check logs for unauthorized access:
   ```bash
   docker compose -f docker-compose.yml -f infra/docker/docker-compose.prod.yml logs api | grep -i "unauthorized\|forbidden\|401\|403"
   sudo journalctl -u sshd | tail -50
   ```

3. **Rotate credentials:**
   - Rotate JWT secret in `.env`
   - Rotate database password in `.env`
   - Rotate API keys (Claude, Sentry)
   - Restart all services

4. **Re-enable traffic:**
   ```bash
   sudo ufw allow 80/tcp
   sudo ufw allow 443/tcp
   sudo ufw reload
   ```

### High Memory / OOM Kills

```bash
# Check which container was OOM killed
docker inspect --format='{{.Name}} OOMKilled={{.State.OOMKilled}}' $(docker ps -aq)

# Check system memory
free -h
cat /proc/meminfo

# Clear Redis cache if needed
docker exec cukai-redis redis-cli -a ${REDIS_PASSWORD} FLUSHALL

# Restart the killed service
docker compose -f docker-compose.yml -f infra/docker/docker-compose.prod.yml restart <service>
```

---

## 8. Service Architecture

```
Internet
    |
    v
[Nginx :443/:80]  <-- SSL termination, rate limiting, gzip
    |
    +-----> [Frontend :3000]   <-- Next.js (landing, dashboard, forms)
    |
    +-----> [API :8080]        <-- .NET 10 (auth, documents, chat, forms)
                |
                +-----> [PostgreSQL :5432]  <-- Users, documents, audit logs
                +-----> [Redis :6379]       <-- Sessions, rate limiting, cache
                +-----> [Qdrant :6334]      <-- Vector DB (knowledge base)
```

### Ports (Internal Only in Production)

| Service    | Internal Port | External Port |
|------------|--------------|--------------|
| Nginx      | 80, 443      | 80, 443      |
| API        | 8080         | None          |
| Frontend   | 3000         | None          |
| PostgreSQL | 5432         | None          |
| Redis      | 6379         | None          |
| Qdrant     | 6333, 6334   | None          |

### Environment Variables Reference

See `.env.production.example` in the project root for all required environment variables.
