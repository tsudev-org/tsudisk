using System.IO;
using System.Windows;
using System.Windows.Navigation;
using Microsoft.Win32;
using TsuDisk.Core.Pro;
using TsuDisk.Core.Pro.License;
using TsuDisk.Windows;

namespace TsuDisk.Gui;

/// <summary>
/// Ma kich hoat TsuMIND Pro trong GUI (ADR-0014 muc 2.5): chon tep <c>.tsulic</c> hoac dan chuoi, kiem NGOAI TUYEN, chi luu ma da qua kiem.
/// Khong mang, khong tai khoan. Che do chup man hinh: trang thai MAU "mien phi", khong doc tep nao.
/// </summary>
internal sealed partial class LicenseWindow : Window
{
    private readonly bool _sample;
    private readonly LicenseStore _store = new(ProContract.DefaultStateDirectory());
    private readonly TsuLicenseVerifier _verifier = new(ProContract.ClientId, LicenseKeys.Production);

    public LicenseWindow(bool sample = false)
    {
        _sample = sample;
        InitializeComponent();
        SourceInitialized += (_, _) => ThemeManager.ApplyTitleBar(this);
        Loc.Instance.LanguageChanged += OnLanguageChanged;
        Closed += (_, _) => Loc.Instance.LanguageChanged -= OnLanguageChanged;
        Render();
    }

    private static IReadOnlySet<string> Revoked() => RevokedLicenses.FromCache(VersionGateFactory.VersionsDirectory, DateTimeOffset.UtcNow);

    private void OnLanguageChanged(object? sender, EventArgs e) => Render();

    private TsuLicense? Current()
    {
        if (_sample) return null;
        try { return _store.Current(_verifier, Revoked()); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
    }

    private void Render()
    {
        var lic = Current();
        var now = DateTimeOffset.UtcNow;
        StateText.Text = lic switch
        {
            { } l when l.IsProAt(now) => Loc.Instance.Format("LicenseStatePro", Date(l.ProUntil)),
            { Kind: TsuLicenseKind.Pro } l => Loc.Instance.Format("LicenseStateExpired", Date(l.ProUntil)),
            _ => Loc.Instance["LicenseStateFree"],
        };
        BadgeText.Text = Loc.Instance["LicenseStateDonor"];
        BadgeText.Visibility = lic?.Kind == TsuLicenseKind.Donor ? Visibility.Visible : Visibility.Collapsed;
        RemoveButton.Visibility = lic is null ? Visibility.Collapsed : Visibility.Visible;
    }

    private static string Date(long unix) => DateTimeOffset.FromUnixTimeSeconds(unix).ToLocalTime().ToString("d", Loc.Instance.Culture);

    private void OnPickFile(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = "TsuMIND (*.tsulic)|*.tsulic|*.*|*.*", CheckFileExists = true };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            if (new FileInfo(dialog.FileName).Length > TsuLicenseVerifier.MaxLength)
            {
                Show(Loc.Instance["LicenseErr_Malformed"]);
                return;
            }
            Import(File.ReadAllText(dialog.FileName));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Show(Loc.Instance["LicenseErr_Read"]);
        }
    }

    private void OnImport(object sender, RoutedEventArgs e) => Import(CodeBox.Text);

    private void Import(string text)
    {
        if (_sample) return;
        TsuLicenseResult result;
        try { result = _store.Import(text, _verifier, Revoked()); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Show(Loc.Instance["LicenseErr_Read"]);
            return;
        }
        Show(result.IsValid ? Loc.Instance["LicenseImported"] : Loc.Instance[ErrorKey(result.Error)]);
        if (result.IsValid) CodeBox.Clear();
        Render();
    }

    /// <summary>Moi <see cref="TsuLicenseError"/> co chuoi <c>LicenseErr_*</c> o ca hai tep resx (ResxParityTests).</summary>
    private static string ErrorKey(TsuLicenseError? error) => "LicenseErr_" + error;

    private void OnRemove(object sender, RoutedEventArgs e)
    {
        if (_sample) return;
        try
        {
            _store.Remove();
            Show(Loc.Instance["LicenseRemoved"]);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Show(Loc.Instance["LicenseErr_Read"]);
        }
        Render();
    }

    private void OnBuy(object sender, RequestNavigateEventArgs e)
    {
        SystemBrowser.Open(new Uri(ProContract.ProUrl(ProContract.ClientId)));
        e.Handled = true;
    }

    private void Show(string message)
    {
        MessageText.Text = message;
        MessageText.Visibility = Visibility.Visible;
    }

    /// <summary>Dua cua so ra ngoai man hinh de chup anh (khong nhay len desktop).</summary>
    internal void PrepareForCapture()
    {
        ShowInTaskbar = false;
        WindowStartupLocation = WindowStartupLocation.Manual;
        Left = -32000;
        Top = -32000;
    }
}
