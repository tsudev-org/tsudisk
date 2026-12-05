using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;
using TsuDisk.Core.Safety;

namespace TsuDisk.Windows;

/// <summary>
/// So do cho tien kiem D1/D2 (ADR-0015): dung luong, dirty bit, trang thai WSL + VHDX. CHI DOC - khong bao gio tat WSL,
/// khong gan/mo VHDX.
/// </summary>
[SupportedOSPlatform("windows")]
public static class PreflightProbe
{
    private const uint FsctlIsVolumeDirty = 0x00090078;
    private const uint VolumeIsDirty = 0x1;
    private const string LxssKey = @"Software\Microsoft\Windows\CurrentVersion\Lxss";
    private static readonly TimeSpan WslTimeout = TimeSpan.FromSeconds(15);

    public static char SystemDriveLetter =>
        char.ToUpperInvariant(Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows))?.FirstOrDefault() ?? 'C');

    public static VolumeSpace? ReadVolumeSpace(char driveLetter)
    {
        try
        {
            var drive = new DriveInfo($"{char.ToUpperInvariant(driveLetter)}:\\");
            return drive.IsReady ? new VolumeSpace(drive.TotalSize, drive.TotalFreeSpace) : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return null;
        }
    }

    /// <summary>FSCTL_IS_VOLUME_DIRTY - khong phu thuoc ngon ngu nhu output cua `fsutil dirty query`.</summary>
    public static bool? IsVolumeDirty(char driveLetter)
    {
        try
        {
            using var handle = File.OpenHandle($@"\\.\{char.ToUpperInvariant(driveLetter)}:", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            var buffer = Marshal.AllocHGlobal(sizeof(uint));
            try
            {
                if (!NativeMethods.DeviceIoControl(handle, FsctlIsVolumeDirty, IntPtr.Zero, 0, buffer, sizeof(uint), out var returned, IntPtr.Zero)
                    || returned < sizeof(uint))
                    return null;
                return ((uint)Marshal.ReadInt32(buffer) & VolumeIsDirty) != 0;
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    public static WslStatus ReadWsl()
    {
        var vhdx = ListVhdx();
        var vm = VmProcessAlive();
        var wsl = Path.Combine(SystemTools.System32, "wsl.exe");
        if (!File.Exists(wsl))
            return vhdx.Count == 0 && !vm ? WslStatus.None : new WslStatus(vm ? WslRunState.Running : WslRunState.Stopped, [], vm, vhdx);

        var (completed, exitCode, output) = RunWsl(wsl);
        if (!completed)
            return new WslStatus(WslRunState.Unknown, [], vm, vhdx);
        // Thoat khac 0 = "khong co distro nao dang chay"/chua cai distro: dong thong bao khong phai ten distro.
        var names = exitCode == 0 ? WslStatus.ParseRunningNames(output) : [];
        var state = names.Count > 0 || vm ? WslRunState.Running : WslRunState.Stopped;
        return new WslStatus(state, names, vm, vhdx);
    }

    private static bool VmProcessAlive()
    {
        foreach (var name in new[] { "vmmemWSL", "vmmem" })
        {
            var processes = Process.GetProcessesByName(name);
            var alive = processes.Length > 0;
            foreach (var p in processes)
                p.Dispose();
            if (alive)
                return true;
        }
        return false;
    }

    private static (bool Completed, int ExitCode, string Output) RunWsl(string path)
    {
        var info = new ProcessStartInfo(path)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            // wsl.exe in UTF-16LE.
            StandardOutputEncoding = Encoding.Unicode,
            StandardErrorEncoding = Encoding.Unicode,
            WorkingDirectory = SystemTools.System32,
        };
        foreach (var arg in new[] { "--list", "--running", "--quiet" })
            info.ArgumentList.Add(arg);
        try
        {
            using var process = Process.Start(info);
            if (process is null)
                return (false, -1, "");
            var stdout = process.StandardOutput.ReadToEndAsync();
            var stderr = process.StandardError.ReadToEndAsync();
            if (!process.WaitForExit(WslTimeout))
            {
                process.Kill(entireProcessTree: true);
                return (false, -1, "");
            }
            return (true, process.ExitCode, stdout.Result + stderr.Result);
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException or IOException)
        {
            return (false, -1, "");
        }
    }

    /// <summary>D2.5: %LOCALAPPDATA%\wsl\*, %LOCALAPPDATA%\Packages\*\LocalState, Lxss\*\BasePath (moi ho so dang nap).</summary>
    public static IReadOnlyList<string> ListVhdx()
    {
        var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        AddIfExists(found, Path.Combine(local, "wsl"), dir => Path.Combine(dir, "ext4.vhdx"));
        AddIfExists(found, Path.Combine(local, "Packages"), dir => Path.Combine(dir, "LocalState", "ext4.vhdx"));
        try
        {
            foreach (var sid in Registry.Users.GetSubKeyNames())
            {
                using var lxss = Registry.Users.OpenSubKey($@"{sid}\{LxssKey}");
                if (lxss is null)
                    continue;
                foreach (var name in lxss.GetSubKeyNames())
                {
                    using var distro = lxss.OpenSubKey(name);
                    if (distro?.GetValue("BasePath") is not string basePath || basePath.Length == 0)
                        continue;
                    var file = distro.GetValue("VhdFileName") as string is { Length: > 0 } v ? v : "ext4.vhdx";
                    var path = Path.Combine(basePath.StartsWith(@"\\?\", StringComparison.Ordinal) ? basePath[4..] : basePath, file);
                    if (File.Exists(path))
                        found.Add(Path.GetFullPath(path));
                }
            }
        }
        catch (Exception ex) when (ex is System.Security.SecurityException or UnauthorizedAccessException or IOException)
        {
            // Ho so khong doc duoc: van con hai duong quet thu muc o tren.
        }
        return [.. found.Order(StringComparer.OrdinalIgnoreCase)];
    }

    private static void AddIfExists(HashSet<string> found, string root, Func<string, string> candidate)
    {
        try
        {
            if (!Directory.Exists(root))
                return;
            foreach (var dir in Directory.EnumerateDirectories(root))
            {
                var path = candidate(dir);
                if (File.Exists(path))
                    found.Add(Path.GetFullPath(path));
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Thu muc khong doc duoc: bo qua, cac duong khac van quet.
        }
    }

    private static class NativeMethods
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool DeviceIoControl(SafeFileHandle device, uint ioControlCode, IntPtr inBuffer, uint inBufferSize,
            IntPtr outBuffer, uint outBufferSize, out uint bytesReturned, IntPtr overlapped);
    }
}
