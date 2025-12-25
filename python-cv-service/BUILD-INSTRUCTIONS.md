# Docker Build Instructions

## Problem: Aspire Build Timeout

If you're experiencing "context deadline exceeded" errors when building through Aspire, the Docker build is taking too long due to large package downloads (PyTorch ~500MB+, sentence-transformers, etc.).

## Solution: Pre-build the Image

Pre-build the Docker image manually, then Aspire will use the existing image instead of building it.

### Step 1: Build the Image Manually

```bash
cd python-cv-service
docker build -t cv-python-service:latest .
```

This may take 10-15 minutes on first build (downloading large packages). Subsequent builds will be faster due to Docker layer caching.

### Step 2: Verify the Image

```bash
docker images | grep cv-python-service
```

You should see the image listed.

### Step 3: Run Aspire

Now when you run your Aspire application, it will use the pre-built image instead of trying to build it, avoiding the timeout.

```bash
# From your AppHost directory
dotnet run
```

## Alternative: Build with Increased Timeout

If you prefer to build through Aspire, you can increase Docker's build timeout, but this requires modifying Aspire/Docker configuration which is more complex.

## Troubleshooting

### Build Still Fails

If the manual build also fails or times out:

1. **Check your internet connection** - Large packages need stable connection
2. **Use a faster network** - PyTorch download is ~500MB
3. **Build during off-peak hours** - Package repositories may be slower during peak times

### Image Not Found

If Aspire still tries to build:

1. Make sure the image name matches: `cv-python-service:latest`
2. Check Docker is running: `docker ps`
3. Verify image exists: `docker images cv-python-service`

### First Request Slow

The first API request will be slower (~30-60 seconds) as models download:
- spaCy English model (~13MB)
- sentence-transformers model (~90MB)

This is normal and expected. Subsequent requests will be fast.

