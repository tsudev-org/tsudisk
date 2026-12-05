using System.Globalization;
using System.Text;
using TsuDisk.Core.Planning;
using TsuDisk.Core.Serialization;

namespace TsuDisk.Core.Execution;

/// <summary>Ket qua mot lan chay: nhat ky + thu muc chua plan.json/journal.json/ban sao luu.</summary>
public sealed record PlanExecutionResult(RunJournal Journal, string RunDirectory);

/// <summary>
/// Mot duong chay ke hoach dung CHUNG cho CLI va giao dien (ADR-0009): tao thu muc lan chay
/// <c>&lt;goc&gt;/yyyyMMdd-HHmmss-&lt;id&gt;[-chay-thu]</c>, ghi <c>plan.json</c> TRUOC khi cham dia, roi giao cho
/// <see cref="PlanRunner"/> (van tay bo cuc, kiem lai truoc moi buoc ghi, hoan tac, SafetyGuard). Khong co nhanh rieng
/// cho giao dien: giao dien chi khac cach hoi xac nhan va cach hien tien do.
/// </summary>
public static class PlanExecution
{
    public static string RunDirectoryName(Plan plan, DateTime now, bool dryRun)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return $"{now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture)}-{plan.Id}{(dryRun ? "-chay-thu" : "")}";
    }

    /// <param name="backend">Backend that (Windows) hoac gia (test).</param>
    /// <param name="storeFor">Tao kho nhat ky cho thu muc lan chay (ban that: FileJournalStore cua TsuDisk.Windows).</param>
    /// <param name="logRoot">Thu muc goc nhat ky, mac dinh %ProgramData%\TsuDisk\nhat-ky.</param>
    /// <param name="progress">Goi sau MOI lan luu nhat ky (tien do tung buoc); null = khong bao.</param>
    /// <param name="confirmedLowSpace">Chu cai o nguoi dung da go lai de chay tiep du trong duoi 15% (ADR-0015).</param>
    public static PlanExecutionResult Run(IDiskBackend backend, Func<string, IJournalStore> storeFor, Plan plan, string logRoot,
        bool dryRun, string toolVersion, DateTime now, Action<RunJournal>? progress = null, IReadOnlySet<char>? confirmedLowSpace = null)
    {
        ArgumentNullException.ThrowIfNull(backend);
        ArgumentNullException.ThrowIfNull(storeFor);
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentException.ThrowIfNullOrEmpty(logRoot);
        // D4.2: doc nhat ky cu TRUOC khi tao thu muc lan chay moi (thu muc moi chua co journal.json nen khong tu chan minh).
        string? unresolved = null;
        if (!dryRun)
        {
            try
            {
                var runs = InterruptedRuns.Find(logRoot);
                if (runs.Count > 0)
                    unresolved = InterruptedRuns.Describe(runs);
            }
            catch (DiskOperationException ex)
            {
                unresolved = ex.Message;
            }
        }
        var runDirectory = Path.Combine(logRoot, RunDirectoryName(plan, now, dryRun));
        Directory.CreateDirectory(runDirectory);
        File.WriteAllText(Path.Combine(runDirectory, "plan.json"), TsuDiskJson.Serialize(plan), Encoding.UTF8);
        var inner = storeFor(runDirectory);
        IJournalStore store = progress is null ? inner : new ReportingStore(inner, progress);
        if (unresolved is not null)
        {
            var aborted = new RunJournal(Path.GetFileName(runDirectory), plan, RunState.Aborted,
                [.. plan.Steps.Select(st => new StepRecord(st.Index, st.Kind, st.Title, StepStatus.Pending, null, null, null))],
                [unresolved], toolVersion);
            store.Save(aborted);
            return new PlanExecutionResult(aborted, runDirectory);
        }
        var journal = new PlanRunner(backend, store).Run(plan, new RunOptions(dryRun, runDirectory, toolVersion, confirmedLowSpace));
        return new PlanExecutionResult(journal, runDirectory);
    }

    private sealed class ReportingStore(IJournalStore inner, Action<RunJournal> progress) : IJournalStore
    {
        public void Save(RunJournal journal)
        {
            inner.Save(journal);
            progress(journal);
        }
    }
}
