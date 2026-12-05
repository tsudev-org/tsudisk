using System.Globalization;
using System.Text;
using System.Text.Json;
using Ed25519 = Org.BouncyCastle.Math.EC.Rfc8032.Ed25519;

namespace TsuDisk.Core.Pro.License;

/// <summary>Loai giay phep (<c>kind</c>).</summary>
public enum TsuLicenseKind { Pro, Donor }

/// <summary>Ly do <c>.tsulic</c> bi tu choi. Moi loi deu dan toi trang thai mien phi.</summary>
public enum TsuLicenseError { Malformed, UnknownKey, BadSignature, UnsupportedVersion, InvalidPayload, WrongProduct, Revoked }

/// <summary>Noi dung <c>.tsulic</c> DA kiem chu ky, san pham va danh sach thu hoi.</summary>
/// <param name="ProUntil">Giay Unix; 0 = khong co Pro (giay phep ung ho).</param>
public sealed record TsuLicense(string Id, TsuLicenseKind Kind, string Product, long IssuedAt, long ProUntil)
{
    /// <summary>Giay phep het han van duoc tra ve (de nhac gia han) ⇒ hoi ham nay truoc khi mo Pro.</summary>
    public bool IsProAt(DateTimeOffset now) => Kind == TsuLicenseKind.Pro && ProUntil > now.ToUnixTimeSeconds();
}

public sealed record TsuLicenseResult(TsuLicense? License, TsuLicenseError? Error)
{
    public bool IsValid => License is not null;
}

/// <summary>
/// Kiem giay phep ngoai tuyen <c>.tsulic</c> (PRODUCT_POLICY 7.4, ADR-0008 bo quy uoc muc 2.4, ADR-0014 muc 2.5) - cung hop dong
/// voi <c>tsu_license.dart</c> cua tsumind-ui-flutter va vector <c>templates/tsulic/vectors.json</c>.
/// Dang <c>b64url(payload).b64url(sig).kid</c>; chu ky Ed25519 tinh tren BYTE payload (JSON chuan hoa: dung 6 truong, khoa sap xep,
/// khong khoang trang). Khong mang, khong tep.
/// </summary>
public sealed class TsuLicenseVerifier
{
    /// <summary>Chuoi dai hon bi tu choi truoc khi giai ma (giay phep that &lt; 350 ky tu).</summary>
    public const int MaxLength = 1024;

    private const long MaxSeconds = 253402300799;   // 31/12/9999 23:59:59 UTC
    private static readonly string[] Fields = ["issued_at", "kind", "lic_id", "pro_until", "product", "v"];   // da sap xep Ordinal

    /// <summary>Moi cach ma hoa y cua diem bac &lt;= 8 tren edwards25519 - khoa nhu vay ai cung gia duoc chu ky.</summary>
    private static readonly HashSet<string> SmallOrder = new(StringComparer.Ordinal)
    {
        new string('0', 64),
        "01" + new string('0', 62),
        "26e8958fc2b227b045c3f489f2ef98f0d5dfac05d3c63339b13802886d53fc05",
        "c7176a703d4dd84fba3c0b760d10670f2a2053fa2c39ccc64ec7fd7792ac037a",
        "ec" + string.Concat(Enumerable.Repeat("ff", 30)) + "7f",
        "ed" + string.Concat(Enumerable.Repeat("ff", 30)) + "7f",
        "ee" + string.Concat(Enumerable.Repeat("ff", 30)) + "7f",
    };

    private readonly string product;
    private readonly Dictionary<string, byte[]> keys;

    /// <param name="publicKeys"><c>kid</c> (<c>tsu-lic-&lt;nam&gt;</c>) → khoa cong khai Ed25519 32 byte ghim luc dung.</param>
    public TsuLicenseVerifier(string product, IReadOnlyDictionary<string, byte[]> publicKeys)
    {
        ArgumentNullException.ThrowIfNull(publicKeys);
        if (!IsProductCode(product)) throw new ArgumentException("Ma san pham sai khuon", nameof(product));
        this.product = product;
        keys = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        foreach (var (kid, key) in publicKeys)
        {
            if (!IsKid(kid)) throw new ArgumentException($"kid sai khuon: {kid}", nameof(publicKeys));
            if (key is not { Length: 32 } || SmallOrder.Contains(Convert.ToHexStringLower(key)))
                throw new ArgumentException($"Khoa cong khai {kid} khong hop le", nameof(publicKeys));
            keys[kid] = (byte[])key.Clone();
        }
    }

