using System.Globalization;
using System.Text;
using TsuDisk.Core.Planning;
using TsuDisk.Core.Serialization;

namespace TsuDisk.Core.Execution;

/// <summary>Mot lan chay cu chua xu ly xong: nhat ky + thu muc cua no.</summary>
public sealed record UnresolvedRun(string RunDirectory, RunJournal Journal);

/// <summary>
/// DISK_AND_WSL_SAFETY D4.2 (ADR-0015 muc 5): lan chay moi PHAI doc nhat ky cu, phat hien buoc bi ngat (co TRUOC ma thieu
/// SAU = trang thai Running) hoac lan chay can nguoi xu ly, va dung lai cho toi khi nguoi dung ghi nhan da xu ly.
/// </summary>
public static class InterruptedRuns
{
    public const string JournalFile = "journal.json";

    /// <summary>Tep danh dau "nguoi dung da xu ly theo huong dan" trong thu muc lan chay.</summary>
    public const string ResolvedMarker = "da-xu-ly.txt";

    public const string DryRunSuffix = "-chay-thu";

    /// <summary>
    /// Lan chay can chan lan chay moi: that (khong phai chay thu), trang thai Running/NeedsAttention, DA cham buoc doi o hoac
    /// WinRE (chi doc suc khoe/quet/sao luu roi bi ngat thi dia khong doi gi), chua co <see cref="ResolvedMarker"/>.
    /// </summary>
    public static bool NeedsResolution(RunJournal journal)
    {
        ArgumentNullException.ThrowIfNull(journal);
        if (journal.State is not (RunState.Running or RunState.NeedsAttention))
            return false;
        return journal.Steps.Any(s => s.Status is not (StepStatus.Pending or StepStatus.Skipped)
            && journal.Plan.Steps.FirstOrDefault(p => p.Index == s.Index) is { } step
            && (step.ChangesDisk || step.Kind is StepKind.DisableWinRe or StepKind.EnableWinRe));
    }

    /// <summary>Quet thu muc goc nhat ky. Tep nhat ky hong cung chan (khong biet lan do da lam gi).</summary>
    public static IReadOnlyList<UnresolvedRun> Find(string logRoot)
    {
        ArgumentException.ThrowIfNullOrEmpty(logRoot);
        if (!Directory.Exists(logRoot))
            return [];
        var found = new List<UnresolvedRun>();
        foreach (var dir in Directory.EnumerateDirectories(logRoot).Order(StringComparer.Ordinal))
        {
            if (dir.EndsWith(DryRunSuffix, StringComparison.Ordinal) || File.Exists(Path.Combine(dir, ResolvedMarker)))
                continue;
            var path = Path.Combine(dir, JournalFile);
            if (!File.Exists(path))
                continue;
            RunJournal? journal;
            try
            {
                journal = TsuDiskJson.DeserializeJournal(File.ReadAllText(path, Encoding.UTF8));
            }
            catch (Exception ex) when (ex is System.Text.Json.JsonException or IOException or NotSupportedException)
            {
                journal = null;
            }
            if (journal is null)
                throw new DiskOperationException($"Nhật ký {path} hỏng - không biết lần chạy đó đã làm gì. Kiểm tra bằng `tsudisk danh-sach`, " +
                    $"rồi ghi nhận bằng `tsudisk nhat-ky \"{path}\" --da-xu-ly`.");
            if (NeedsResolution(journal))
                found.Add(new UnresolvedRun(dir, journal));
        }
        return found;
    }

    /// <summary>Ghi nhan nguoi dung da xu ly theo huong dan (idempotent).</summary>
    public static void MarkResolved(string runDirectory, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrEmpty(runDirectory);
        File.WriteAllText(Path.Combine(runDirectory, ResolvedMarker),
            $"Người dùng ghi nhận đã xử lý lúc {now.ToString("yyyy-MM-dd HH:mm:ss zzz", CultureInfo.InvariantCulture)}.\n", Encoding.UTF8);
    }

    /// <summary>Thong diep chan lan chay moi, kem huong dan cua <see cref="RecoveryAdvisor"/>.</summary>
    public static string Describe(IReadOnlyList<UnresolvedRun> runs)
    {
        ArgumentNullException.ThrowIfNull(runs);
        var sb = new StringBuilder("Có lần chạy trước bị ngắt giữa chừng hoặc cần xử lý - xử lý xong mới chạy việc mới:");
        foreach (var run in runs)
        {
            sb.Append(CultureInfo.InvariantCulture, $" [{Path.GetFileName(run.RunDirectory)}] ");
            sb.Append(string.Join(" ", RecoveryAdvisor.Advise(run.Journal).SkipLast(1)));
            sb.Append(CultureInfo.InvariantCulture, $" Xong thì ghi nhận: `tsudisk nhat-ky \"{Path.Combine(run.RunDirectory, JournalFile)}\" --da-xu-ly`.");
        }
        return sb.ToString();
    }
}
