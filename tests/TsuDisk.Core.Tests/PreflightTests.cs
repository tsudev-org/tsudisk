using System.Text;
using TsuDisk.Core.Execution;
using TsuDisk.Core.Health;
using TsuDisk.Core.Model;
using TsuDisk.Core.Planning;
using TsuDisk.Core.Safety;
using TsuDisk.Core.Serialization;
using static TsuDisk.Core.Tests.Fixtures;

namespace TsuDisk.Core.Tests;

/// <summary>DISK_AND_WSL_SAFETY D1, D2, D4.2 - ADR-0015 (phieu WR1-DISK).</summary>
public class PreflightTests
{
    private static readonly RunOptions Real = new(false, "/tmp/tsudisk-test/run-wr1", "test");

    private static readonly WslStatus RunningWithVhdxOnC = new(WslRunState.Running, ["Ubuntu"], true,
        [@"C:\Users\u\AppData\Local\wsl\{1}\ext4.vhdx"]);

    private static (FakeBackend Backend, MemoryJournalStore Store, Plan Plan) ExtendC()
    {
        var layout = RealMachine20261116();
        var plan = ExtendPlanner.Plan(layout, WinReOnPartition4, new ExtendRequest('C')).Plan!;
        return (new FakeBackend(layout, WinReOnPartition4), new MemoryJournalStore(), plan);
    }

    private static Plan DeleteE(DiskLayout layout) => DeletePartitionPlanner.Plan(layout, new DeletePartitionRequest('E')).Plan!;

    [Fact]
    public void Low_free_space_on_target_blocks_before_any_disk_call()
    {
        var (backend, store, plan) = ExtendC();
        backend.Space['C'] = new VolumeSpace(100 * Units.GiB, 10 * Units.GiB);

        var journal = new PlanRunner(backend, store).Run(plan, Real);

        Assert.Equal(RunState.Aborted, journal.State);
        Assert.Empty(backend.Calls);
        Assert.Contains(journal.Messages, m => m.Contains("10.0%", StringComparison.Ordinal) && m.Contains("--xac-nhan-o-day C", StringComparison.Ordinal));
    }

    [Fact]
    public void Low_free_space_passes_only_when_the_letter_was_typed_back()
    {
        var (backend, store, plan) = ExtendC();
        backend.Space['C'] = new VolumeSpace(100 * Units.GiB, 10 * Units.GiB);

        var wrongLetter = new PlanRunner(backend, store).Run(plan, Real with { ConfirmedLowSpace = new HashSet<char> { 'E' } });
        Assert.Equal(RunState.Aborted, wrongLetter.State);

        var journal = new PlanRunner(backend, new MemoryJournalStore()).Run(plan, Real with { ConfirmedLowSpace = new HashSet<char> { 'C' } });
        Assert.Equal(RunState.Succeeded, journal.State);
        Assert.Contains(journal.Messages, m => m.Contains("đã gõ lại C", StringComparison.Ordinal));
    }

    [Fact]
    public void Exactly_fifteen_percent_free_is_allowed()
    {
        var (backend, _, plan) = ExtendC();
        backend.Space['C'] = new VolumeSpace(100 * Units.GiB, 15 * Units.GiB);

        Assert.Empty(Preflight.Evaluate(plan, backend).Issues);
    }

    [Fact]
    public void System_drive_is_checked_even_when_not_touched()
    {
        var layout = RealMachine20261116();
        var backend = new FakeBackend(layout, WinReOnPartition4);
        backend.Space['C'] = new VolumeSpace(100 * Units.GiB, 5 * Units.GiB);

        var report = Preflight.Evaluate(DeleteE(layout), backend);

        var issue = Assert.Single(report.Issues);
        Assert.Equal(('C', PreflightCode.LowFreeSpace), (issue.Letter, issue.Code));
        Assert.Contains(report.Facts, f => f.StartsWith("C: (ổ hệ thống)", StringComparison.Ordinal));
        // O bi xoa khong con ton tai sau ke hoach: khong do dung luong cua no.
        Assert.DoesNotContain(report.Facts, f => f.StartsWith("E: (", StringComparison.Ordinal));
    }

