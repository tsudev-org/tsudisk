namespace TsuDisk.Core.Pro.License;

/// <summary>
/// Nguon giay phep cho cac quyet dinh trong app (ADR-0014 muc 2.5). Tra ve null khi KHONG co giay phep hop le - chua nhap, chu ky
/// sai, bi thu hoi, bang khoa ghim rong... Moi truong hop do deu la "mien phi", KHONG phai loi. Khong mang.
/// </summary>
public interface ILicenseSource
{
    TsuLicense? Current(DateTimeOffset now);
}

/// <summary>Tep <c>license.tsulic</c>, kiem lai MOI lan doc.</summary>
public sealed class StoredLicenseSource(LicenseStore store, TsuLicenseVerifier verifier, IReadOnlySet<string>? revokedIds = null) : ILicenseSource
{
    public TsuLicense? Current(DateTimeOffset now) => store.Current(verifier, revokedIds);
}

/// <summary>Khong co giay phep.</summary>
public sealed class NoLicenseSource : ILicenseSource
{
    public static readonly NoLicenseSource Instance = new();
    public TsuLicense? Current(DateTimeOffset now) => null;
}

/// <summary>
/// <c>revoked_lic</c> tu ban ke phien ban DA DEM tren may (ADR-0014 muc 2.5): doc tep, kiem LAI chu ky, khong mang. Khong co dem/het han/
/// sai chu ky ⇒ tap rong (khong thu hoi gi - giay phep van kiem chu ky binh thuong).
/// </summary>
public static class RevokedLicenses
{
    public static IReadOnlySet<string> FromCache(string versionsDirectory, DateTimeOffset now)
    {
        try
        {
            if (new Integrity.VersionManifestCache(versionsDirectory).Load() is { } doc
                && Integrity.VersionManifestVerifier.Verify(doc.Manifest, doc.Signature, now, null, Integrity.VersionKeys.Production).Manifest is { } m)
                return m.RevokedLicenses;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
        return new HashSet<string>(StringComparer.Ordinal);
    }
}
