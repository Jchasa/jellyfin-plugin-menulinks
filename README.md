# Jellyfin Plugin — Menu Links (10.11, .NET 9)

Adds configurable custom links to the Jellyfin web UI via `web/config.json → menuLinks`.

## Build
```powershell
.uild.ps1           # build
.uild.ps1 -PackZip  # build + create Jellyfin.Plugin.MenuLinks_10.11.zip (DLL+meta+icon)
```

## Install
- **From ZIP**: Jellyfin Dashboard → Plugins → Install from ZIP → select `Jellyfin.Plugin.MenuLinks_10.11.zip`, then restart Jellyfin.
- **Manual copy**: copy the DLL to `C:\ProgramData\Jellyfin\Server\plugins\MenuLinks\` and restart.

## Settings
Dashboard → Plugins → Menu Links → add/edit links. Uses full URLs (https://...). Auto-reload after save.

## Repo automation
- `setup_repo.ps1` — creates a GitHub repo with `gh` CLI and pushes this code.
- `release.ps1 -Version v1.0.0` — builds, packs, and creates a GitHub Release with the plugin ZIP attached.

## License
MIT — see [LICENSE](LICENSE).