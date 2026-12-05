using System.Globalization;
using TsuDisk.Core.Execution;
using TsuDisk.Core.Model;
using TsuDisk.Core.Planning;

namespace TsuDisk.Core.Safety;

/// <summary>Dung luong mot volume (byte).</summary>
public sealed record VolumeSpace(long Total, long Free)
{
    public double FreeRatio => Total <= 0 ? 0 : (double)Free / Total;
}

public enum WslRunState
{
    /// <summary>Khong co wsl.exe va khong co VHDX nao: may khong dung WSL.</summary>
    NotInstalled,
    /// <summary>`wsl -l --running -q` thoat 0 khong ten nao VA khong con tien trinh vmmem/vmmemWSL (D2.2).</summary>
    Stopped,
    Running,
    /// <summary>wsl.exe treo/loi - coi nhu dang chay khi co VHDX tren o bi cham.</summary>
    Unknown,
}

/// <summary>Trang thai WSL + moi VHDX cua distro da dang ky (D2.5).</summary>
public sealed record WslStatus(WslRunState State, IReadOnlyList<string> RunningDistros, bool VmProcessAlive, IReadOnlyList<string> VhdxPaths)
{
    public static WslStatus None { get; } = new(WslRunState.NotInstalled, [], false, []);

    public bool MayBeRunning => State is WslRunState.Running or WslRunState.Unknown;

    /// <summary>
    /// Ten distro trong output `wsl -l --running -q` (UTF-16; co the con BOM/NUL khi doc sai ma). Dong thong bao (vd. "There are
    /// no running distributions.", ban dich) KHONG phai ten: wsl in no khi thoat ma khac 0 - nguoi goi chi dung ket qua khi
    /// thoat 0.
    /// </summary>
    public static IReadOnlyList<string> ParseRunningNames(string output)
    {
        ArgumentNullException.ThrowIfNull(output);
        return [.. output.Replace("\0", "", StringComparison.Ordinal).Replace("\uFEFF", "", StringComparison.Ordinal)
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];
    }

    /// <summary>Chu cai o chua tep (C:\..., \\?\C:\...); null khi khong xac dinh duoc.</summary>
    public static char? DriveOf(string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        var p = path.StartsWith(@"\\?\", StringComparison.Ordinal) ? path[4..] : path;
        return p.Length >= 2 && p[1] == ':' && char.IsAsciiLetter(p[0]) ? char.ToUpperInvariant(p[0]) : null;
    }
}

public enum PreflightCode
{
    LowFreeSpace,
    VolumeDirty,
    WslVhdxInUse,
}

/// <summary>Mot dieu kien chan. <see cref="Confirmable"/>: nguoi dung go lai chu cai o thi duoc chay tiep (chi o day).</summary>
public sealed record PreflightIssue(PreflightCode Code, char Letter, string Message, string Hint, bool Confirmable);

/// <summary>Ket qua tien kiem: so do (ghi vao nhat ky) + dieu kien chan.</summary>
public sealed record PreflightReport(IReadOnlyList<string> Facts, IReadOnlyList<PreflightIssue> Issues)
{
    public static PreflightReport NotApplicable { get; } = new(["Kế hoạch không đổi hình học phân vùng - không cần tiền kiểm D1/D2."], []);

    /// <summary>Dieu kien con chan sau khi tinh cac o nguoi dung da go xac nhan.</summary>
    public IReadOnlyList<PreflightIssue> Blocking(IReadOnlySet<char>? confirmedLowSpace) =>
        [.. Issues.Where(i => !(i.Confirmable && confirmedLowSpace is not null && confirmedLowSpace.Contains(char.ToUpperInvariant(i.Letter))))];
}

/// <summary>
/// Tien kiem truoc thao tac doi hinh hoc phan vung (DISK_AND_WSL_SAFETY D1 + D2, ADR-0015). Thuan: moi so do lay qua
/// <see cref="IDiskBackend"/>, khong cham dia.
/// </summary>
public static class Preflight
{
    /// <summary>D1.1: duoi nguong nay thi chan, chi chay tiep khi go lai chu cai o.</summary>
    public const double MinFreeRatio = 0.15;

    /// <summary>Ke hoach co doi hinh hoc (xoa/tao/doi kich thuoc) - doi chu cai/nhan thi khong.</summary>
    public static bool Applies(Plan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return plan.Steps.Any(s => s.ChangesDisk && !s.IsMetadataOnly);
    }

    public static PreflightReport Evaluate(Plan plan, IDiskBackend backend)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(backend);
        if (!Applies(plan))
            return PreflightReport.NotApplicable;

        var touched = plan.TouchedOffsets;
        var touchedLetters = plan.Before.Partitions
            .Where(p => touched.Contains(p.Offset) && p.DriveLetter is not null)
            .Select(p => char.ToUpperInvariant(p.DriveLetter!.Value))
            .ToHashSet();
        var surviving = plan.ExpectedAfter.Partitions
            .Where(p => p.DriveLetter is not null)
            .Select(p => char.ToUpperInvariant(p.DriveLetter!.Value))
            .ToHashSet();
        var system = char.ToUpperInvariant(backend.SystemDriveLetter);
        var checkedLetters = touchedLetters.Where(surviving.Contains).Append(system).Distinct().Order().ToList();

