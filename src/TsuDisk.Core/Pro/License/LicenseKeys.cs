namespace TsuDisk.Core.Pro.License;

/// <summary>
/// Khoa CONG KHAI Ed25519 kiem <c>.tsulic</c> (PRODUCT_POLICY 7.4, ADR-0014 muc 2.5): <c>kid</c> (<c>tsu-lic-&lt;nam&gt;</c>) → 32 byte.
/// Chu du an cap khoa that (khoa rieng KHONG BAO GIO vao repo, agent khong tao). <c>MUST NOT</c> ghim khoa mau cua
/// <c>templates/tsulic/vectors.json</c> - ai cung ky duoc bang khoa do. Bang RONG ⇒ moi <c>.tsulic</c> bi tu choi (<c>UnknownKey</c>),
/// TsuDisk o ban mien phi (du moi tinh nang). Them khoa nam moi: giu khoa cu, them dong moi.
/// </summary>
public static class LicenseKeys
{
    /// <remarks>Khoa cong khai chu du an cap 05/12/2026 (hex 64 ky tu = 32 byte). Khoa rieng chi o may chu du an.</remarks>
    public static IReadOnlyDictionary<string, byte[]> Production { get; } = new Dictionary<string, byte[]>(StringComparer.Ordinal)
    {
        ["tsu-lic-2026"] = Convert.FromHexString("fc3efb3696497812b93884d66932ba0711c5f6fb4fc4191501042fd64c7a1925"),
    };
}
