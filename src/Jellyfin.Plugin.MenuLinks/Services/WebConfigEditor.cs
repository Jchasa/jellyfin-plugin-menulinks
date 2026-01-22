using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using MediaBrowser.Common.Configuration;

namespace Jellyfin.Plugin.MenuLinks.Services;

public sealed class WebConfigEditor
{
    private readonly IApplicationPaths _paths;
    public string ConfigPath => Path.Combine(_paths.WebPath, "config.json");

    public WebConfigEditor(IApplicationPaths paths)
    {
        _paths = paths;
    }

    public async Task<(bool ok, string message)> ApplyMenuLinksAsync(PluginConfiguration cfg)
    {
        try
        {
            var linksArray = new JsonArray();
            if (cfg?.Links != null)
            {
                foreach (var l in cfg.Links)
                {
                    if (string.IsNullOrWhiteSpace(l.Label) || string.IsNullOrWhiteSpace(l.Url))
                        continue;

                    var url = l.Url.Trim();
                    if (!url.Contains("://")) url = "https://" + url;

                    var o = new JsonObject
                    {
                        ["name"] = l.Label,
                        ["url"] = url,
                        ["newTab"] = true
                    };
                    if (!string.IsNullOrWhiteSpace(l.Icon)) o["icon"] = l.Icon;
                    linksArray.Add(o);
                }
            }

            JsonObject root;
            if (File.Exists(ConfigPath))
            {
                var text = await File.ReadAllTextAsync(ConfigPath);
                root = JsonNode.Parse(text)?.AsObject() ?? new JsonObject();
            }
            else
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath)!);
                root = new JsonObject();
            }

            root["menuLinks"] = linksArray;

            var options = new JsonSerializerOptions { WriteIndented = true };
            await File.WriteAllTextAsync(ConfigPath, root.ToJsonString(options));
            return (true, "OK");
        }
        catch (Exception ex)
        {
            return (false, $"Failed to write {ConfigPath}: {ex.Message}");
        }
    }
}