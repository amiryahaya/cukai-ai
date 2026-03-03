#!/usr/bin/env bash
# ==============================================================================
# CukaiAI — Initial Hetzner CPX31 Server Setup
# Target: Ubuntu 24.04 LTS on Hetzner CPX31 (4 vCPU, 8GB RAM, 80GB SSD)
#
# This script:
#   1. Creates a non-root deploy user
#   2. Configures SSH hardening
#   3. Installs Docker and Docker Compose
#   4. Sets up UFW firewall
#   5. Configures swap space
#   6. Installs certbot for SSL
#   7. Creates application directory structure
#
# Usage (run as root on fresh server):
#   curl -sSL https://raw.githubusercontent.com/cukai-ai/cukai-ai/main/infra/deploy/setup-server.sh | bash
#   — or —
#   scp setup-server.sh root@<server-ip>:~/ && ssh root@<server-ip> bash setup-server.sh
# ==============================================================================

set -euo pipefail

# ── Configuration ────────────────────────────
DEPLOY_USER="${DEPLOY_USER:-deploy}"
APP_DIR="/opt/cukai-ai"
DOMAIN="${DOMAIN:-cukai.ai}"
SWAP_SIZE="4G"

echo "=============================================="
echo "CukaiAI Server Setup — Hetzner CPX31"
echo "=============================================="
echo "Deploy user: ${DEPLOY_USER}"
echo "App directory: ${APP_DIR}"
echo "Domain: ${DOMAIN}"
echo "Swap size: ${SWAP_SIZE}"
echo "=============================================="

# ── 1. System Updates ────────────────────────
echo ""
echo ">>> Updating system packages..."
apt-get update -qq
DEBIAN_FRONTEND=noninteractive apt-get upgrade -y -qq

# ── 2. Create Deploy User ────────────────────
echo ""
echo ">>> Creating deploy user: ${DEPLOY_USER}..."
if ! id "${DEPLOY_USER}" &>/dev/null; then
    adduser --disabled-password --gecos "" "${DEPLOY_USER}"
    usermod -aG sudo "${DEPLOY_USER}"
    echo "${DEPLOY_USER} ALL=(ALL) NOPASSWD:ALL" > "/etc/sudoers.d/${DEPLOY_USER}"
    chmod 0440 "/etc/sudoers.d/${DEPLOY_USER}"

    # Copy SSH authorized keys from root
    mkdir -p "/home/${DEPLOY_USER}/.ssh"
    cp /root/.ssh/authorized_keys "/home/${DEPLOY_USER}/.ssh/authorized_keys" 2>/dev/null || true
    chown -R "${DEPLOY_USER}:${DEPLOY_USER}" "/home/${DEPLOY_USER}/.ssh"
    chmod 700 "/home/${DEPLOY_USER}/.ssh"
    chmod 600 "/home/${DEPLOY_USER}/.ssh/authorized_keys" 2>/dev/null || true
    echo "  User ${DEPLOY_USER} created with sudo access"
else
    echo "  User ${DEPLOY_USER} already exists"
fi

# ── 3. SSH Hardening ─────────────────────────
echo ""
echo ">>> Hardening SSH configuration..."
SSHD_CONFIG="/etc/ssh/sshd_config"
cp "${SSHD_CONFIG}" "${SSHD_CONFIG}.backup"

# Disable root login and password authentication
sed -i 's/#\?PermitRootLogin.*/PermitRootLogin no/' "${SSHD_CONFIG}"
sed -i 's/#\?PasswordAuthentication.*/PasswordAuthentication no/' "${SSHD_CONFIG}"
sed -i 's/#\?PubkeyAuthentication.*/PubkeyAuthentication yes/' "${SSHD_CONFIG}"
sed -i 's/#\?MaxAuthTries.*/MaxAuthTries 3/' "${SSHD_CONFIG}"

systemctl restart sshd
echo "  SSH hardened: root login disabled, password auth disabled"

# ── 4. Install Docker ────────────────────────
echo ""
echo ">>> Installing Docker..."
if ! command -v docker &>/dev/null; then
    apt-get install -y -qq ca-certificates curl gnupg
    install -m 0755 -d /etc/apt/keyrings
    curl -fsSL https://download.docker.com/linux/ubuntu/gpg | gpg --dearmor -o /etc/apt/keyrings/docker.gpg
    chmod a+r /etc/apt/keyrings/docker.gpg

    echo "deb [arch=$(dpkg --print-architecture) signed-by=/etc/apt/keyrings/docker.gpg] https://download.docker.com/linux/ubuntu $(. /etc/os-release && echo "${VERSION_CODENAME}") stable" \
        > /etc/apt/sources.list.d/docker.list

    apt-get update -qq
    apt-get install -y -qq docker-ce docker-ce-cli containerd.io docker-buildx-plugin docker-compose-plugin

    # Add deploy user to docker group
    usermod -aG docker "${DEPLOY_USER}"
    systemctl enable docker
    systemctl start docker
    echo "  Docker installed: $(docker --version)"
