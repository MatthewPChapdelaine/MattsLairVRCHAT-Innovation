# GitHub Codespaces Development Environment

## Overview
This configuration enables cloud-based development for Matt's Lair VRChat project using GitHub Codespaces.

## Quick Start

1. **Open in Codespaces**
   - Click "Code" → "Codespaces" → "Create codespace on main"
   - Wait for environment to build (5-10 minutes)

2. **Install Extensions**
   - C# (OmniSharp) - Auto-installed
   - GitHub Copilot - Auto-installed (if enabled)
   - Unity Tools - Manual install recommended

3. **Start Development**
   ```bash
   # Install dependencies
   dotnet restore
   
   # Verify project
   ls -la Assets/
   ```

## What's Included

### Preinstalled Tools
- .NET SDK 8.0
- Python 3.x (for build scripts)
- Git with LFS
- VS Code with extensions

### Project Structure
All Unity project files are accessible:
- Scripts editing (C#/UdonSharp)
- Prefab documentation
- Material configurations
- Build scripts

## Limitations

### Unity Editor
- Unity Editor **cannot run** directly in Codespaces (GUI required)
- Use Codespaces for:
  - Script editing
  - Documentation
  - Configuration files
  - Version control
  - Code review

- Use local Unity for:
  - Scene editing
  - Prefab creation
  - Material setup
  - Building/testing
  - VRChat upload

## Workflow

### Recommended Hybrid Workflow

1. **Script Development (Codespaces)**
   ```bash
   # Edit UdonSharp scripts
   code Assets/Scripts/Udon/NewFeature.cs
   
   # Commit changes
   git add .
   git commit -m "Add: New feature script"
   git push
   ```

2. **Unity Work (Local)**
   ```bash
   # Pull changes
   git pull
   
   # Open Unity, test scripts
   # Build and upload to VRChat
   ```

3. **Documentation (Codespaces)**
   ```bash
   # Update docs
   code README.md
   
   # Push updates
   git push
   ```

## Configuration

### devcontainer.json
Located at `.devcontainer/devcontainer.json`:

```json
{
  "name": "Matt's Lair VRChat",
  "image": "mcr.microsoft.com/devcontainers/dotnet:1-8.0-bookworm",
  "features": {
    "ghcr.io/devcontainers/features/dotnet:1": {},
    "ghcr.io/devcontainers/features/python:1": {}
  },
  "postCreateCommand": "dotnet restore",
  "customizations": {
    "vscode": {
      "extensions": [
        "ms-dotnettools.csharp",
        "github.copilot",
        "unity.unity-debug"
      ]
    }
  }
}
```

### Custom Commands

Add to `.devcontainer/devcontainer.json`:

```json
{
  "postStartCommand": "git config --global core.autocrlf input",
  "remoteUser": "vscode"
}
```

## Tips & Tricks

### 1. Sync with Local
```bash
# In Codespaces, push often
git push

# Locally, pull before Unity work
git pull
```

### 2. Script Testing
```bash
# Check syntax
dotnet build MattsLair.sln

# Or use VS Code tasks
# Terminal → Run Task → Build
```

### 3. Documentation Updates
- Edit markdown files in Codespaces
- Preview with VS Code markdown preview
- Commit and push

### 4. Collaboration
```bash
# Share Codespace with team (if enabled)
# Code → Share Codespace
```

## Performance

### Storage
- Codespaces includes 32GB storage
- Monitor with: `df -h`
- Clean build artifacts: `rm -rf Library/ Temp/`

### Compute
- 2 cores, 4GB RAM (free tier)
- Adequate for script editing
- Not sufficient for Unity Editor

## Cost Optimization

### Free Tier Limits
- 60 hours/month free (with GitHub account)
- 15GB storage
- Auto-stops after 30 minutes idle

### Best Practices
- Stop Codespace when not in use
- Delete when project inactive
- Use for targeted tasks (scripts, docs)
- Do heavy Unity work locally

## Troubleshooting

### Extensions Not Loading
```bash
# Reinstall extensions
code --install-extension ms-dotnettools.csharp
```

### Git Issues
```bash
# Reset credentials
gh auth login
```

### Out of Storage
```bash
# Clean Unity build artifacts
rm -rf Library/ Temp/ obj/
```

### Slow Performance
- Close unused tabs
- Restart Codespace
- Use local for heavy tasks

## Alternative: Remote Development

### SSH into Local Unity Machine
```bash
# From Codespaces, SSH to local dev machine
ssh user@your-local-machine

# Run Unity CLI commands
/Applications/Unity/Hub/Editor/2022.3.42f1/Unity.app/Contents/MacOS/Unity \
  -quit -batchmode -projectPath ~/MattsLair
```

## CI/CD Integration

### GitHub Actions
```yaml
# .github/workflows/udon-compile.yml
name: Compile UdonSharp

on: [push, pull_request]

jobs:
  compile:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      - uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '8.0.x'
      - run: dotnet restore
      - run: dotnet build
```

## Resources

- [GitHub Codespaces Docs](https://docs.github.com/en/codespaces)
- [Dev Containers](https://containers.dev/)
- [Unity Cloud Build](https://unity.com/products/cloud-build)
- [VRChat SDK Docs](https://docs.vrchat.com/)

## Support

Issues with Codespaces setup:
- GitHub Issues: Technical problems
- Discussions: Questions and tips
- Twitter @dd1_of_x: Quick help

---

**Develop anywhere, proliferate everywhere.**
