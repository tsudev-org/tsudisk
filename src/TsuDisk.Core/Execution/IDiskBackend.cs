using TsuDisk.Core.Health;
using TsuDisk.Core.Model;
using TsuDisk.Core.Safety;

namespace TsuDisk.Core.Execution;

/// <summary>Ket qua quet he thong tep truc tuyen (chi doc).</summary>
public sealed record VolumeScanResult(bool Healthy, string Detail);

/// <summary>
/// Cong (port) toi he dieu hanh. Ban that: TsuDisk.Windows.WindowsDiskBackend (Storage Management API + cong cu he thong).
/// Ban gia trong bo test mo phong o dia bang bo nho va tiem loi tung buoc de kiem chung rollback.
/// Moi phuong thuc nem <see cref="DiskOperationException"/> khi that bai.
/// </summary>
public interface IDiskBackend
{
    IReadOnlyList<DiskInfo> ListDisks();

    DiskLayout ReadLayout(int diskNumber);

    WinReStatus ReadWinRe();

    VolumeScanResult ScanVolume(char driveLetter);

    /// <summary>Suc khoe o vat ly chua dia; null khi driver khong cung cap (RAID, USB).</summary>
    DiskHealth? ReadHealth(int diskNumber);

    /// <summary>Chu cai o he thong (o chua Windows) - tien kiem D1 luon xet o nay (ADR-0015).</summary>
    char SystemDriveLetter { get; }

    /// <summary>Dung luong volume theo chu cai; null khi khong doc duoc.</summary>
    VolumeSpace? ReadVolumeSpace(char driveLetter);

    /// <summary>Dirty bit NTFS (FSCTL_IS_VOLUME_DIRTY); null khi khong doc duoc.</summary>
    bool? IsVolumeDirty(char driveLetter);

    /// <summary>Trang thai WSL + VHDX cua distro da dang ky (DISK_AND_WSL_SAFETY D2.2, D2.5). Chi doc, khong bao gio tat WSL.</summary>
    WslStatus ReadWsl();

    /// <summary>Luu ban sao luu (anh bo cuc, BCD, Winre.wim neu co) vao thu muc nhat ky cua lan chay.</summary>
    void SaveBackups(string runDirectory, DiskLayout layout);

    void DisableWinRe();

    void EnableWinRe();

    /// <summary>True neu Winre.wim dang nam tren o he thong (sau khi tat WinRE).</summary>
    bool WinReImageOnSystemDrive();

    /// <summary>Kich thuoc toi da Windows cho phep mo rong phan vung toi.</summary>
    long GetMaxPartitionSize(int diskNumber, int partitionNumber);

    /// <summary>Kich thuoc toi thieu Windows cho phep thu nho phan vung toi (tinh ca du lieu khong doi cho duoc).</summary>
    long GetMinPartitionSize(int diskNumber, int partitionNumber);

    void DeletePartition(int diskNumber, int partitionNumber);

    /// <summary>
    /// Xoa o du lieu (ADR-0005): khoa doc quyen volume <paramref name="driveLetter"/> roi go gan ket truoc khi xoa; con
    /// chuong trinh nao mo tep tren o thi nem loi "dang duoc dung" va KHONG xoa. Khong bao gio ep xoa (override).
    /// </summary>
    void DeleteDataPartition(int diskNumber, int partitionNumber, char driveLetter);

    void ResizePartition(int diskNumber, int partitionNumber, long newSize);

    /// <summary>
    /// Tao phan vung Recovery (NTFS, loai + thuoc tinh chuan) tai offset; <paramref name="size"/> null = chiem het vung
    /// trong lien ke, co gia tri thi phai la boi so 1 MiB.
    /// </summary>
    void CreateRecoveryPartition(int diskNumber, long offset, long? size, PartitionStyle style);

    /// <summary>Moi chu cai dang duoc dung tren may (moi dia, o mang, subst) - in hoa.</summary>
    IReadOnlySet<char> DriveLettersInUse();

    /// <summary>
    /// Doi chu cai cua phan vung tu <paramref name="oldLetter"/> (null = phan vung dang khong co chu cai, chi gan them) sang
    /// <paramref name="newLetter"/>. That bai giua chung thi ban that phai tu gan lai chu cai cu truoc khi nem loi.
    /// </summary>
    void SetDriveLetter(int diskNumber, int partitionNumber, char? oldLetter, char newLetter);

    /// <summary>Doi nhan he thong tep cua volume nam tren phan vung; chuoi rong = xoa nhan.</summary>
    void SetVolumeLabel(int diskNumber, int partitionNumber, string label);

    /// <summary>Tao phan vung du lieu co ban (GPT basic data / MBR 0x07), dung offset + kich thuoc, KHONG gan chu cai.</summary>
    void CreateDataPartition(int diskNumber, long offset, long size, PartitionStyle style);

    /// <summary>Dinh dang nhanh volume tren phan vung roi gan chu cai (neu co). Chi goi tren phan vung vua tao, con RAW.</summary>
    void FormatVolume(int diskNumber, int partitionNumber, string fileSystem, string label, char? driveLetter);
}

public sealed class DiskOperationException : Exception
{
    public DiskOperationException() { }

    public DiskOperationException(string message) : base(message) { }

    public DiskOperationException(string message, Exception inner) : base(message, inner) { }
}
