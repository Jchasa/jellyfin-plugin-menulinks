using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using MediaBrowser.Common.Configuration;
using Jellyfin.Plugin.MenuLinks.Services;

namespace Jellyfin.Plugin.MenuLinks.Api;

[ApiController]
[Route("MenuLinks")]
public class MenuLinksController : ControllerBase
{
    private Jellyfin.Plugin.MenuLinks.Plugin Plugin => Jellyfin.Plugin.MenuLinks.Plugin.Instance;
    private readonly WebConfigEditor _editor;

    public MenuLinksController(IApplicationPaths paths)
    {
        _editor = new WebConfigEditor(paths);
    }

    [HttpGet("config")]
    public ActionResult<PluginConfiguration> GetConfig() => Plugin.Configuration;

    [HttpGet("webpath")]
    public ActionResult<object> GetWebPath() => new { path = _editor.ConfigPath };

    [Authorize(Policy = "RequiresElevation")]
    [HttpPost("config")]
    public async Task<ActionResult<object>> SaveConfig([FromBody] PluginConfiguration cfg)
    {
        cfg ??= new PluginConfiguration();
        if (cfg.Links != null)
        {
            cfg.Links = cfg.Links.FindAll(l => !string.IsNullOrWhiteSpace(l.Label) && !string.IsNullOrWhiteSpace(l.Url));
        }

        Plugin.UpdateConfiguration(cfg);
        var (ok, msg) = await _editor.ApplyMenuLinksAsync(cfg);
        if (!ok) return Problem(msg);

        return Ok(new { saved = cfg.Links?.Count ?? 0, path = _editor.ConfigPath });
    }

    [HttpGet("webjson")]
    public async Task<ActionResult<object>> GetWebJson()
    {
        try
        {
            var path = _editor.ConfigPath;
            var exists = System.IO.File.Exists(path);
            string? text = null;
            if (exists) text = await System.IO.File.ReadAllTextAsync(path);
            return Ok(new { path, exists, text });
        }
        catch (System.Exception ex)
        {
            return Problem(ex.Message);
        }
    }
}