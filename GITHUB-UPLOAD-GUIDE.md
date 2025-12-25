# GitHub Upload Guide for HRsmartAspireProject

This guide will walk you through uploading your project to GitHub step by step.

## Prerequisites

1. **Git installed** - Download from https://git-scm.com/downloads
2. **GitHub account** - Create at https://github.com/signup
3. **GitHub CLI (optional)** - For easier authentication: https://cli.github.com/

---

## Step 1: Create a GitHub Repository

### Option A: Using GitHub Website

1. Go to https://github.com/new
2. **Repository name**: `HRsmartAspireProject` (or your preferred name)
3. **Description**: "HR Smart Aspire Project - .NET Aspire application with Python CV matching microservice"
4. **Visibility**: Choose **Private** (recommended) or **Public**
5. **DO NOT** initialize with README, .gitignore, or license (we already have files)
6. Click **"Create repository"**

### Option B: Using GitHub CLI

```powershell
gh repo create HRsmartAspireProject --private --description "HR Smart Aspire Project - .NET Aspire application with Python CV matching microservice"
```

---

## Step 2: Initialize Git Repository (if not already done)

Open PowerShell in your project root directory:

```powershell
# Navigate to project root
cd C:\Users\TECHCOM\source\repos\HRsmartAspireProject

# Initialize git repository
git init

# Set your name and email (if not already configured)
git config user.name "Your Name"
git config user.email "your.email@example.com"
```

---

## Step 3: Add All Files to Git

```powershell
# Add all files (respects .gitignore)
git add .

# Check what will be committed
git status
```

**Important**: The `.gitignore` file will automatically exclude:
- Build artifacts (`bin/`, `obj/`)
- Python virtual environment (`venv/`)
- Certificates (`certs/`, `*.pem`)
- IDE files (`.vs/`, `.vscode/`)
- Logs and temporary files

---

## Step 4: Create Initial Commit

```powershell
# Create your first commit
git commit -m "Initial commit: HRsmartAspireProject with Python CV matching service"
```

---

## Step 5: Connect to GitHub Remote

Replace `YOUR_USERNAME` with your GitHub username:

```powershell
# Add GitHub remote (replace YOUR_USERNAME with your actual GitHub username)
git remote add origin https://github.com/YOUR_USERNAME/HRsmartAspireProject.git

# Verify remote was added
git remote -v
```

**Alternative (SSH)**:
```powershell
git remote add origin git@github.com:YOUR_USERNAME/HRsmartAspireProject.git
```

---

## Step 6: Push to GitHub

```powershell
# Push to GitHub (first time)
git branch -M main
git push -u origin main
```

**If prompted for credentials:**
- **Username**: Your GitHub username
- **Password**: Use a **Personal Access Token** (not your GitHub password)
  - Create token: https://github.com/settings/tokens
  - Select scopes: `repo` (full control of private repositories)

---

## Step 7: Verify Upload

1. Go to your GitHub repository: `https://github.com/YOUR_USERNAME/HRsmartAspireProject`
2. Verify all files are present
3. Check that sensitive files are NOT included (certificates, `.env`, etc.)

---

## Future Updates

After making changes to your code:

```powershell
# Check what changed
git status

# Add changed files
git add .

# Commit changes
git commit -m "Description of your changes"

# Push to GitHub
git push
```

---

## Important Security Notes

### ✅ Files that SHOULD be committed:
- Source code (`.cs`, `.py`, `.razor`, etc.)
- Configuration files (`appsettings.json`, `requirements.txt`, `Dockerfile`)
- Project files (`.csproj`, `.sln`)
- Documentation (`.md` files)

### ❌ Files that should NOT be committed (already in .gitignore):
- Certificates (`certs/`, `*.pem`, `*.key`)
- Secrets (`appsettings.Development.json` with connection strings)
- Build artifacts (`bin/`, `obj/`)
- Virtual environments (`venv/`)
- IDE settings (`.vs/`, `.vscode/`)

### 🔒 Before pushing, verify:
1. No certificates in the repository
2. No connection strings with passwords
3. No API keys or secrets
4. No user-specific files

---

## Troubleshooting

### Error: "remote origin already exists"
```powershell
git remote remove origin
git remote add origin https://github.com/YOUR_USERNAME/HRsmartAspireProject.git
```

### Error: "Authentication failed"
- Use Personal Access Token instead of password
- Or set up SSH keys: https://docs.github.com/en/authentication/connecting-to-github-with-ssh

### Error: "Large files detected"
- GitHub has a 100MB file size limit
- If you have large files, use Git LFS:
  ```powershell
  git lfs install
  git lfs track "*.largefile"
  ```

### Want to exclude more files?
- Edit `.gitignore` file in the root directory
- Add patterns for files you want to exclude

---

## Quick Reference Commands

```powershell
# Check status
git status

# Add all changes
git add .

# Commit changes
git commit -m "Your commit message"

# Push to GitHub
git push

# Pull latest changes
git pull

# View commit history
git log

# Create a new branch
git checkout -b feature-branch-name

# Switch branches
git checkout main
```

---

## Next Steps

1. ✅ Repository created on GitHub
2. ✅ Code pushed successfully
3. 📝 Consider adding a `README.md` with project description
4. 🔒 Review repository settings for security
5. 👥 Add collaborators if needed (Settings → Collaborators)

---

## Need Help?

- **Git Documentation**: https://git-scm.com/doc
- **GitHub Guides**: https://guides.github.com/
- **GitHub Support**: https://support.github.com/

