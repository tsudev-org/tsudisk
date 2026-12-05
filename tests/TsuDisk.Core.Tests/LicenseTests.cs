using System.Text;
using System.Text.Json;
using TsuDisk.Core.Pro;
using TsuDisk.Core.Pro.License;
using Ed25519 = Org.BouncyCastle.Math.EC.Rfc8032.Ed25519;

namespace TsuDisk.Core.Tests;

/// <summary>
/// <c>.tsulic</c> (ADR-0014 muc 2.5). Vector kiem cheo chep tu <c>templates/tsulic/vectors.json</c> cua bo quy uoc (13.32.0) - cung bo
/// vector voi <c>tsu_license.dart</c>; khoa mau trong do ai cung biet, CHI dung trong test.
/// </summary>
public sealed class LicenseTests
{
    private static readonly JsonElement Vectors = JsonDocument.Parse(File.ReadAllText(
        DocumentationConsistencyTests.RepoPath("tests", "TsuDisk.Core.Tests", "Fixtures", "tsulic", "vectors.json"))).RootElement;

    private static TsuLicenseVerifier VectorVerifier() => new(Vectors.GetProperty("product").GetString()!,
        new Dictionary<string, byte[]> { [Vectors.GetProperty("kid").GetString()!] = Convert.FromHexString(Vectors.GetProperty("ed25519_pub_hex").GetString()!) });

    public static TheoryData<string> CaseNames()
    {
        var d = new TheoryData<string>();
        foreach (var c in Vectors.GetProperty("ca").EnumerateArray()) d.Add(c.GetProperty("ten").GetString()!);
        return d;
    }

    [Theory]
    [MemberData(nameof(CaseNames))]
    public void Vector_bo_quy_uoc_cho_ket_qua_dung(string name)
    {
        var c = Vectors.GetProperty("ca").EnumerateArray().Single(x => x.GetProperty("ten").GetString() == name);
        var result = VectorVerifier().Verify(c.GetProperty("tsulic").GetString());
        Assert.Equal(c.GetProperty("hop_le").GetBoolean(), result.IsValid);
    }

    [Fact]
    public void Het_han_doc_duoc_nhung_khong_mo_Pro()
    {
        var c = Vectors.GetProperty("ca").EnumerateArray().Single(x => x.GetProperty("ten").GetString() == "het-han");
        var lic = VectorVerifier().Verify(c.GetProperty("tsulic").GetString()).License!;
        Assert.False(lic.IsProAt(DateTimeOffset.UtcNow));
    }

    [Fact]
    public void Hop_le_pro_dung_noi_dung()
    {
        var c = Vectors.GetProperty("ca").EnumerateArray().Single(x => x.GetProperty("ten").GetString() == "hop-le-pro");
        var lic = VectorVerifier().Verify(c.GetProperty("tsulic").GetString()).License!;
        Assert.Equal(TsuLicenseKind.Pro, lic.Kind);
        Assert.Equal(4102444800, lic.ProUntil);
        Assert.True(lic.IsProAt(DateTimeOffset.FromUnixTimeSeconds(1767225600)));
    }

    [Fact]
    public void Thu_hoi_theo_lic_id_bi_tu_choi()
    {
        var c = Vectors.GetProperty("ca").EnumerateArray().Single(x => x.GetProperty("ten").GetString() == "hop-le-pro");
        var text = c.GetProperty("tsulic").GetString();
        var id = VectorVerifier().Verify(text).License!.Id;
        var r = VectorVerifier().Verify(text, new HashSet<string> { id });
        Assert.Equal(TsuLicenseError.Revoked, r.Error);
    }

    [Theory]
    [MemberData(nameof(SmallOrderKeys))]
    public void Khoa_bac_nho_bi_tu_choi_luc_tao(string hex)
        => Assert.Throws<ArgumentException>(() => new TsuLicenseVerifier("tsudisk",
            new Dictionary<string, byte[]> { ["tsu-lic-2026"] = Convert.FromHexString(hex) }));

    public static TheoryData<string> SmallOrderKeys()
    {
        var d = new TheoryData<string>();
        foreach (var k in Vectors.GetProperty("diem_bac_nho_hex").EnumerateArray()) d.Add(k.GetString()!);
        return d;
    }

    [Fact]
    public void Khoa_ghim_ban_phat_hanh_khong_chua_khoa_mau()
    {
        var sample = Vectors.GetProperty("ed25519_pub_hex").GetString()!;
        Assert.DoesNotContain(LicenseKeys.Production.Values, k => Convert.ToHexStringLower(k) == sample);
        Assert.All(LicenseKeys.Production.Keys, kid => Assert.Matches("^tsu-lic-[0-9]{4}$", kid));
        _ = new TsuLicenseVerifier("tsudisk", LicenseKeys.Production);   // khoa ghim phai qua kiem bac nho
    }

