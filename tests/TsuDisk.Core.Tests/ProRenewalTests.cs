using TsuDisk.Core.Pro;

namespace TsuDisk.Core.Tests;

/// <summary>
/// PRODUCT_POLICY v1.2.0 muc 7.6 (bo quy uoc v4.0.0) - nhac gia han 7 ngay cuoi + bao het ky mot lan. Sau ca dau
/// la 6 TEST BAT BUOC cua muc 7.6; phan sau: --json/chay tu dong, noi dung nguyen van 7.5/7.6 vi/en.
/// </summary>
public class ProRenewalTests
{
    // Bo quy uoc v10.7+ doi ten he "TsuDEV" -> "TsuMIND" trong nguyen van; chuoi hien thi cua app doi o Phase TM7a (B3).
    // Doi chieu phan con lai cua cau nguyen van; xoa hai hang nay khi TM7a doi chu "TsuDEV" trong app.
    private const string TenMoi = "TsuMIND";
    private const string TenCu = "TsuDEV";

    private static readonly DateTimeOffset Now = ProTestKit.Now;

    private static long Days(double d) => Now.AddDays(d).ToUnixTimeSeconds();

    private static ProRenewalPrompt Prompt(IEntitlementSource src, LocalStateStore state, StringWriter output,
                                           string? answer = "2", Action<string>? open = null)
        => new(src, state, ProTestKit.ClientId, output, () => answer, open ?? (_ => { }));

    // ---- 6 test bat buoc (muc 7.6) ----

    [Fact]
    public void Bat_buoc_1_con_8_ngay_khong_nhac()
    {
        using var kit = new ProTestKit();
        var d = ProRenewal.Decide(kit.Ent(proUntil: Days(8)), null, null, Now, interactive: true);
        Assert.False(d.Show);
        Assert.Equal(ProRenewalReason.NotNearExpiry, d.Reason);
        // Bien: con 7 ngay + 1 giay van chua nhac.
        Assert.False(ProRenewal.Decide(kit.Ent(proUntil: Days(7) + 1), null, null, Now, true).Show);
    }

    [Fact]
    public void Bat_buoc_2_con_7_ngay_nhac()
    {
        using var kit = new ProTestKit();
        var d = ProRenewal.Decide(kit.Ent(proUntil: Days(7)), null, null, Now, interactive: true);
        Assert.Equal(ProRenewalKind.Reminder, d.Kind);
        Assert.Equal(7, d.DaysLeft);
        // {n} lam tron len, toi thieu 1.
        Assert.Equal(1, ProRenewal.Decide(kit.Ent(proUntil: Now.ToUnixTimeSeconds() + 60), null, null, Now, true).DaysLeft);
        Assert.Equal(3, ProRenewal.Decide(kit.Ent(proUntil: Days(2.1)), null, null, Now, true).DaysLeft);
    }

    [Fact]
    public void Bat_buoc_3_mo_2_lan_nhac_2_lan_quay_lai_duoi_30_phut_khong()
    {
        using var kit = new ProTestKit();
        using var dir = new TempDir();
        var state = new LocalStateStore(dir.Path);
        var src = new FakeEntitlementSource(kit.Ent(proUntil: Days(5)));

        Assert.Equal(ProRenewalChoice.Later, Prompt(src, state, new StringWriter()).Run(Now, true));
        Assert.Equal(ProRenewalChoice.Later, Prompt(src, state, new StringWriter()).Run(Now.AddMinutes(1), true));

        var ent = src.Current(Now);
        Assert.Equal(ProRenewalReason.ResumedRecently,
                     ProRenewal.Decide(ent, null, null, Now, true, resumedAfter: TimeSpan.FromMinutes(29)).Reason);
        Assert.True(ProRenewal.Decide(ent, null, null, Now, true, resumedAfter: TimeSpan.FromMinutes(30)).Show);
    }

