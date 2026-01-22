param([switch]$PackZip)

$ErrorActionPreference = "Stop"
Push-Location $PSScriptRoot

dotnet restore
dotnet build -c Release src\Jellyfin.Plugin.MenuLinks\Jellyfin.Plugin.MenuLinks.csproj

$dll = Join-Path $PSScriptRoot "src\Jellyfin.Plugin.MenuLinks\bin\Release\net9.0\Jellyfin.Plugin.MenuLinks.dll"
if (-not (Test-Path $dll)) { throw "Build produced no DLL at $dll" }

if ($PackZip) {
  $zip = Join-Path $PSScriptRoot "Jellyfin.Plugin.MenuLinks_10.11.zip"
  if (Test-Path $zip) { Remove-Item $zip -Force }
  Compress-Archive -Path $dll, (Join-Path $PSScriptRoot "meta.json"), (Join-Path $PSScriptRoot "icon.png") -DestinationPath $zip -Force
  Write-Host "Created $zip"
}

Pop-Location