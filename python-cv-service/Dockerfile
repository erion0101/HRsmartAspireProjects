FROM python:3.12-slim AS base

ENV PYTHONDONTWRITEBYTECODE=1 \
    PYTHONUNBUFFERED=1

WORKDIR /app

FROM base AS builder
RUN python -m venv /opt/venv
ENV PATH="/opt/venv/bin:$PATH"
# Copy requirements first for better Docker layer caching
COPY requirements.txt .
# Upgrade pip and install dependencies
# Split installation to improve caching and reduce timeout risk
# Install base dependencies first
RUN pip install --upgrade pip setuptools wheel
# Install core dependencies (without NLP libraries first)
RUN pip install --no-cache-dir fastapi==0.115.6 uvicorn[standard]==0.34.0 pydantic==2.10.3 pypdf==5.1.0 python-docx==1.1.2 cryptography
# Install numpy and scikit-learn (required by NLP libraries)
RUN pip install --no-cache-dir numpy>=1.26.4 scikit-learn>=1.5.1
# Install CPU-only PyTorch first (smaller than full PyTorch, ~200MB vs ~500MB)
RUN pip install --no-cache-dir --extra-index-url https://download.pytorch.org/whl/cpu "torch>=2.0.0,<3.0.0"
# Install spaCy (model will be downloaded lazily at runtime if not present)
RUN pip install --no-cache-dir "spacy>=3.8.7"
# Install sentence-transformers last (uses CPU PyTorch, model downloads at runtime)
RUN pip install --no-cache-dir "sentence-transformers>=2.7.0"

FROM base AS final
ENV PATH="/opt/venv/bin:$PATH"
COPY --from=builder /opt/venv /opt/venv

# Copy application code
COPY app ./app

# Install OpenSSL (for certificate generation) and curl (for healthcheck)
# Generate self-signed certificates during build (DEVELOPMENT ONLY)
# WARNING: In production, copy proper CA-signed certificates instead
RUN apt-get update -qq && \
    apt-get install -y --no-install-recommends openssl curl && \
    rm -rf /var/lib/apt/lists/* && \
    mkdir -p /app/certs && \
    openssl genrsa -out /app/certs/key.pem 2048 && \
    openssl req -new -x509 -key /app/certs/key.pem -out /app/certs/cert.pem -days 365 \
        -subj "/C=US/ST=Development/L=Local/O=HRsmartAspireProject/CN=cv-python-service" \
        -addext "subjectAltName=DNS:localhost,DNS:cv-python-service,IP:127.0.0.1" && \
    chmod 600 /app/certs/key.pem && \
    chmod 644 /app/certs/cert.pem && \
    echo "✅ Self-signed certificates generated (DEVELOPMENT ONLY)"

# Expose HTTPS port (8443)
# DO NOT expose port 80 or 8000 - this service is HTTPS-only
EXPOSE 8443

# Healthcheck using HTTPS (with -k to accept self-signed certs)
HEALTHCHECK --interval=10s --timeout=3s --retries=5 \
    CMD curl -kfsS https://localhost:8443/health || exit 1

# Start Uvicorn with HTTPS/TLS enabled
# --ssl-certfile and --ssl-keyfile enable HTTPS at the application level
CMD ["uvicorn", "app.main:app", \
     "--host", "0.0.0.0", \
     "--port", "8443", \
     "--ssl-certfile", "/app/certs/cert.pem", \
     "--ssl-keyfile", "/app/certs/key.pem"]