    [Fact]
    public void Dirty_volume_blocks_and_cannot_be_confirmed_away()
    {
        var (backend, store, plan) = ExtendC();
        backend.Dirty.Add('C');

        var journal = new PlanRunner(backend, store).Run(plan, Real with { ConfirmedLowSpace = new HashSet<char> { 'C' } });

        Assert.Equal(RunState.Aborted, journal.State);
        Assert.Empty(backend.Calls);
        Assert.Contains(journal.Messages, m => m.Contains("chkdsk C: /scan", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(WslRunState.Running, RunState.Aborted)]
    [InlineData(WslRunState.Unknown, RunState.Aborted)]
    [InlineData(WslRunState.Stopped, RunState.Succeeded)]
    public void Vhdx_on_resized_volume_blocks_unless_wsl_is_proven_stopped(WslRunState state, RunState expected)
    {
        var (backend, store, plan) = ExtendC();
        backend.Wsl = RunningWithVhdxOnC with { State = state };

        var journal = new PlanRunner(backend, store).Run(plan, Real);

        Assert.Equal(expected, journal.State);
        if (expected == RunState.Aborted)
        {
            Assert.Empty(backend.Calls);
            Assert.Contains(journal.Messages, m => m.Contains("wsl --shutdown", StringComparison.Ordinal) && m.Contains("ext4.vhdx", StringComparison.Ordinal));
        }
    }

    [Fact]
    public void Vhdx_on_untouched_volume_does_not_block()
    {
        var (backend, store, plan) = ExtendC();
        backend.Wsl = RunningWithVhdxOnC with { VhdxPaths = [@"\\?\G:\wsl\Ubuntu\ext4.vhdx"] };

        Assert.Equal(RunState.Succeeded, new PlanRunner(backend, store).Run(plan, Real).State);
    }

    [Fact]
    public void Deleting_the_volume_that_holds_a_running_vhdx_is_blocked()
    {
        var layout = RealMachine20261116();
        var backend = new FakeBackend(layout, WinReOnPartition4)
        {
            Wsl = RunningWithVhdxOnC with { VhdxPaths = [@"E:\wsl\docker\ext4.vhdx"] },
        };

        var issue = Assert.Single(Preflight.Evaluate(DeleteE(layout), backend).Issues);

        Assert.Equal((PreflightCode.WslVhdxInUse, 'E', false), (issue.Code, issue.Letter, issue.Confirmable));
    }

    [Fact]
    public void Rename_is_not_a_geometry_change_and_skips_preflight()
    {
        var layout = RealMachine20261116();
        var backend = new FakeBackend(layout, WinReOnPartition4) { Wsl = RunningWithVhdxOnC with { VhdxPaths = [@"E:\ext4.vhdx"] } };
        backend.Space['C'] = new VolumeSpace(100 * Units.GiB, 1 * Units.GiB);
        var plan = RenamePlanner.Plan(layout, new HashSet<char> { 'C', 'E', 'G' }, new RenameRequest('E', NewLabel: "Kho")).Plan!;

        var journal = new PlanRunner(backend, new MemoryJournalStore()).Run(plan, Real);

        Assert.False(Preflight.Applies(plan));
        Assert.Equal(RunState.Succeeded, journal.State);
        Assert.Equal(0, backend.WslReads);
    }

    [Fact]
    public void Dry_run_records_the_block_but_still_completes()
    {
        var (backend, store, plan) = ExtendC();
        backend.Wsl = RunningWithVhdxOnC;

        var journal = new PlanRunner(backend, store).Run(plan, Real with { DryRun = true });

        Assert.Equal(RunState.DryRunCompleted, journal.State);
        Assert.Contains(journal.Messages, m => m.StartsWith("Chạy thử: lần chạy thật sẽ bị chặn", StringComparison.Ordinal));
    }

    [Fact]
    public void Unreadable_measurements_are_logged_and_do_not_block()
    {
        var (backend, store, plan) = ExtendC();
        backend.Space['C'] = null;

        var journal = new PlanRunner(backend, store).Run(plan, Real);

        Assert.Equal(RunState.Succeeded, journal.State);
        Assert.Contains(journal.Messages, m => m.Contains("không đọc được dung lượng", StringComparison.Ordinal));
    }

    [Fact]
    public void Probe_failure_aborts_instead_of_guessing()
    {
        var (backend, store, plan) = ExtendC();
        backend.ThrowOnWsl = true;

        var journal = new PlanRunner(backend, store).Run(plan, Real);

        Assert.Equal(RunState.Aborted, journal.State);
        Assert.Empty(backend.Calls);
    }

    [Theory]
    [InlineData(@"C:\Users\u\ext4.vhdx", 'C')]
    [InlineData(@"\\?\d:\wsl\ext4.vhdx", 'D')]
    [InlineData(@"\\server\share\ext4.vhdx", null)]
    [InlineData("ext4.vhdx", null)]
    public void Drive_of_vhdx_path(string path, char? expected) => Assert.Equal(expected, WslStatus.DriveOf(path));

    [Fact]
    public void Waiter_polls_until_condition_and_never_sleeps_blindly()
    {
        var reads = 0;
        var sleeps = new List<TimeSpan>();
        var ok = WslStopWaiter.WaitUntilStopped(() => ++reads < 4 ? RunningWithVhdxOnC : WslStatus.None,
            TimeSpan.FromSeconds(60), TimeSpan.FromSeconds(1), sleeps.Add);

        Assert.True(ok);
        Assert.Equal(4, reads);
        Assert.Equal(3, sleeps.Count);
    }

    [Fact]
    public void Waiter_reports_timeout()
    {
        var sleeps = 0;
        var ok = WslStopWaiter.WaitUntilStopped(() => RunningWithVhdxOnC with { State = WslRunState.Unknown },
            TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(1), _ => sleeps++);

        Assert.False(ok);
        Assert.Equal(5, sleeps);
    }

    [Fact]
    public void Health_status_warning_blocks_writes()
    {
        var health = new DiskHealth(0, "SSD", "SSD", "Warning", ["OK"], 40, 70, 3, 0, 0, 1200);

        Assert.False(HealthEvaluator.Evaluate(health).AllowsWrites);
    }

    // ---- D4.2: lan chay sau phat hien lan chay bi ngat ----

    private sealed class TempDir : IDisposable
    {
        public string Path { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "tsudisk-wr1-" + Guid.NewGuid().ToString("N"));

        public TempDir() => Directory.CreateDirectory(Path);

        public void Dispose() => Directory.Delete(Path, recursive: true);
    }

    private sealed class DirStore(string dir) : IJournalStore
    {
        public void Save(RunJournal journal)
        {
            Directory.CreateDirectory(dir);
            File.WriteAllText(System.IO.Path.Combine(dir, InterruptedRuns.JournalFile), TsuDiskJson.Serialize(journal), Encoding.UTF8);
        }
    }

    /// <summary>Gia lap mat dien: nhat ky dung lai o trang thai Running sau khi buoc <paramref name="failAt"/> bat dau.</summary>
    private static string WriteInterrupted(string root, string name, string failAt)
    {
        var (backend, _, plan) = ExtendC();
        backend.FailOn.Add(failAt);
        var dir = Path.Combine(root, name);
        var store = new MemoryJournalStore();
        new PlanRunner(backend, store).Run(plan, Real with { RunDirectory = dir });
        // Ban luu cuoi cung con trang thai Running va co buoc dang Running = TRUOC co, SAU khong.
        var cut = store.Saved.Last(j => j.State == RunState.Running && j.Steps.Any(s => s.Status == StepStatus.Running));
        new DirStore(dir).Save(cut);
        return dir;
    }

    [Fact]
    public void Run_interrupted_inside_a_disk_step_blocks_the_next_run()
    {
        using var tmp = new TempDir();
        WriteInterrupted(tmp.Path, "20261205-100000-a", "resize");

        var runs = InterruptedRuns.Find(tmp.Path);

        Assert.Single(runs);
        Assert.Contains("--da-xu-ly", InterruptedRuns.Describe(runs), StringComparison.Ordinal);
    }

    [Fact]
    public void Run_interrupted_during_read_only_steps_or_dry_run_does_not_block()
    {
        using var tmp = new TempDir();
        WriteInterrupted(tmp.Path, "20261205-100000-a", "scan");
        WriteInterrupted(tmp.Path, "20261205-100001-b" + InterruptedRuns.DryRunSuffix, "resize");

        Assert.Empty(InterruptedRuns.Find(tmp.Path));
    }

    [Fact]
    public void Marking_resolved_unblocks()
    {
        using var tmp = new TempDir();
        var dir = WriteInterrupted(tmp.Path, "20261205-100000-a", "resize");

        InterruptedRuns.MarkResolved(dir, DateTimeOffset.UnixEpoch);
        InterruptedRuns.MarkResolved(dir, DateTimeOffset.UnixEpoch);

        Assert.Empty(InterruptedRuns.Find(tmp.Path));
    }

    [Fact]
    public void Corrupt_journal_blocks_because_its_effect_is_unknown()
    {
        using var tmp = new TempDir();
        var dir = Path.Combine(tmp.Path, "20261205-100000-x");
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, InterruptedRuns.JournalFile), "{ hỏng");

        Assert.Throws<DiskOperationException>(() => InterruptedRuns.Find(tmp.Path));
    }