    [Fact]
    public void Bat_buoc_4_het_han_bao_mot_lan_mo_lai_khong()
    {
        using var kit = new ProTestKit();
        using var dir = new TempDir();
        var state = new LocalStateStore(dir.Path);
        var until = Days(1);

        // May nay thay Pro con han (nhac 1 ngay cuoi)...
        Prompt(new FakeEntitlementSource(kit.Ent(proUntil: until)), state, new StringWriter()).Run(Now, true);
        Assert.Equal(until, state.GetLong(ProRenewal.SeenProUntilKey));

        // ...hai ngay sau JWS moi van ghi pro_until cu (da qua) ⇒ bao het ky dung mot lan.
        var later = Now.AddDays(2);
        var expired = new FakeEntitlementSource(kit.Ent(proUntil: until));
        var out1 = new StringWriter();
        Assert.Equal(ProRenewalChoice.Later, Prompt(expired, state, out1).Run(later, true));
        Assert.Contains(ProRenewal.ExpiredTitle, out1.ToString(), StringComparison.Ordinal);
        Assert.Equal(until, state.GetLong(ProRenewal.NotifiedUntilKey));

        var out2 = new StringWriter();
        Assert.Equal(ProRenewalChoice.NotShown, Prompt(expired, state, out2).Run(later.AddHours(1), true));
        Assert.Equal("", out2.ToString());
    }

    [Fact]
    public void Bat_buoc_5_gia_han_thoi_nhac_ky_sau_bao_lai()
    {
        using var kit = new ProTestKit();
        using var dir = new TempDir();
        var state = new LocalStateStore(dir.Path);
        var first = Days(3);

        Assert.Equal(ProRenewalChoice.Later,
                     Prompt(new FakeEntitlementSource(kit.Ent(proUntil: first)), state, new StringWriter()).Run(Now, true));

        // Gia han som: pro_until = cu + 1 nam ⇒ thoi nhac.
        var renewed = first + (long)TimeSpan.FromDays(365).TotalSeconds;
        var renewedSrc = new FakeEntitlementSource(kit.Ent(proUntil: renewed));
        Assert.Equal(ProRenewalChoice.NotShown, Prompt(renewedSrc, state, new StringWriter()).Run(Now.AddDays(1), true));

        // Ky moi het (khong gia han nua) ⇒ bao het ky lai, du ky truoc da tung "bao".
        state.SetLong(ProRenewal.NotifiedUntilKey, first);
        var after = DateTimeOffset.FromUnixTimeSeconds(renewed).AddDays(1);
        var o = new StringWriter();
        Assert.Equal(ProRenewalChoice.Later, Prompt(renewedSrc, state, o).Run(after, true));
        Assert.Contains(ProRenewal.ExpiredTitle, o.ToString(), StringComparison.Ordinal);
        Assert.Equal(renewed, state.GetLong(ProRenewal.NotifiedUntilKey));
    }

    [Fact]
    public void Bat_buoc_6_ngoai_tuyen_JWS_het_han_khong_nhac_khong_loi()
    {
        using var kit = new ProTestKit();
        // JWS dem tu 8 ngay truoc (song 7 ngay) ⇒ qua exp; pro_until con 2 ngay nhung khong co JWS con han.
        var stale = kit.Sign(ProTestKit.Claims(proUntil: Days(2), iat: Now.AddDays(-8)));
        var src = new CachedEntitlementSource(stale, kit.Verifier());
        using var dir = new TempDir();
        var output = new StringWriter();
        var prompt = new ProRenewalPrompt(src, new LocalStateStore(dir.Path), ProTestKit.ClientId, output,
                                          () => throw new InvalidOperationException("khong duoc hoi"), _ => { });

        Assert.Equal(ProRenewalChoice.NotShown, prompt.Run(Now, interactive: true));
        Assert.Equal("", output.ToString());
        Assert.Equal(ProRenewalReason.NoEntitlement, ProRenewal.Decide(src.Current(Now), null, null, Now, true).Reason);
    }

    // ---- Cac ca bo sung ----

    [Fact]
    public void Chua_tung_thay_Pro_tren_may_nay_thi_khong_bao_het_ky()
    {
        using var kit = new ProTestKit();
        // Tai khoan co Pro tu nam ngoai, dang nhap may moi: JWS dau tien da het ky ⇒ khong "bao het ky".
        var d = ProRenewal.Decide(kit.Ent(proUntil: Days(-300)), seenProUntil: null, notifiedUntil: null, Now, true);
        Assert.Equal(ProRenewalReason.NeverHadProHere, d.Reason);
        Assert.False(ProRenewal.Decide(kit.Ent(proUntil: 0), 0, null, Now, true).Show);
    }