    /// <param name="revokedIds"><c>revoked_lic</c> trong ban ke phien ban DA kiem chu ky gan nhat.</param>
    public TsuLicenseResult Verify(string? text, IReadOnlySet<string>? revokedIds = null)
    {
        if (text is null || text.Length > MaxLength) return Fail(TsuLicenseError.Malformed);
        var parts = text.Trim().Split('.');
        if (parts.Length != 3) return Fail(TsuLicenseError.Malformed);
        var payload = Base64Url.TryDecode(parts[0]);
        var sig = Base64Url.TryDecode(parts[1]);
        if (payload is null || sig is null) return Fail(TsuLicenseError.Malformed);
        if (!keys.TryGetValue(parts[2], out var key)) return Fail(TsuLicenseError.UnknownKey);
        // BouncyCastle kiem S < L (RFC 8032 muc 5.1.7) - di ban S + L bi tu choi.
        if (sig.Length != 64 || !Ed25519.Verify(sig, 0, key, 0, payload, 0, payload.Length))
            return Fail(TsuLicenseError.BadSignature);

        var (license, error) = Parse(payload);
        if (license is null) return Fail(error);
        if (license.Product != "*" && license.Product != product) return Fail(TsuLicenseError.WrongProduct);
        if (revokedIds?.Contains(license.Id) == true) return Fail(TsuLicenseError.Revoked);
        return new TsuLicenseResult(license, null);
    }

    private static (TsuLicense?, TsuLicenseError) Parse(byte[] bytes)
    {
        string source;
        JsonDocument doc;
        try
        {
            source = new UTF8Encoding(false, true).GetString(bytes);
            doc = JsonDocument.Parse(source, new JsonDocumentOptions { MaxDepth = 2 });
        }
        catch (Exception e) when (e is JsonException or DecoderFallbackException)
        {
            return (null, TsuLicenseError.InvalidPayload);
        }
        using (doc)
        {
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object) return (null, TsuLicenseError.InvalidPayload);
            if (!root.TryGetProperty("v", out var v) || v.ValueKind != JsonValueKind.Number || !v.TryGetInt64(out var ver) || ver != 1)
                return (null, TsuLicenseError.UnsupportedVersion);
            var names = root.EnumerateObject().Select(p => p.Name).ToList();
            if (names.Count != Fields.Length || !Fields.All(names.Contains)) return (null, TsuLicenseError.InvalidPayload);

            var kindText = Str(root, "kind");
            var prod = Str(root, "product");
            var id = Str(root, "lic_id");
            var issued = Seconds(root, "issued_at");
            var until = Seconds(root, "pro_until");
            TsuLicenseKind? kind = kindText switch { "pro" => TsuLicenseKind.Pro, "donor" => TsuLicenseKind.Donor, _ => null };
            if (kind is null || prod is null || (prod != "*" && !IsProductCode(prod)) || issued is null || until is null
                || id is not { Length: 22 } || Base64Url.TryDecode(id) is not { Length: 16 })
                return (null, TsuLicenseError.InvalidPayload);

            // Dang chuan hoa DUY NHAT ⇒ loai khoa trung, khoang trang, so viet khac. Gia tri da qua khuon tren nen khong can thoat.
            var canonical = string.Create(CultureInfo.InvariantCulture,
                $"{{\"issued_at\":{issued},\"kind\":\"{kindText}\",\"lic_id\":\"{id}\",\"pro_until\":{until},\"product\":\"{prod}\",\"v\":1}}");
            if (!string.Equals(canonical, source, StringComparison.Ordinal)) return (null, TsuLicenseError.InvalidPayload);
            return (new TsuLicense(id, kind.Value, prod, issued.Value, until.Value), default);
        }
    }

    private static string? Str(JsonElement root, string name)
        => root.GetProperty(name) is { ValueKind: JsonValueKind.String } e ? e.GetString() : null;

    private static long? Seconds(JsonElement root, string name)
        => root.GetProperty(name) is { ValueKind: JsonValueKind.Number } e && e.TryGetInt64(out var s) && s is >= 0 and <= MaxSeconds
            ? s : null;

    private static bool IsProductCode(string? s)
        => s is { Length: >= 1 and <= 64 } && IsLowerAlnum(s[0]) && s.All(c => IsLowerAlnum(c) || c is '.' or '_' or '-');

    private static bool IsKid(string s)
        => s.Length == 12 && s.StartsWith("tsu-lic-", StringComparison.Ordinal) && s[8..].All(char.IsAsciiDigit);

    private static bool IsLowerAlnum(char c) => c is >= 'a' and <= 'z' or >= '0' and <= '9';

    private static TsuLicenseResult Fail(TsuLicenseError e) => new(null, e);
}
