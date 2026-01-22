<p align="center">
  <img src="images/menu-links.png" alt="MenuLinks" width="360">
</p>
# Jellyfin Plugin â€” Menu Links (10.11, .NET 9)

Adds configurable custom links to the Jellyfin web UI via `web/config.json â†’ menuLinks`.

## Build
```powershell
.uild.ps1           # build
.uild.ps1 -PackZip  # build + create Jellyfin.Plugin.MenuLinks_10.11.zip (DLL+meta+icon)
```

## Install
- **From ZIP**: Jellyfin Dashboard â†’ Plugins â†’ Install from ZIP â†’ select `Jellyfin.Plugin.MenuLinks_10.11.zip`, then restart Jellyfin.
- **Manual copy**: copy the DLL to `C:\ProgramData\Jellyfin\Server\plugins\MenuLinks\` and restart.

## Settings
Dashboard â†’ Plugins â†’ Menu Links â†’ add/edit links. Uses full URLs (https://...). Auto-reload after save.

## Repo automation
- `setup_repo.ps1` â€” creates a GitHub repo with `gh` CLI and pushes this code.
- `release.ps1 -Version v1.0.0` â€” builds, packs, and creates a GitHub Release with the plugin ZIP attached.

## License
MIT â€” see [LICENSE](LICENSE).
