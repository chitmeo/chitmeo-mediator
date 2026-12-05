# Releasing ChitMeo.Mediator to NuGet.org

## Before releasing

1. Update `<Version>` in `src/ChitMeo.Mediator/ChitMeo.Mediator.csproj` (keep it in sync with your release tag).
2. Confirm the package metadata and `README.md` are up to date (the project packs `README.md` into the package).
3. Restore, build, and run tests locally to ensure everything passes.

---

## Option 1: Automated Release via GitHub Actions (Recommended)

The repository is configured with **NuGet Trusted Publishing (OIDC)**. Pushing a `v*.*.*` tag automatically builds, packs, pushes the package to NuGet.org, and creates a GitHub Release.

### One-time prerequisites
* **GitHub Secret:** `NUGET_USER` is set to your NuGet.org **username** (not email) under *Settings > Secrets and variables > Actions*.
* **NuGet.org Policy:** A Trusted Publishing policy is configured on NuGet.org pointing to this repository and workflow file.

### Release steps
1. Merge your feature branch into `main` and push to GitHub:
   ```bash
   git checkout main
   git pull origin main
   ```
2. Create and push a version tag matching `v*.*.*` (replace `1.2.2` with your target version):
   ```bash
   git tag v1.2.2
   git push origin v1.2.2
   ```
3. Monitor the workflow run in the **Actions** tab on GitHub.

---

## Option 2: Manual Release via CLI

Use this method if you need to publish directly from your local machine using a NuGet API key.

1. Clean old artifacts and pack the project (automatically uses `<Version>` from `.csproj`):
   ```powershell
   Remove-Item .\artifacts\*.nupkg -ErrorAction SilentlyContinue

   dotnet pack src/ChitMeo.Mediator/ChitMeo.Mediator.csproj `
     --configuration Release `
     --output .\artifacts
   ```

2. Push the generated package to NuGet.org:
   ```powershell
   dotnet nuget push ".\artifacts\ChitMeo.Mediator.*.nupkg" `
     --api-key YOUR_API_KEY `
     --source https://nuget.org
   ```
