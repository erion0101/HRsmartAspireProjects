#!/bin/bash
# Generate self-signed certificates for local development using OpenSSL
# WARNING: These certificates are for DEVELOPMENT ONLY.
# DO NOT use in production.

set -e

CERT_DIR="certs"
mkdir -p "$CERT_DIR"

echo "Generating self-signed certificate for cv-python-service..."

# Generate private key
openssl genrsa -out "$CERT_DIR/key.pem" 2048

# Generate certificate signing request and self-signed certificate
openssl req -new -x509 -key "$CERT_DIR/key.pem" -out "$CERT_DIR/cert.pem" -days 365 \
    -subj "/C=US/ST=Development/L=Local/O=HRsmartAspireProject/CN=cv-python-service" \
    -addext "subjectAltName=DNS:localhost,DNS:cv-python-service,IP:127.0.0.1"

echo "✅ Certificates generated successfully!"
echo "   - $CERT_DIR/cert.pem"
echo "   - $CERT_DIR/key.pem"
echo ""
echo "⚠️  WARNING: These are self-signed certificates for DEVELOPMENT ONLY!"