    [Fact]
    public void Khoa_ghim_2026_dung_gia_tri_chu_du_an_cap()
    {
        // Doi khoa ghim = doi ai duoc cap Pro: test nay buoc moi lan doi phai sua co chu dich (tep nhay cam, ADR-0014 muc 2.5).
        Assert.Equal(["tsu-lic-2026"], LicenseKeys.Production.Keys);
        Assert.Equal("fc3efb3696497812b93884d66932ba0711c5f6fb4fc4191501042fd64c7a1925", Convert.ToHexStringLower(LicenseKeys.Production["tsu-lic-2026"]));
    }

    [Fact]
    public void Bang_khoa_rong_moi_ma_bi_tu_choi()
    {
        var c = Vectors.GetProperty("ca").EnumerateArray().First();
        var r = new TsuLicenseVerifier("tsudisk", new Dictionary<string, byte[]>()).Verify(c.GetProperty("tsulic").GetString());
        Assert.Equal(TsuLicenseError.UnknownKey, r.Error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("a.b")]
    [InlineData("a.b.c.d")]
    [InlineData("!!.@@.tsu-lic-2026")]
    public void Chuoi_hong_bi_tu_choi(string? text)
        => Assert.False(new TsuLicenseVerifier("tsudisk", new Dictionary<string, byte[]>()).Verify(text).IsValid);

    [Fact]
    public void Chuoi_qua_dai_bi_tu_choi_truoc_khi_giai_ma()
        => Assert.Equal(TsuLicenseError.Malformed,
            new TsuLicenseVerifier("tsudisk", new Dictionary<string, byte[]>()).Verify(new string('A', TsuLicenseVerifier.MaxLength + 1)).Error);

    [Fact]
    public void Kho_tep_chi_luu_ma_hop_le_va_kiem_lai_khi_doc()
    {
        var dir = Path.Combine(Path.GetTempPath(), "tsudisk-lic-" + Guid.NewGuid().ToString("N"));
        try
        {
            var signer = new LicenseSigner("tsu-lic-2026");
            var verifier = new TsuLicenseVerifier("tsudisk", signer.Keys);
            var store = new LicenseStore(dir);

            Assert.False(store.Import("rac", verifier).IsValid);
            Assert.False(File.Exists(store.FilePath));

            var good = signer.Sign("tsudisk", "pro", proUntil: 4102444800);
            Assert.True(store.Import(good, verifier).IsValid);
            Assert.Equal(TsuLicenseKind.Pro, store.Current(verifier)!.Kind);

            File.WriteAllText(store.FilePath, good.Replace("tsu-lic-2026", "tsu-lic-2027", StringComparison.Ordinal));
            Assert.Null(store.Current(verifier));

            Assert.True(store.Remove());
            Assert.Null(store.Current(verifier));
        }
        finally
        {
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }
    }

    [Fact]
    public void San_pham_sao_ap_cho_tsudisk_san_pham_khac_thi_khong()
    {
        var signer = new LicenseSigner("tsu-lic-2026");
        var v = new TsuLicenseVerifier("tsudisk", signer.Keys);
        Assert.True(v.Verify(signer.Sign("*", "donor", 0)).IsValid);
        Assert.Equal(TsuLicenseError.WrongProduct, v.Verify(signer.Sign("tsufiles", "pro", 4102444800)).Error);
    }
}

/// <summary>Ky <c>.tsulic</c> bang khoa sinh trong test (KHONG phai khoa that).</summary>
internal sealed class LicenseSigner
{
    private readonly byte[] secret = new byte[32];
    private readonly byte[] pub = new byte[32];
    private readonly string kid;

    public LicenseSigner(string kid)
    {
        this.kid = kid;
        System.Security.Cryptography.RandomNumberGenerator.Fill(secret);
        Ed25519.GeneratePublicKey(secret, 0, pub, 0);
    }

    public IReadOnlyDictionary<string, byte[]> Keys => new Dictionary<string, byte[]> { [kid] = pub };

    public string Sign(string product, string kind, long proUntil, long issuedAt = 1767225600)
    {
        var id = Base64Url.Encode(System.Security.Cryptography.RandomNumberGenerator.GetBytes(16));
        var payload = Encoding.UTF8.GetBytes(
            $"{{\"issued_at\":{issuedAt},\"kind\":\"{kind}\",\"lic_id\":\"{id}\",\"pro_until\":{proUntil},\"product\":\"{product}\",\"v\":1}}");
        var sig = new byte[64];
        Ed25519.Sign(secret, 0, payload, 0, payload.Length, sig, 0);
        return $"{Base64Url.Encode(payload)}.{Base64Url.Encode(sig)}.{kid}";
    }
}
