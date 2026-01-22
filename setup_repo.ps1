param(
  [string]$RepoName = "jellyfin-plugin-menulinks",
  [ValidateSet("public","private","internal")][string]$Visibility = "public",
  [switch]$NoPush
)

$ErrorActionPreference = "Stop"
if (-not (Get-Command git -ErrorAction SilentlyContinue)) { throw "git not found. Install Git for Windows." }
if (-not (Get-Command gh -ErrorAction SilentlyContinue))  { throw "gh (GitHub CLI) not found. Install: winget install GitHub.cli" }
try { gh auth status | Out-Null } catch { throw "Run: gh auth login" }

if (-not (Test-Path .git)) {
  git init
  git add .
  git commit -m "Initial commit: Menu Links plugin (Jellyfin 10.11)"
}

if (-not $NoPush) {
  gh repo create $RepoName --$Visibility --source . --remote origin --push --description "Jellyfin plugin: configurable custom menu links"
} else {
  gh repo create $RepoName --$Visibility --source . --remote origin
  git push -u origin HEAD
}

Write-Host "Done. Repo created as: https://github.com/YOUR-ACCOUNT/$RepoName"