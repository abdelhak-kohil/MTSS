#!/usr/bin/env bash
set -euo pipefail

CERT_DIR="$(cd "$(dirname "$0")/.." && pwd)/nginx/certs"
mkdir -p "$CERT_DIR"

openssl req -x509 -nodes -days 365 -newkey rsa:2048 \
  -keyout "$CERT_DIR/mtss.key" \
  -out "$CERT_DIR/mtss.crt" \
  -subj "/CN=mtss.local/O=MTSS Lab/C=FR" \
  -addext "subjectAltName=DNS:localhost,DNS:mtss.local,IP:127.0.0.1"

chmod 600 "$CERT_DIR/mtss.key"
echo "Certificats TLS locaux generes dans $CERT_DIR"
