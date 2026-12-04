namespace TsuDisk.Core.Pro;

/// <summary>
/// Don MOT LAN dau vet cua ban co tai khoan (26.11.2202 - 26.11.2702) trong <c>%LOCALAPPDATA%\tsudev\tsudisk\</c> (ADR-0014 muc 2.2):
/// refresh token DPAPI, quyen loi, JWKS, tai khoan, khoa phien, ma cai dat, dau 426, trang thai nhac Pro, dem ban ke cu. Day la bi mat
/// khong con dung - giu lai chi them rui ro. KHONG gui thu hoi len may chu (them mot luot mang ngoai E1). Chi xoa TEN TEP DA BIET (khong
/// xoa tep la nguoi dung tu dat vao), roi xoa thu muc neu rong. Moi loi bi nuot: don dep KHONG BAO GIO chan lenh.
/// Khoa CNG/TPM cua DPoP do lop Windows xoa (khong co trong Core).
/// </summary>
public static class LegacyAccountCleanup
{
    public static readonly IReadOnlyList<string> KnownFiles =
    [
        "refresh-token.dpapi", "entitlement.jws", "jwks.json", "account.json", "session.lock",
        "installation-id", "state.json", "server-lock.json",
    ];

    /// <returns>So tep da xoa (0 khi khong co gi - lan chay thu hai tro di).</returns>
    public static int Run(string legacyDirectory)
    {
        var removed = 0;
        try
        {
            if (!Directory.Exists(legacyDirectory)) return 0;
            foreach (var name in KnownFiles)
                removed += TryDelete(Path.Combine(legacyDirectory, name));
            foreach (var pattern in new[] { "*.dpapi", "*.tmp" })
                foreach (var f in Directory.GetFiles(legacyDirectory, pattern))
                    removed += TryDelete(f);
            var versions = Path.Combine(legacyDirectory, "versions");
            if (Directory.Exists(versions) && !IsReparsePoint(versions))
            {
                foreach (var f in Directory.GetFiles(versions))
                    removed += TryDelete(f);
                TryRemoveEmpty(versions);
            }
            TryRemoveEmpty(legacyDirectory);
            TryRemoveEmpty(Path.GetDirectoryName(legacyDirectory)!);   // thu muc cha, chi khi rong - TMNC-EXCEPTION: thu muc ban cu (ADR-0014 muc 2.2)
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
        return removed;
    }

    private static int TryDelete(string path)
    {
        try
        {
            if (!File.Exists(path) || IsReparsePoint(path)) return 0;
            File.Delete(path);
            return 1;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return 0;
        }
    }

    private static void TryRemoveEmpty(string dir)
    {
        try
        {
            if (Directory.Exists(dir) && !IsReparsePoint(dir) && !Directory.EnumerateFileSystemEntries(dir).Any())
                Directory.Delete(dir);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
    }

    private static bool IsReparsePoint(string path) => File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint);
}
