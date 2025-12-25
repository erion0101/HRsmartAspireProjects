# Generate self-signed certificates for local development using OpenSSL
# WARNING: These certificates are for DEVELOPMENT ONLY.
# DO NOT use in production.

$ErrorActionPreference = "Stop"

$certDir = "certs"
New-Item -ItemType Directory -Force -Path $certDir | Out-Null

Write-Host "Generating self-signed certificate for cv-python-service..."

# Check if OpenSSL is available
$opensslPath = Get-Command openssl -ErrorAction SilentlyContinue
if (-not $opensslPath) {
    Write-Host "❌ OpenSSL not found. Please install OpenSSL or use generate-certs.py with cryptography module."
    Write-Host "   You can install OpenSSL via:"
    Write-Host "   - Chocolatey: choco install openssl"
    Write-Host "   - Or download from: https://slproweb.com/products/Win32OpenSSL.html"
    exit 1
}

# Generate private key
openssl genrsa -out "$certDir\key.pem" 2048

# Generate self-signed certificate
openssl req -new -x509 -key "$certDir\key.pem" -out "$certDir\cert.pem" -days 365 `
    -subj "/C=US/ST=Development/L=Local/O=HRsmartAspireProject/CN=cv-python-service" `
    -addext "subjectAltName=DNS:localhost,DNS:cv-python-service,IP:127.0.0.1"

Write-Host "✅ Certificates generated successfully!"
Write-Host "   - $certDir\cert.pem"
Write-Host "   - $certDir\key.pem"
Write-Host ""
Write-Host "⚠️  WARNING: These are self-signed certificates for DEVELOPMENT ONLY!"

