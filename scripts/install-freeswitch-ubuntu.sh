#!/usr/bin/env bash
set -euo pipefail

if [[ "${EUID}" -ne 0 ]]; then
  echo "Run as root or with sudo."
  exit 1
fi

apt-get update
apt-get install -y curl gnupg2 ca-certificates lsb-release

echo "Native FreeSWITCH installation varies by repository availability."
echo "Recommended MVP path: docker compose up -d freeswitch"
echo "Enable ESL with listen-ip 0.0.0.0, port 8021, and a strong password in event_socket.conf.xml."
