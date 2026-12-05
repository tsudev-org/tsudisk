using System.Text;

namespace TsuDisk.Core.Pro.License;

/// <summary>
/// Tep giay phep <c>license.tsulic</c> trong thu muc du lieu cua TsuDisk (ADR-0014 muc 2.3, 2.5). Chi luu chuoi DA qua
/// <see cref="TsuLicenseVerifier"/>; doc lai LUON kiem lai (tep bi sua tay ⇒ chu ky sai ⇒ mien phi). Moi loi doc ⇒ khong co giay phep.
/// </summary>
public sealed class LicenseStore(string directory)
{
    public const string FileName = "license.tsulic";

    public string FilePath => Path.Combine(directory, FileName);

    public string? Read()
    {
        try
        {
            var info = new FileInfo(FilePath);
            if (!info.Exists || info.Length > TsuLicenseVerifier.MaxLength) return null;
            return File.ReadAllText(FilePath, Encoding.ASCII).Trim();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    /// <summary>Kiem roi moi ghi (ghi tam + doi ten). Chuoi khong hop le ⇒ khong cham tep cu.</summary>
    public TsuLicenseResult Import(string text, TsuLicenseVerifier verifier, IReadOnlySet<string>? revokedIds = null)
    {
        ArgumentNullException.ThrowIfNull(verifier);
        var normalized = (text ?? "").Trim();
        var result = verifier.Verify(normalized, revokedIds);
        if (!result.IsValid) return result;
        Directory.CreateDirectory(directory);
        var tmp = FilePath + ".tmp";
        File.WriteAllText(tmp, normalized + "\n", Encoding.ASCII);
        File.Move(tmp, FilePath, overwrite: true);
        return result;
    }

    /// <returns>true khi da xoa mot tep co san.</returns>
    public bool Remove()
    {
        if (!File.Exists(FilePath)) return false;
        File.Delete(FilePath);
        return true;
    }

    /// <summary>Giay phep hien tai da kiem (het han van tra ve - de nhac gia han); null = mien phi.</summary>
    public TsuLicense? Current(TsuLicenseVerifier verifier, IReadOnlySet<string>? revokedIds = null)
    {
        ArgumentNullException.ThrowIfNull(verifier);
        return Read() is { } text ? verifier.Verify(text, revokedIds).License : null;
    }
}
