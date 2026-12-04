using TsuDisk.Core.Pro;

namespace TsuDisk.Core.Tests;

/// <summary>ADR-0014 muc 2.2: don dau vet ban co tai khoan - chi ten tep da biet, roi xoa thu muc rong.</summary>
public sealed class LegacyAccountCleanupTests
{
    [Fact]
    public void Xoa_tep_phien_va_dem_roi_xoa_thu_muc_rong()
    {
        using var root = new TempDir();
        var dir = Path.Combine(root.Path, "tsudev", "tsudisk");
        Directory.CreateDirectory(Path.Combine(dir, "versions"));
        foreach (var f in LegacyAccountCleanup.KnownFiles) File.WriteAllText(Path.Combine(dir, f), "x");
        File.WriteAllText(Path.Combine(dir, "khac.dpapi"), "x");
        File.WriteAllText(Path.Combine(dir, "versions", "versions.json"), "{}");

        Assert.Equal(LegacyAccountCleanup.KnownFiles.Count + 2, LegacyAccountCleanup.Run(dir));
        Assert.False(Directory.Exists(dir));
        Assert.False(Directory.Exists(Path.Combine(root.Path, "tsudev")));
        Assert.Equal(0, LegacyAccountCleanup.Run(dir));   // lan hai: khong con gi
    }

    [Fact]
    public void Tep_la_cua_nguoi_dung_duoc_giu_va_thu_muc_khong_bi_xoa()
    {
        using var root = new TempDir();
        var dir = Path.Combine(root.Path, "tsudev", "tsudisk");
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "refresh-token.dpapi"), "x");
        File.WriteAllText(Path.Combine(dir, "ghi-chu.txt"), "cua toi");

        Assert.Equal(1, LegacyAccountCleanup.Run(dir));
        Assert.True(File.Exists(Path.Combine(dir, "ghi-chu.txt")));
    }

    [Fact]
    public void Khong_co_thu_muc_thi_khong_lam_gi()
        => Assert.Equal(0, LegacyAccountCleanup.Run(Path.Combine(Path.GetTempPath(), "khong-co-" + Guid.NewGuid().ToString("N"))));

    [Fact]
    public void Thu_muc_moi_la_tsumind_khong_trung_thu_muc_cu()
    {
        Assert.EndsWith(Path.Combine("tsumind", "tsudisk"), ProContract.DefaultStateDirectory(), StringComparison.Ordinal);
        Assert.EndsWith(Path.Combine("tsudev", "tsudisk"), ProContract.LegacyStateDirectory(), StringComparison.Ordinal);
    }
}
