using System.Runtime.Versioning;
using TsuDisk.Core.Integrity;
using TsuDisk.Core.Pro;
using TsuDisk.Windows;

namespace TsuDisk.Cli;

/// <summary>
/// Cong phien ban truoc moi lenh (ADR-0012 muc 7, 9; ADR-0014 muc 2.4). Quyet dinh nam o <see cref="CommandGate"/> (Core, co test bang
/// moi lenh); lop nay chi noi day HttpClient + dem qua <see cref="VersionGateFactory"/>. Chay cho MOI ban da cai, khong can dang nhap;
/// chay ca khi <c>--json</c>/<c>--dong-y</c>/chuyen huong I/O - neu khong thi do la cua bo qua cong. Moi loi mang ⇒ chay lenh binh thuong.
/// </summary>
[SupportedOSPlatform("windows")]
internal static class CliGate
{
    /// <returns><c>null</c> = cho chay lenh; so = ma thoat (da in thong bao khoa).</returns>
    public static int? Check(CliArgs cli)
    {
        if (CommandGate.IsAllowedWhenLocked(cli.Command))
            return null;   // khong mang
        var channel = ProContract.DetectChannel(Environment.ProcessPath);
        GateDecision? decision;
        HttpClient? http = null;
        try
        {
            decision = CommandGate.EvaluateAsync(
                cli.Command,
                () =>
                {
                    http = VersionGateFactory.NewHttpClient(VersionGate.FetchTimeout);
                    return VersionGateFactory.Create(http, Commands.ToolVersion, channel);
                },
                channel, Commands.ToolVersion, CancellationToken.None).GetAwaiter().GetResult();
        }
#pragma warning disable CA1031 // cong la phu: moi su co ⇒ khong khoa, lenh dia chay tiep
        catch (Exception)
#pragma warning restore CA1031
        {
            decision = null;
        }
        finally
        {
            http?.Dispose();
        }
        return CommandGate.MustBlock(cli.Command, decision) ? PrintLocked(cli, decision!, channel) : null;
    }

    private static int PrintLocked(CliArgs cli, GateDecision decision, string channel)
    {
        if (cli.Has("json"))
        {
            Console.WriteLine(CommandGate.LockedJson(decision, channel));
        }
        else
        {
            foreach (var line in CommandGate.LockedLines(decision, channel))
                Console.Error.WriteLine(line);
        }
        return ExitCodes.UpdateRequired;
    }
}
