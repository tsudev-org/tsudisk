using TsuDisk.Core;
using Xunit;

namespace TsuDisk.Core.Tests;

/// <summary>TM7b B9 / LO-0006: dia chi website cua app trung voi website/site.mjs va la host TsuMIND.</summary>
public class ProductLinksTests
{
    [Fact]
    public void Website_la_disk_tsumind_com()
    {
        Assert.Equal("https://disk.tsumind.com", ProductLinks.Website);
        Assert.Equal("disk.tsumind.com", ProductLinks.WebsiteUri.Host);
    }

    [Fact]
    public void Website_trung_voi_site_mjs()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "website", "site.mjs"))) dir = dir.Parent;
        Assert.NotNull(dir);
        var site = File.ReadAllText(Path.Combine(dir!.FullName, "website", "site.mjs"));
        Assert.Contains($"export const SITE = '{ProductLinks.Website}';", site, StringComparison.Ordinal);
    }
}