else
    echo "  Docker already installed: $(docker --version)"
fi

# ── 5. Configure UFW Firewall ────────────────
echo ""
echo ">>> Configuring UFW firewall..."
apt-get install -y -qq ufw

ufw default deny incoming
ufw default allow outgoing
ufw allow 22/tcp comment "SSH"
ufw allow 80/tcp comment "HTTP"
ufw allow 443/tcp comment "HTTPS"

# Enable without prompt
echo "y" | ufw enable
ufw status verbose
echo "  Firewall configured: SSH, HTTP, HTTPS allowed"

# ── 6. Configure Swap ────────────────────────
echo ""
echo ">>> Configuring ${SWAP_SIZE} swap space..."
if ! swapon --show | grep -q "/swapfile"; then
    fallocate -l "${SWAP_SIZE}" /swapfile
    chmod 600 /swapfile
    mkswap /swapfile
    swapon /swapfile

    # Make persistent
    if ! grep -q "/swapfile" /etc/fstab; then
        echo "/swapfile none swap sw 0 0" >> /etc/fstab
    fi

    # Optimize swap settings for a server
    sysctl vm.swappiness=10
    echo "vm.swappiness=10" >> /etc/sysctl.conf
    sysctl vm.vfs_cache_pressure=50
    echo "vm.vfs_cache_pressure=50" >> /etc/sysctl.conf

    echo "  Swap configured: ${SWAP_SIZE}"
else
    echo "  Swap already configured"
fi

# ── 7. Install Certbot ──────────────────────
echo ""
echo ">>> Installing Certbot for Let's Encrypt SSL..."
apt-get install -y -qq certbot
echo "  Certbot installed: $(certbot --version 2>&1)"
echo ""
echo "  To obtain SSL certificate, run:"
echo "    certbot certonly --standalone -d ${DOMAIN} --agree-tos -m admin@${DOMAIN}"
echo ""
echo "  For auto-renewal, a systemd timer is already enabled by default."

# ── 8. Create Application Directory ─────────
echo ""
echo ">>> Creating application directory structure..."
mkdir -p "${APP_DIR}"
mkdir -p "${APP_DIR}/backups"
mkdir -p "/var/www/certbot"

chown -R "${DEPLOY_USER}:${DEPLOY_USER}" "${APP_DIR}"
echo "  App directory created: ${APP_DIR}"

# ── 9. Install Useful Utilities ──────────────
echo ""
echo ">>> Installing utilities..."
apt-get install -y -qq \
    htop \
    jq \
    unzip \
    logrotate \
    fail2ban

# Configure fail2ban
systemctl enable fail2ban
systemctl start fail2ban
echo "  Utilities installed: htop, jq, unzip, logrotate, fail2ban"

# ── 10. Configure Log Rotation ───────────────
echo ""
echo ">>> Configuring Docker log rotation..."
cat > /etc/docker/daemon.json << 'DOCKER_CONF'
{
  "log-driver": "json-file",
  "log-opts": {
    "max-size": "10m",
    "max-file": "5"
  }
}
DOCKER_CONF
systemctl restart docker
echo "  Docker log rotation configured"

# ── Summary ──────────────────────────────────
echo ""
echo "=============================================="
echo "Server setup complete!"
echo "=============================================="
echo ""
echo "Next steps:"
echo "  1. Log in as deploy user:  ssh ${DEPLOY_USER}@<server-ip>"
echo "  2. Clone the repository:   cd ${APP_DIR} && git clone <repo-url> ."
echo "  3. Obtain SSL certificate:  sudo certbot certonly --standalone -d ${DOMAIN}"
echo "  4. Copy .env.production.example to .env and fill in secrets"
echo "  5. Run deploy:              bash infra/deploy/deploy.sh"
echo ""
echo "Server specs: Hetzner CPX31 (4 vCPU, 8GB RAM, 80GB SSD)"
echo "Swap: ${SWAP_SIZE} | Firewall: SSH+HTTP+HTTPS | SSH: key-only"
echo "=============================================="
