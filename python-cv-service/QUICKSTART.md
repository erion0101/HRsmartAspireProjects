# Quick Start: HTTPS Python Service

## 🚀 Building the Service

**Good News:** Certificates are **automatically generated** during the Docker build process. No manual certificate generation required!

The Dockerfile will:
1. Install OpenSSL
2. Generate self-signed certificates automatically
3. Configure proper file permissions
4. Validate certificates exist before starting

### Optional: Pre-generate Certificates

If you want to generate certificates manually (e.g., for local testing outside Docker), you can still use the generation scripts:

### Step 1: Generate Certificates

**Windows (PowerShell):**
```powershell
.\generate-certs.ps1
```

**Linux/macOS:**
```bash
chmod +x generate-certs.sh
./generate-certs.sh
```

**Alternative (Python):**
```bash
pip install cryptography
python generate-certs.py
```

This creates:
- `certs/cert.pem` (Certificate)
- `certs/key.pem` (Private Key)

### Step 2: Verify Certificates

Ensure both files exist:
```powershell
Test-Path certs/cert.pem
Test-Path certs/key.pem
```

### Step 3: Build & Run

The Docker build will automatically:
1. Copy certificates into the container
2. Validate certificates exist
3. Start Uvicorn with HTTPS on port 8443

Run from Aspire AppHost:
```bash
dotnet run --project HRsmartAspireProject.AppHost
```

## ✅ Verification

### Health Check
```bash
# From host (with self-signed cert)
curl -k https://localhost:8443/health
```

### From ASP.NET Core
The service is automatically discoverable via Aspire at:
- `https://cv-python-service`

## 🔒 Security Reminders

- ⚠️ **Self-signed certs are for DEVELOPMENT ONLY**
- ⚠️ **Never commit `certs/key.pem` to git** (already in .gitignore)
- ⚠️ **Use CA-signed certificates in production**
- ⚠️ **Remove `DangerousAcceptAnyServerCertificateValidator` in production**

## 📚 More Information

See [HTTPS-SETUP.md](./HTTPS-SETUP.md) for detailed documentation.

