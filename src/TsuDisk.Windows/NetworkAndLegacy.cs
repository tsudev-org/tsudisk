using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using System.Security.Cryptography;
using TsuDisk.Core.Integrity;
using TsuDisk.Core.Pro;

namespace TsuDisk.Windows;

/// <summary>Mo trinh duyet he thong (lien ket trang tinh, khong kem du lieu nguoi dung).</summary>
[SupportedOSPlatform("windows")]
public static class SystemBrowser
{
    /// <summary>
    /// tsudisk.exe chay voi quyen quan tri (app.manifest). ShellExecute mot URL tu tien trinh da nang quyen
    /// se mo trinh duyet CUNG quyen quan tri - trang dang nhap chay elevated la dieu khong ai muon.
    ///
    /// Cach chuan (Raymond Chen, "How can I launch an unelevated process from my elevated process"): nho
    /// CHINH explorer.exe cua desktop (khong nang quyen) goi ShellExecute qua COM ShellWindows ⇒
    /// IShellBrowser ⇒ IShellView ⇒ IShellFolderViewDual.Application.
    ///
    /// DA DO SAI tren Windows 11 that (20/11/2026, WINDOWS-VERIFICATION P2): <c>explorer.exe &lt;url&gt;</c>
    /// tu tien trinh nang quyen BO QUA URL va mo thu muc Documents. Khong lui ve ShellExecute truc tiep
    /// (trinh duyet elevated): that bai ⇒ tra false, nguoi dung dan lien ket da in.
    /// Chi nhan URL https.
    /// </summary>
    public static bool Open(Uri url)
        => url.Scheme == Uri.UriSchemeHttps && TryShellExecuteUnelevated(url.AbsoluteUri);