    [Theory]
    [InlineData("--json")]
    [InlineData("--dong-y")]
    public void Khong_hien_khi_chay_tu_dong(string flag)
    {
        using var kit = new ProTestKit();
        _ = flag; // CLI: --json/--dong-y/--xac-nhan hay vao/ra bi chuyen huong ⇒ interactive = false
        using var dir = new TempDir();
        var output = new StringWriter();
        var prompt = new ProRenewalPrompt(new FakeEntitlementSource(kit.Ent(proUntil: Days(2))),
                                          new LocalStateStore(dir.Path), ProTestKit.ClientId, output,
                                          () => throw new InvalidOperationException("khong duoc cho phim"), _ => { });

        Assert.Equal(ProRenewalChoice.NotShown, prompt.Run(Now, interactive: false));
        Assert.Equal("", output.ToString());
        Assert.False(File.Exists(Path.Combine(dir.Path, LocalStateStore.FileName)));
    }

    [Fact]
    public void Chon_1_mo_trang_Pro()
    {
        using var kit = new ProTestKit();
        using var dir = new TempDir();
        string? opened = null;
        var prompt = new ProRenewalPrompt(new FakeEntitlementSource(kit.Ent(proUntil: Days(2))),
                                          new LocalStateStore(dir.Path), "tsudisk", new StringWriter(),
                                          () => "1", u => opened = u);
        Assert.Equal(ProRenewalChoice.Renew, prompt.Run(Now, true));
        Assert.Equal("https://tsudev.com/pro?app=tsudisk", opened);
    }

    [Fact]
    public void Noi_dung_nguyen_van_vi()
    {
        using var _ = Loc.Use(AppLanguage.Vi);
        Assert.Equal("Gia hạn TsuDEV Pro", ProRenewal.ReminderTitle);
        Assert.Equal("Gói TsuDEV Pro của bạn hết hạn sau 3 ngày (ngày 23/11/2026). Gia hạn để giữ huy hiệu và giao diện Pro. Nếu không gia hạn, tài khoản sẽ trở về bản miễn phí; mọi tính năng và dữ liệu trên thiết bị vẫn giữ nguyên.",
                     ProRenewal.ReminderBody(3, "23/11/2026"));
        Assert.Equal("TsuDEV Pro đã hết hạn", ProRenewal.ExpiredTitle);
        Assert.Equal("Tài khoản đã trở về bản miễn phí: huy hiệu và giao diện Pro đã tắt. Mọi tính năng và dữ liệu trên thiết bị vẫn giữ nguyên.",
                     ProRenewal.ExpiredBody);
        Assert.Equal(("Gia hạn", "Để sau", "Đóng"), (ProRenewal.RenewButton, ProRenewal.LaterButton, ProRenewal.CloseButton));
        Assert.Equal("TsuDEV Pro 490.000 ₫ cho 1 năm, KHÔNG tự gia hạn. Gia hạn sớm được cộng thêm 1 năm vào thời hạn còn lại. Hết hạn mà chưa gia hạn, tài khoản trở về bản miễn phí: huy hiệu và giao diện Pro tắt; mọi tính năng và dữ liệu trên thiết bị vẫn giữ nguyên.",
                     ProRenewal.PurchaseTerms);
    }

    [Fact]
    public void Noi_dung_nguyen_van_en()
    {
        using var _ = Loc.Use(AppLanguage.En);
        Assert.Equal("Renew TsuDEV Pro", ProRenewal.ReminderTitle);
        Assert.Equal("Your TsuDEV Pro expires in 3 days (on November 23, 2026). Renew to keep the Pro badge and Pro themes. If you don't renew, your account returns to the free version; all features and data on your devices stay intact.",
                     ProRenewal.ReminderBody(3, "November 23, 2026"));
        Assert.Equal("TsuDEV Pro has expired", ProRenewal.ExpiredTitle);
        Assert.Equal("Your account is back on the free version: the Pro badge and Pro themes are off. All features and data on your devices stay intact.",
                     ProRenewal.ExpiredBody);
        Assert.Equal(("Renew", "Later", "Close"), (ProRenewal.RenewButton, ProRenewal.LaterButton, ProRenewal.CloseButton));
        Assert.Equal("TsuDEV Pro 490,000 ₫ for 1 year, does NOT renew automatically. Renewing early adds 1 year to your remaining time. If it expires without renewal, your account returns to the free version: the Pro badge and Pro themes are turned off; all features and data on your devices stay intact.",
                     ProRenewal.PurchaseTerms);
    }

