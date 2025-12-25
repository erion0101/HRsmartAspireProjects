## python-cv-service (FastAPI)

**⚠️ HTTPS-Only Service:** This service runs exclusively over HTTPS (TLS). No HTTP endpoints are available.

### Endpoints
- `GET /health` — Aspire health probe (HTTPS)
- `POST /api/cv-job/match` — CV–Job matching & scoring (HTTPS)

### Setup
1. **Generate certificates** (required before building):
   ```powershell
   .\generate-certs.ps1  # Windows
   # OR
   ./generate-certs.sh   # Linux/macOS
   ```
2. **Build Docker image** (certificates are copied into container)
3. **Service runs on port 8443** (HTTPS)

See [HTTPS-SETUP.md](./HTTPS-SETUP.md) for detailed setup instructions.

### Request shape (from .NET)

.NET serializes `byte[]` to JSON as **base64 string** by default, so `Cv.CvFile` becomes a base64 value.

Example:

```json
{
  "companyDescription": "We build HR software...",
  "title": "Backend Engineer",
  "departamentiName": "Engineering",
  "jobTypeName": "Full-time",
  "roleDescription": "Build APIs and services.",
  "requirements": "C#, ASP.NET Core, SQL, Docker",
  "accountability": "Own features end-to-end",
  "preferredQualifications": "Kubernetes, Azure",
  "benefits": "Remote, medical",
  "cv": {
    "cvFile": "BASE64_HERE",
    "fileName": "john-doe.pdf",
    "fileType": ".pdf"
  }
}
```

### Response shape

```json
{
  "matchScore": 78.9,
  "matchedKeywords": ["asp.net", "docker"],
  "missingKeywords": ["kubernetes"],
  "summary": "good match (78.9%). Matched keywords: ... Missing keywords: ..."
}
```


