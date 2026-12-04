namespace TsuDisk.Core.Pro.License;

/// <summary>
/// Khoa CONG KHAI Ed25519 kiem <c>.tsulic</c> (PRODUCT_POLICY 7.4, ADR-0014 muc 2.5): <c>kid</c> (<c>tsu-lic-&lt;nam&gt;</c>) → 32 byte.
/// Chu du an cap khoa that (khoa rieng KHONG BAO GIO vao repo, agent khong tao). <c>MUST NOT</c> ghim khoa mau cua
/// <c>templates/tsulic/vectors.json</c> - ai cung ky duoc bang khoa do. Bang RONG ⇒ moi <c>.tsulic</c> bi tu choi (<c>UnknownKey</c>),
/// TsuDisk o ban mien phi (du moi tinh nang). Them khoa nam moi: giu khoa cu, them dong moi.
/// </summary>
public static class LicenseKeys
{
    // 👤 logs/STATE.md: cho chu du an cap khoa cong khai `tsu-lic-2026` (ADR-0014 muc 4).
    public static IReadOnlyDictionary<string, byte[]> Production { get; } = new Dictionary<string, byte[]>(StringComparer.Ordinal);
}
