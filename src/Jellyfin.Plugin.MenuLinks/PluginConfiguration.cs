using System.Collections.Generic;
using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.MenuLinks;

public sealed class PluginConfiguration : BasePluginConfiguration
{
    public List<MenuLink> Links { get; set; } = new();
    public bool ForAuthenticatedOnly { get; set; } = true;
    public string Placement { get; set; } = "header";
}

public sealed class MenuLink
{
    public string Label { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string? Icon { get; set; }
    public bool NewTab { get; set; } = true;
}