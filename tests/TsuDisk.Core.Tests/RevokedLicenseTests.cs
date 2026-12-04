using System.Text;
using TsuDisk.Core.Integrity;

namespace TsuDisk.Core.Tests;

/// <summary><c>revoked_lic</c> trong ban ke DA kiem chu ky (ADR-0014 muc 2.5) - chi nhan <c>lic_id</c> dung khuon.</summary>
public sealed class RevokedLicenseTests
{
    private static ManifestResult VerifyWith(string revokedJson)
    {
        var signer = new ManifestSigner();
        var iss = ManifestSigner.Now.ToUnixTimeSeconds() - 60;
        var payload = Encoding.UTF8.GetBytes(
            $"{{\"v\":1,\"issued_at\":{iss},\"expires_at\":{iss + 3600},\"products\":{{}},\"revoked_lic\":{revokedJson}}}");
        return VersionManifestVerifier.Verify(payload, signer.Sign(payload), ManifestSigner.Now, null, signer.Keys);
    }

    [Fact]
    public void Doc_lic_id_dung_khuon_bo_muc_hong()
    {
        var m = VerifyWith("""["AAECAwQFBgcICQoLDA0ODw", "ngan", 42, "AAECAwQFBgcICQoLDA0ODw=="]""").Manifest!;
        Assert.Equal(["AAECAwQFBgcICQoLDA0ODw"], m.RevokedLicenses);
    }

    [Fact]
    public void Truong_khong_phai_mang_thi_rong_va_ban_ke_van_hop_le()
    {
        var r = VerifyWith("\"AAECAwQFBgcICQoLDA0ODw\"");
        Assert.Equal(ManifestCheck.Ok, r.Status);
        Assert.Empty(r.Manifest!.RevokedLicenses);
    }

    [Fact]
    public void Khong_co_dem_thi_tap_rong()
        => Assert.Empty(TsuDisk.Core.Pro.License.RevokedLicenses.FromCache(
            Path.Combine(Path.GetTempPath(), "khong-co-" + Guid.NewGuid().ToString("N")), DateTimeOffset.UtcNow));
}
