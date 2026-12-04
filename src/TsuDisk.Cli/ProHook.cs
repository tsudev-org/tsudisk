using System.Globalization;
using System.Runtime.Versioning;
using TsuDisk.Core.Pro;
using TsuDisk.Core.Pro.License;
using TsuDisk.Windows;

namespace TsuDisk.Cli;

/// <summary>
/// TsuMIND Pro trong CLI (ADR-0007 muc 1-3, ADR-0014 muc 2.5): ma kich hoat ngoai tuyen <c>.tsulic</c>, KHONG tai khoan, KHONG mang.
/// Ban mien phi du moi tinh nang. Moi su co doc tep bi nuot: Pro KHONG BAO GIO lam hong lenh dia.
/// </summary>
[SupportedOSPlatform("windows")]
internal static class ProHook
{
    /// <summary>In mot lan khi ban moi don dau vet tai khoan cu (ADR-0014 muc 2.6).</summary>
    public const string LegacyNotice =
        "Tài khoản TsuMIND không còn dùng trong TsuDisk: đã xóa phiên đăng nhập cũ trên máy này. Dữ liệu chỉ ở máy bạn - xem https://disk.tsumind.com/quyen-rieng-tu/";

    private static TsuLicenseVerifier Verifier() => new(ProContract.ClientId, LicenseKeys.Production);

    private static LicenseStore Store() => new(ProContract.DefaultStateDirectory());

    /// <summary><c>revoked_lic</c> tu ban ke da dem (khong mang).</summary>
    private static IReadOnlySet<string> Revoked() => RevokedLicenses.FromCache(VersionGateFactory.VersionsDirectory, DateTimeOffset.UtcNow);

    /// <summary>Lenh in ket qua cho may doc hoac chay tu dong thi khong hien nhac Pro.</summary>
    public static bool IsInteractive(CliArgs cli) =>
        !cli.Has("json") && !cli.Has("dong-y") && !cli.Has("xac-nhan")
        && !Console.IsInputRedirected && !Console.IsOutputRedirected
        && cli.Command is not ("phien-ban" or "tro-giup" or "kich-hoat");

    /// <summary>
    /// Nhac gia han / bao het ky (PRODUCT_POLICY 7.6 - chi nguoi co giay phep Pro tren may nay) o dau lenh tuong tac. CHI IN, khong cho
    /// phim, khong doi ma thoat. Khong co <c>.tsulic</c> ⇒ khong in, khong tao tep.
    /// </summary>
    public static void Run(CliArgs cli)
    {
        if (!IsInteractive(cli)) return;
        try
        {
            var store = Store();
            if (store.Read() is null) return;
            var source = new StoredLicenseSource(store, Verifier(), Revoked());
            var state = new LocalStateStore(ProContract.DefaultStateDirectory());
            new ProRenewalPrompt(source, state, ProContract.ClientId, Console.Out, readLine: null, _ => { }).Run(DateTimeOffset.UtcNow, true);
        }
#pragma warning disable CA1031 // thong bao Pro la phu - khong bao gio chan lenh dia
        catch (Exception)
#pragma warning restore CA1031
        {
        }
    }

    /// <summary>
    /// <c>tsudisk kich-hoat</c> (xem) | <c>kich-hoat &lt;tep .tsulic | ma&gt;</c> (nhap) | <c>kich-hoat --go</c> (go). Kiem ngoai tuyen,
    /// chi luu ma DA qua kiem chu ky.
    /// </summary>
    public static int Activate(CliArgs cli)
    {
        var store = Store();
        if (cli.Has("go"))
        {
            Console.WriteLine(store.Remove() ? "Đã gỡ mã kích hoạt khỏi máy này." : "Máy này chưa có mã kích hoạt.");
            return ExitCodes.Ok;
        }
        var verifier = Verifier();
        if (cli.Positionals.Count == 0)
        {
            PrintStatus(store.Current(verifier, Revoked()));
            return ExitCodes.Ok;
        }
        if (cli.Positionals.Count != 1)
            throw new UsageException("Cần đúng một tệp .tsulic hoặc một mã, ví dụ: tsudisk kich-hoat D:\\tsudisk.tsulic");

        var input = cli.Positionals[0];
        string text;
        if (File.Exists(input))
        {
            if (new FileInfo(input).Length > TsuLicenseVerifier.MaxLength)
            {
                Console.Error.WriteLine("Tệp quá lớn - không phải mã kích hoạt TsuMIND.");
                return ExitCodes.Failed;
            }
            text = File.ReadAllText(input);
        }
        else
        {
            text = input;
        }

        var result = store.Import(text, verifier, Revoked());
        if (!result.IsValid)
        {
            Console.Error.WriteLine(ErrorText(result.Error));
            return ExitCodes.Failed;
        }
        Console.WriteLine("Đã nhập mã kích hoạt.");
        PrintStatus(result.License);
        return ExitCodes.Ok;
    }

    private static void PrintStatus(TsuLicense? lic)
    {
        if (lic is null)
        {
            Console.WriteLine("Gói: Miễn phí - TsuDisk dùng đủ mọi chức năng, không cần tài khoản.");
            Console.WriteLine("Ủng hộ tác giả bằng TsuMIND Pro (không bắt buộc): " + ProContract.ProUrl(ProContract.ClientId));
            Console.WriteLine("Đã có mã kích hoạt: tsudisk kich-hoat <tệp .tsulic>");
            return;
        }
        var now = DateTimeOffset.UtcNow;
        if (lic.IsProAt(now))
            Console.WriteLine("Gói: TsuMIND Pro - còn hạn đến " + Date(lic.ProUntil));
        else if (lic.Kind == TsuLicenseKind.Pro)
            Console.WriteLine("Gói: TsuMIND Pro đã hết hạn ngày " + Date(lic.ProUntil) + " - TsuDisk vẫn dùng đủ mọi chức năng.");
        else
            Console.WriteLine("Gói: Miễn phí");
        Console.WriteLine("Huy hiệu: " + (lic.Kind == TsuLicenseKind.Donor ? "[Ủng hộ]" : lic.IsProAt(now) ? "[Pro]" : "không"));
        Console.WriteLine("Mã kích hoạt chỉ kiểm trên máy này, không gửi đi đâu. Gỡ: tsudisk kich-hoat --go");
    }

    private static string ErrorText(TsuLicenseError? e) => e switch
    {
        TsuLicenseError.UnknownKey => "Mã kích hoạt được ký bằng khóa mà bản TsuDisk này chưa biết. Hãy cập nhật TsuDisk rồi thử lại.",
        TsuLicenseError.BadSignature => "Mã kích hoạt không đúng chữ ký (bị sửa hoặc chép thiếu).",
        TsuLicenseError.WrongProduct => "Mã kích hoạt này dành cho sản phẩm TsuMIND khác.",
        TsuLicenseError.Revoked => "Mã kích hoạt này đã bị thu hồi.",
        TsuLicenseError.UnsupportedVersion => "Mã kích hoạt dùng định dạng mới hơn bản TsuDisk này. Hãy cập nhật TsuDisk.",
        _ => "Đây không phải mã kích hoạt TsuMIND hợp lệ.",
    };

    private static string Date(long unix)
        => DateTimeOffset.FromUnixTimeSeconds(unix).ToLocalTime().ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
}
