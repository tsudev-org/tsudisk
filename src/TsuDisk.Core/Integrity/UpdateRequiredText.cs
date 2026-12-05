namespace TsuDisk.Core.Integrity;

/// <summary>
/// Nguyen van modal khoa (chi tieng Viet, ADR-0021) - chep DUNG tu <c>.standards/docs/APP_INTEGRITY.md</c> muc 2.2 (test doi chieu tung chu).
/// <c>{0}</c> = ban moi, <c>{1}</c> = ban dang chay.
/// </summary>
public sealed record UpdateRequiredText(string Title, string BodyFormat, string Primary, string Secondary)
{
    public static readonly UpdateRequiredText Vi = new(
        "Cần cập nhật ứng dụng",
        "Đã có phiên bản {0}. Để bảo vệ an toàn cho bạn và hệ thống, phiên bản {1} không còn được sử dụng. Vui lòng cập nhật lên phiên bản mới nhất.",
        "Cập nhật ngay",
        "Xuất dữ liệu");

    /// <summary>Khong biet ban moi ⇒ dung chu "mới nhất" cho <c>{mới}</c>.</summary>
    public string Body(AppVersion? latest, AppVersion? current)
        => string.Format(System.Globalization.CultureInfo.InvariantCulture, BodyFormat,
            latest?.Text ?? "mới nhất", current?.Text ?? "?");
}