        var facts = new List<string>();
        var issues = new List<PreflightIssue>();
        foreach (var letter in checkedLetters)
        {
            var role = letter == system ? (touchedLetters.Contains(letter) ? "ổ đích, ổ hệ thống" : "ổ hệ thống") : "ổ đích";
            var space = backend.ReadVolumeSpace(letter);
            if (space is null)
            {
                facts.Add($"{letter}: ({role}) không đọc được dung lượng trống.");
            }
            else
            {
                var pct = (space.FreeRatio * 100).ToString("0.0", CultureInfo.InvariantCulture);
                facts.Add($"{letter}: ({role}) trống {Units.Format(space.Free)}/{Units.Format(space.Total)} = {pct}%.");
                if (space.FreeRatio < MinFreeRatio)
                {
                    issues.Add(new PreflightIssue(PreflightCode.LowFreeSpace, letter,
                        $"Ổ {letter}: chỉ còn trống {pct}% (dưới 15%). Ổ gần đầy làm tăng rủi ro hỏng dữ liệu khi đổi phân vùng.",
                        $"Giải phóng dung lượng {letter}: trước; nếu vẫn muốn chạy, gõ lại chữ cái {letter} khi được hỏi (CLI: --xac-nhan-o-day {letter}).",
                        Confirmable: true));
                }
            }

            var dirty = backend.IsVolumeDirty(letter);
            facts.Add(dirty switch
            {
                true => $"{letter}: dirty bit BẬT.",
                false => $"{letter}: dirty bit tắt.",
                null => $"{letter}: không đọc được dirty bit (vẫn quét hệ tệp ở bước sau nếu kế hoạch có).",
            });
            if (dirty == true)
            {
                issues.Add(new PreflightIssue(PreflightCode.VolumeDirty, letter,
                    $"Hệ thống tệp {letter}: đang bị đánh dấu lỗi (dirty bit) - Windows sẽ kiểm ổ ở lần khởi động tới.",
                    $"Chạy `chkdsk {letter}: /scan` trong cửa sổ quản trị (lỗi cần sửa thì `chkdsk {letter}: /f` rồi khởi động lại), sau đó lập lại kế hoạch.",
                    Confirmable: false));
            }
        }

        var wsl = backend.ReadWsl();
        var vhdxOnTouched = wsl.VhdxPaths
            .Where(p => WslStatus.DriveOf(p) is { } d && touchedLetters.Contains(d))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        facts.Add($"WSL: {Describe(wsl)}; VHDX trên ổ bị đổi phân vùng: {(vhdxOnTouched.Count == 0 ? "không có" : string.Join(", ", vhdxOnTouched))}.");
        if (vhdxOnTouched.Count > 0 && wsl.MayBeRunning)
        {
            foreach (var letter in vhdxOnTouched.Select(p => WslStatus.DriveOf(p)!.Value).Distinct())
            {
                var files = string.Join(", ", vhdxOnTouched.Where(p => WslStatus.DriveOf(p) == letter));
                issues.Add(new PreflightIssue(PreflightCode.WslVhdxInUse, letter,
                    $"Ổ {letter}: chứa ổ ảo WSL ({files}) và WSL {(wsl.State == WslRunState.Unknown ? "không xác định được đã tắt hay chưa" : "đang chạy")}. " +
                    "Đổi phân vùng khi ổ ảo đang mở có thể làm hỏng toàn bộ dữ liệu Linux.",
                    "Lưu việc đang làm trong Linux, chạy `wsl --shutdown` trong cửa sổ lệnh, chờ vài giây rồi chạy lại. TsuDisk không tự tắt WSL.",
                    Confirmable: false));
            }
        }
        return new PreflightReport(facts, issues);
    }

    /// <summary>Mo ta trang thai WSL cho nhat ky.</summary>
    public static string Describe(WslStatus wsl)
    {
        ArgumentNullException.ThrowIfNull(wsl);
        return wsl.State switch
        {
            WslRunState.NotInstalled => "không dùng",
            WslRunState.Stopped => "đã tắt",
            WslRunState.Running => $"đang chạy ({(wsl.RunningDistros.Count == 0 ? "" : string.Join(", ", wsl.RunningDistros) + "; ")}" +
                $"tiến trình VM {(wsl.VmProcessAlive ? "còn" : "không")})",
            _ => "không xác định",
        };
    }
}

/// <summary>
/// D2.2: sau khi nguoi dung chay `wsl --shutdown`, cho THEO DIEU KIEN (WSL khong con distro chay VA khong con VM), co han,
/// het han thi bao loi - khong bao gio cho co dinh N giay.
/// </summary>
public static class WslStopWaiter
{
    public static bool WaitUntilStopped(Func<WslStatus> read, TimeSpan timeout, TimeSpan poll, Action<TimeSpan> sleep)
    {
        ArgumentNullException.ThrowIfNull(read);
        ArgumentNullException.ThrowIfNull(sleep);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(poll, TimeSpan.Zero);
        var waited = TimeSpan.Zero;
        while (true)
        {
            if (!read().MayBeRunning)
                return true;
            if (waited >= timeout)
                return false;
            sleep(poll);
            waited += poll;
        }
    }
}
