using TsuDisk.Core.Pro.License;

namespace TsuDisk.Core.Tests;

/// <summary>Giay phep <c>.tsulic</c> that ky bang khoa sinh trong test (ADR-0014) cho test ProRenewal.</summary>
internal sealed class ProTestKit : IDisposable
{
    public const string ClientId = "tsudisk";
    public static readonly DateTimeOffset Now = new(2026, 11, 20, 8, 0, 0, TimeSpan.Zero);

    private readonly LicenseSigner signer = new("tsu-lic-2026");

    public TsuLicense Ent(long proUntil = 0)
        => new TsuLicenseVerifier(ClientId, signer.Keys).Verify(signer.Sign(ClientId, proUntil > 0 ? "pro" : "donor", proUntil)).License!;

    public void Dispose() { }
}

/// <summary>Nguon giay phep gia cho test ProRenewal (PRODUCT_POLICY 7.6).</summary>
internal sealed class FakeEntitlementSource(TsuLicense? value) : ILicenseSource
{
    public TsuLicense? Current(DateTimeOffset now) => value;
}

/// <summary>Thu muc tam rieng moi test, tu xoa.</summary>
internal sealed class TempDir : IDisposable
{
    public string Path { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "tsudisk-test-" + Guid.NewGuid().ToString("N"));
    public void Dispose() { if (Directory.Exists(Path)) Directory.Delete(Path, true); }
}
