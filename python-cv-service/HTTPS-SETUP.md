# HTTPS Setup for Python CV Service

This service runs **HTTPS-only** (no HTTP fallback). TLS is handled at the application level using Uvicorn's built-in SSL support.

## 🔐 Certificate Generation

### Option 1: Using OpenSSL (Recommended)

**Windows:**
```powershell
.\generate-certs.ps1
```

**Linux/macOS:**
```bash
chmod +x generate-certs.sh
./generate-certs.sh
```

**Prerequisites:**
- OpenSSL must be installed
- Windows: Install via Chocolatey (`choco install openssl`) or download from [Win32OpenSSL](https://slproweb.com/products/Win32OpenSSL.html)

### Option 2: Using Python (Alternative)

```bash
pip install cryptography
python generate-certs.py
```

## 📁 Certificate Structure

After generation, you should have:
```
python-cv-service/
├── certs/
│   ├── cert.pem    (Certificate)
│   └── key.pem     (Private Key)
```

## ⚠️ Development vs Production

### Development (Current Setup)
- **Self-signed certificates** are used
- Certificates are generated locally
- ASP.NET Core HttpClient is configured to **accept self-signed certs** (dev only)
- **DO NOT use in production!**

### Production Requirements
1. **Use CA-signed certificates** from a trusted Certificate Authority
2. **Remove** the `DangerousAcceptAnyServerCertificateValidator` from ApiService
3. **Store certificates securely** (not in Docker image, use secrets management)
4. **Rotate certificates** regularly
5. **Use proper certificate validation** in HttpClient

## 🔧 Configuration

### FastAPI/Uvicorn
The service starts with HTTPS using:
```bash
uvicorn app.main:app \
  --host 0.0.0.0 \
  --port 8443 \
  --ssl-certfile /app/certs/cert.pem \
  --ssl-keyfile /app/certs/key.pem
```

### Docker
- Port **8443** is exposed (HTTPS)
- Ports **80** and **8000** are **NOT** exposed
- Certificates are copied into container at build time

### Aspire AppHost
```csharp
var cvPythonService = builder.AddDockerfile("cv-python-service", ...)
    .WithHttpsEndpoint(targetPort: 8443)
    .WithHttpHealthCheck("/health");
```

### ASP.NET Core HttpClient
```csharp
// Development: Accepts self-signed certs
if (builder.Environment.IsDevelopment())
{
    handler.ServerCertificateCustomValidationCallback =
        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
}
// Production: Uses default certificate validation
```

## 🧪 Testing

### Health Check
```bash
# With self-signed cert (development)
curl -k https://localhost:8443/health

# Expected response:
# {"status":"ok","https":true,"certificates":"ok","port":8443}
```

### From ASP.NET Core
The service is discoverable via Aspire service discovery at:
- `https://cv-python-service` (service name resolution)

## 🔒 Security Notes

1. **Never commit private keys** to version control
2. **Use .gitignore** to exclude `certs/key.pem`
3. **Rotate certificates** before expiration
4. **Monitor certificate expiration** dates
5. **Use proper CA certificates** in production

## 📝 Troubleshooting

### Certificate Not Found Error
```
❌ TLS certificates not found!
```
**Solution:** Run certificate generation script and ensure `certs/` directory contains both files.

### Certificate Validation Failed
```
System.Net.Http.HttpRequestException: The SSL connection could not be established
```
**Solution:** Ensure `DangerousAcceptAnyServerCertificateValidator` is configured in development, or use proper CA-signed certificates.

### Port Already in Use
```
Error: Port 8443 is already in use
```
**Solution:** Change the port in Dockerfile CMD and AppHost.cs, or stop the conflicting service.