    [Theory]
    [InlineData(AppLanguage.Vi)]
    [InlineData(AppLanguage.En)]
    public void Nhac_7_6_va_cau_dinh_vi_3_7_3_khop_nguyen_van_ban_quy_uoc(AppLanguage lang)
    {
        var policy = File.ReadAllText(Path.Combine(RepoRoot(), ".standards", "docs", "PRODUCT_POLICY.md"))
            .Replace("\r\n", "\n", StringComparison.Ordinal).Replace("\n     ", " ", StringComparison.Ordinal)
            .Replace(TenMoi, TenCu, StringComparison.Ordinal);
        using var _ = Loc.Use(lang);
        var (n, date) = lang == AppLanguage.Vi ? ("{n}", "{ngày}") : ("{n}", "{date}");
        Assert.Contains(ProRenewal.ReminderBody(0, date).Replace(" 0 ", $" {n} ", StringComparison.Ordinal), policy, StringComparison.Ordinal);
        Assert.Contains(ProRenewal.ExpiredBody, policy, StringComparison.Ordinal);
        Assert.Contains(ProRenewal.Positioning, policy, StringComparison.Ordinal);
        // SYN1: khong con chu "dam may"/"cloud" trong noi dung Pro.
        foreach (var t in new[] { ProRenewal.ReminderBody(3, date), ProRenewal.ExpiredBody, ProRenewal.PurchaseTerms, ProRenewal.Positioning })
        {
            Assert.DoesNotContain("đám mây", t, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("cloud", t, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("đồng bộ", t, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public void Dieu_khoan_7_5_khop_nguyen_van_ban_quy_uoc_dong_bo()
    {
        var policy = File.ReadAllText(Path.Combine(RepoRoot(), ".standards", "docs", "PRODUCT_POLICY.md"))
            // Runner Windows checkout voi CRLF (core.autocrlf) - chuan hoa truoc khi noi dong, neu khong test chi dat tren Linux.
            .Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace("\n  - (en): ", " ", StringComparison.Ordinal).Replace("\n  ", " ", StringComparison.Ordinal)
            .Replace(TenMoi, TenCu, StringComparison.Ordinal);
        using (Loc.Use(AppLanguage.Vi))
            Assert.Contains(ProRenewal.PurchaseTerms.Replace("490.000 ₫", "{giá}", StringComparison.Ordinal), policy, StringComparison.Ordinal);
        using (Loc.Use(AppLanguage.En))
            Assert.Contains(ProRenewal.PurchaseTerms.Replace("490,000 ₫", "{price}", StringComparison.Ordinal), policy, StringComparison.Ordinal);
    }

    [Fact]
    public void CLI_chi_in_noi_dung_va_lien_ket_khong_cho_phim()
    {
        using var kit = new ProTestKit();
        using var dir = new TempDir();
        var state = new LocalStateStore(dir.Path);
        var output = new StringWriter();
        var prompt = new ProRenewalPrompt(new FakeEntitlementSource(kit.Ent(proUntil: Days(3))), state, "tsudisk",
                                          output, readLine: null, _ => throw new InvalidOperationException("khong mo"));

        Assert.Equal(ProRenewalChoice.Later, prompt.Run(Now, true));
        var text = output.ToString();
        Assert.Contains(ProRenewal.ReminderTitle, text, StringComparison.Ordinal);
        Assert.Contains("https://tsudev.com/pro?app=tsudisk", text, StringComparison.Ordinal);
        Assert.DoesNotContain("> ", text, StringComparison.Ordinal);
        Assert.DoesNotContain("[1]", text, StringComparison.Ordinal);
    }

    private static string RepoRoot()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d is not null && !Directory.Exists(Path.Combine(d.FullName, ".standards"))) d = d.Parent;
        return d?.FullName ?? throw new DirectoryNotFoundException(".standards");
    }
}