    [Fact]
    public void Plan_execution_refuses_new_work_while_an_interrupted_run_is_unresolved()
    {
        using var tmp = new TempDir();
        var old = WriteInterrupted(tmp.Path, "20261205-100000-a", "resize");
        var (backend, _, plan) = ExtendC();

        var blocked = PlanExecution.Run(backend, d => new DirStore(d), plan, tmp.Path, dryRun: false, "test", new DateTime(2026, 12, 5, 11, 0, 0));
        Assert.Equal(RunState.Aborted, blocked.Journal.State);
        Assert.Empty(backend.Calls);
        Assert.Contains(blocked.Journal.Messages, m => m.Contains("bị ngắt", StringComparison.Ordinal));

        var dry = PlanExecution.Run(backend, d => new DirStore(d), plan, tmp.Path, dryRun: true, "test", new DateTime(2026, 12, 5, 11, 0, 1));
        Assert.Equal(RunState.DryRunCompleted, dry.Journal.State);

        InterruptedRuns.MarkResolved(old, DateTimeOffset.UnixEpoch);
        var ok = PlanExecution.Run(backend, d => new DirStore(d), plan, tmp.Path, dryRun: false, "test", new DateTime(2026, 12, 5, 11, 0, 2));
        Assert.Equal(RunState.Succeeded, ok.Journal.State);
    }
}
