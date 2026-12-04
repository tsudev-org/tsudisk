using TsuDisk.Core.Pro;

namespace TsuDisk.Core.Tests;

/// <summary>ADR-0014 muc 2.2: don dau vet ban co tai khoan - chi ten tep da biet, roi xoa thu muc rong.</summary>
public sealed class LegacyAccountCleanupTests
{
    [Fact]
    public void Xoa_tep_phien_va_dem_roi_xoa_thu_muc_rong()
    {
        using var root = new TempDir();
        var dir = Path.Combine(root.Path, "tsudev", "tsudisk");   // TMNC-EXCEPTION: thu muc ban cu can don (ADR-0014 muc 2.2)
        Directory.CreateDirectory(Path.Combine(dir, "versions"));
        foreach (var f in LegacyAccountCleanup.KnownFiles) File.WriteAllText(Path.Combine(dir, f), "x");
        File.WriteAllText(Path.Combine(dir, "khac.dpapi"), "x");
        File.WriteAllText(Path.Combine(dir, "versions", "versions.json"), "{}");

        Assert.Equal(LegacyAccountCleanup.KnownFiles.Count + 2, LegacyAccountCleanup.Run(dir));
        Assert.False(Directory.Exists(dir));
        Assert.False(Directory.Exists(Path.Combine(root.Path, "tsudev")));   // TMNC-EXCEPTION: thu muc ban cu can don (ADR-0014 muc 2.2)
        Assert.Equal(0, LegacyAccountCleanup.Run(dir));   // lan hai: khong con gi
    }

    [Fact]
    public void Tep_la_cua_nguoi_dung_duoc_giu_va_thu_muc_khong_bi_xoa()
    {
        using var root = new TempDir();
        var dir = Path.Combine(root.Path, "tsudev", "tsudisk");   // TMNC-EXCEPTION: thu muc ban cu can don (ADR-0014 muc 2.2)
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
        Assert.EndsWith(Path.Combine("tsudev", "tsudisk"), ProContract.LegacyStateDirectory(), StringComparison.Ordinal);   // TMNC-EXCEPTION: thu muc ban cu can don (ADR-0014 muc 2.2)
    }

    /// <summary>ADR-0014 muc 2.7: test kien truc - Core khong con kieu/hang so tai khoan, ma nguon khong con dich OIDC/quyen loi.</summary>
    [Fact]
    public void Khong_con_kieu_va_duong_mang_tai_khoan()
    {
        var banned = new[] { "Dpop", "ProAccount", "Oidc", "IdToken", "Jwks", "InstallationId", "Loopback", "EntitlementVerifier", "ServerLock" };
        var types = typeof(ProContract).Assembly.GetTypes().Select(t => t.Name);
        Assert.DoesNotContain(types, n => banned.Any(b => n.Contains(b, StringComparison.OrdinalIgnoreCase)));

        var src = DocumentationConsistencyTests.RepoPath("src");
        var code = Directory.EnumerateFiles(src, "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            .Select(File.ReadAllText);
        foreach (var text in code)
            foreach (var url in new[] { "tsumind.com/oidc", "/api/me/", "id.tsumind.com", "X-Tsu-Installation" })
                Assert.DoesNotContain(url, text, StringComparison.Ordinal);
    }
}