    /// <summary>
    /// Mo tep bao cao cuc bo (HTML) bang ung dung mac dinh, o quyen thuong. Bao cao HTML co script
    /// (bo loc, phan trang) - khong nen chay trong trinh duyet elevated. Khong duoc ⇒ ShellExecute
    /// truc tiep nhu truoc (tep do chinh cong cu vua ghi, khong phai trang web la).
    /// </summary>
    public static void OpenLocalFile(string path)
    {
        if (!File.Exists(path) || TryShellExecuteUnelevated(Path.GetFullPath(path))) return;
        try { using var p = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(path) { UseShellExecute = true }); }
        catch (Win32Exception) { }
        catch (InvalidOperationException) { }
    }

    private static bool TryShellExecuteUnelevated(string file)
    {
        try
        {
            ShellExecuteUnelevated(file);
            return true;
        }
        catch (COMException) { return false; }
        catch (InvalidCastException) { return false; }
        catch (InvalidOperationException) { return false; }
        catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException) { return false; }
    }

    private static void ShellExecuteUnelevated(string file)
    {
        var type = Type.GetTypeFromCLSID(new Guid("9BA05972-F6A8-11CF-A442-00A0C90A8F39"), throwOnError: true)!;
        var windows = (IShellWindows)Activator.CreateInstance(type)!;
        object loc = 0;          // CSIDL_DESKTOP
        object root = null!;    // VT_EMPTY
        const int SwcDesktop = 8, SwfoNeedDispatch = 1;
        var desktop = windows.FindWindowSW(ref loc, ref root, SwcDesktop, out _, SwfoNeedDispatch)
                      ?? throw new InvalidOperationException("Khong thay cua so desktop cua explorer.");

        var sidTopLevelBrowser = new Guid("4C96BE40-915C-11CF-99D3-00AA004AE837");
        var iidShellBrowser = typeof(IShellBrowser).GUID;
        ((IServiceProvider)desktop).QueryService(ref sidTopLevelBrowser, ref iidShellBrowser, out var browserObj);
        var view = ((IShellBrowser)browserObj).QueryActiveShellView();
        var iidDispatch = new Guid("00020400-0000-0000-C000-000000000046");
        view.GetItemObject(0 /* SVGIO_BACKGROUND */, ref iidDispatch, out var folderView);

        dynamic app = ((dynamic)folderView).Application;   // IShellDispatch2
        app.ShellExecute(file, "", "", "open", 1 /* SW_SHOWNORMAL */);
    }

    // ---- Giao dien COM toi thieu (thu tu vtable PHAI dung; ham giu cho chi de dem o) ----

    [ComImport, Guid("85CB6900-4D95-11CF-960C-0080C7F4EE85"), InterfaceType(ComInterfaceType.InterfaceIsDual)]
    private interface IShellWindows
    {
        void get_Count(); void Item(); void _NewEnum(); void Register(); void RegisterPending();
        void Revoke(); void OnNavigate(); void OnActivated();
        [return: MarshalAs(UnmanagedType.IDispatch)]
        object? FindWindowSW([MarshalAs(UnmanagedType.Struct)] ref object pvarLoc,
                             [MarshalAs(UnmanagedType.Struct)] ref object pvarLocRoot,
                             int swClass, out int phwnd, int swfwOptions);
    }

    [ComImport, Guid("6D5140C1-7436-11CE-8034-00AA006009FA"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IServiceProvider
    {
        void QueryService(ref Guid guidService, ref Guid riid, [MarshalAs(UnmanagedType.Interface)] out object ppvObject);
    }

    [ComImport, Guid("000214E2-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IShellBrowser
    {
        void GetWindow(); void ContextSensitiveHelp(); void InsertMenusSB(); void SetMenuSB(); void RemoveMenusSB();
        void SetStatusTextSB(); void EnableModelessSB(); void TranslateAcceleratorSB(); void BrowseObject();
        void GetViewStateStream(); void GetControlWindow(); void SendControlMsg();
        IShellView QueryActiveShellView();
    }

    [ComImport, Guid("000214E3-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IShellView
    {
        void GetWindow(); void ContextSensitiveHelp(); void TranslateAccelerator(); void EnableModeless();
        void UIActivate(); void Refresh(); void CreateViewWindow(); void DestroyViewWindow(); void GetCurrentInfo();
        void AddPropertySheetPages(); void SaveViewState(); void SelectItem();
        void GetItemObject(uint uItem, ref Guid riid, [MarshalAs(UnmanagedType.Interface)] out object ppv);
    }
}

/// <summary>
/// Cong phien ban cho CLI va GUI (mot cho duy nhat, ADR-0014 muc 2.4): HttpClient KHONG theo chuyen huong, User-Agent chung
/// <c>TsuMIND/tsudisk</c>, header <c>X-Tsu-App</c> theo kenh, dem ban ke trong <see cref="ProContract.DefaultStateDirectory"/>.
/// </summary>
[SupportedOSPlatform("windows")]
public static class VersionGateFactory
{
    public const string UserAgent = "TsuMIND/tsudisk";

    public static string VersionsDirectory => Path.Combine(ProContract.DefaultStateDirectory(), "versions");

    public static HttpClient NewHttpClient(TimeSpan timeout)
    {
#pragma warning disable CA2000 // HttpClient so huu handler (disposeHandler mac dinh = true)
        var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false }) { Timeout = timeout };
#pragma warning restore CA2000
        http.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
        return http;
    }

    public static VersionGate Create(HttpClient http, string version, string channel)
        => new(new HttpVersionSource(http, ProContract.AppHeaderValue(version, channel)),
               new VersionManifestCache(VersionsDirectory), () => DateTimeOffset.UtcNow);
}

/// <summary>
/// Don dau vet ban co tai khoan (ADR-0014 muc 2.2): tep trong <c>%LOCALAPPDATA%\tsudev\tsudisk</c> (Core) + khoa CNG/TPM DPoP
/// <c>tsudev.tsudisk.dpop.v1</c> pham vi nguoi dung. Chay moi lan khoi dong - lan thu hai tro di khong con gi, rat nhanh. Moi loi bi nuot.
/// </summary>
[SupportedOSPlatform("windows")]
public static class LegacyAccountCleanupWindows
{
    public const string LegacyDpopKeyName = "tsudev.tsudisk.dpop.v1";

    private static readonly CngProvider[] Providers =
        [new("Microsoft Platform Crypto Provider"), CngProvider.MicrosoftSoftwareKeyStorageProvider];

    /// <returns>So muc da don (tep + khoa); 0 = khong co gi.</returns>
    public static int Run()
    {
        var removed = LegacyAccountCleanup.Run(ProContract.LegacyStateDirectory());
        foreach (var p in Providers)
        {
            try
            {
                if (CngKey.Exists(LegacyDpopKeyName, p))
                {
                    CngKey.Open(LegacyDpopKeyName, p).Delete();   // Delete() giai phong luon handle
                    removed++;
                }
            }
            catch (CryptographicException) { }
        }
        return removed;
    }
}
