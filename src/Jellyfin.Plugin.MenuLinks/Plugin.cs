using System;
using System.Collections.Generic;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;

namespace Jellyfin.Plugin.MenuLinks;

public sealed class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages
{
    public static Plugin Instance { get; private set; } = null!;

    public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer) : base(applicationPaths, xmlSerializer)
    {
        Instance = this;
    }

    public override string Name => "Menu Links";
    public override string Description => "Add custom links to the Jellyfin web menu.";
    public override Guid Id => Guid.Parse("f7b6ad5c-a7d8-4dd6-8b20-0b730b7f12b9");

    public IEnumerable<PluginPageInfo> GetPages()
    {
        yield return new PluginPageInfo
        {
            Name = "menulinksconfig",
            EmbeddedResourcePath = GetType().Namespace + ".web.config.html"
        };
    }
}