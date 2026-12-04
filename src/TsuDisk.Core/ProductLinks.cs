namespace TsuDisk.Core;

/// <summary>
/// MOT cho cau hinh dia chi website san pham trong app (TM7b B9, phieu LO-0006): CLI, GUI (x:Static) deu doc tu day.
/// Website: <c>website/site.mjs</c> (cung gia tri - test <c>ProductLinksTests</c> doi chieu).
/// Host cu <c>disk.tsudev.com</c> con 301 sang day tu phien dieu phoi tới TM11 - ban da cai van mo duoc.
/// </summary>
public static class ProductLinks
{
    public const string WebsiteHost = "disk.tsumind.com";
    public const string Website = "https://" + WebsiteHost;
    public static readonly Uri WebsiteUri = new(Website);
}
