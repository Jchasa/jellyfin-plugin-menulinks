param(
  [Parameter(Mandatory=$true)][string]$Version  # e.g., v1.0.0
)
$ErrorActionPreference = "Stop"
if (-not (Get-Command gh -ErrorAction SilentlyContinue))  { throw "gh (GitHub CLI) not found. Install via winget install GitHub.cli" }
.\build.ps1 -PackZip
$zip = Join-Path $PSScriptRoot "Jellyfin.Plugin.MenuLinks_10.11.zip"
if (-not (Test-Path $zip)) { throw "Build/pack failed. ZIP not found: $zip" }
$md5 = (Get-FileHash $zip -Algorithm MD5).Hash
gh release create $Version $zip --title $Version --notes "MD5: $md5"
Write-Host "Release $Version created."