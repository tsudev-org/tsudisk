using System.Xml.Linq;

namespace TsuDisk.Core.Tests.Presentation;

/// <summary>
/// ADR-0021 bo quy uoc (PRODUCT_POLICY muc 1): CHI tieng Viet - mot tep chuoi <c>Strings.resx</c>, khong tep dich ngon ngu
/// khac, khong do ngon ngu he thong, khong muc chon Ngon ngu. Doc thang ma nguon TsuDisk.Gui (project WPF khong chay tren
/// Linux): khoa nao XAML/ma dung cung co.
/// </summary>
public class ResxParityTests
{
    private static Dictionary<string, string> Load(string file) =>
        XDocument.Load(DocumentationConsistencyTests.RepoPath("src", "TsuDisk.Gui", "Resources", file))
            .Root!.Elements("data").ToDictionary(e => e.Attribute("name")!.Value, e => e.Element("value")!.Value);

    private static string GuiDir => DocumentationConsistencyTests.RepoPath("src", "TsuDisk.Gui");

    private static IEnumerable<string> GuiSources() => Directory.EnumerateFiles(GuiDir, "*.*", SearchOption.TopDirectoryOnly)
        .Where(f => f.EndsWith(".xaml", StringComparison.Ordinal) || f.EndsWith(".cs", StringComparison.Ordinal));

    [Fact]
    public void Chi_mot_tep_chuoi_tieng_Viet()
    {
        var files = Directory.EnumerateFiles(Path.Combine(GuiDir, "Resources"), "*.resx").Select(Path.GetFileName).ToList();
        Assert.Equal(["Strings.resx"], files);
        // Tep trung lap la tieng Viet: chuoi tieu bieu, va co dau tieng Viet o phan lon gia tri.
        var strings = Load("Strings.resx");
        Assert.Equal("Thử lại", strings["Retry"]);
        var viet = new System.Text.RegularExpressions.Regex("[ăâđêôơưàáảãạèéẻẽẹìíỉĩịòóỏõọùúủũụỳýỷỹỵ]", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        Assert.True(strings.Values.Count(v => viet.IsMatch(v)) * 10 >= strings.Count * 8, "Strings.resx phai la tieng Viet");
    }

    [Fact]
    public void Khoi_dong_khong_do_ngon_ngu_he_thong_va_khong_co_muc_chon_Ngon_ngu()
    {
        // May dat ngon ngu he thong en mo lan dau ⇒ van tieng Viet: GUI khong doc CurrentUICulture/ngon ngu he thong,
        // khong doi ngon ngu luc chay, chuoi lay theo InvariantCulture tu tep trung lap (E2E G11 khang dinh tren runner en-US).
        foreach (var file in GuiSources())
        {
            var code = File.ReadAllText(file);
            foreach (var banned in new[] { "CurrentUICulture", "GetUserDefaultUILanguage", "SetLanguage", "LanguageChanged", "LanguageChoices", "\"en-US\"" })
                Assert.False(code.Contains(banned, StringComparison.Ordinal), $"{Path.GetFileName(file)} con '{banned}'");
        }
        var loc = File.ReadAllText(Path.Combine(GuiDir, "Loc.cs"));
        Assert.Contains("Strings.GetString(key, CultureInfo.InvariantCulture)", loc, StringComparison.Ordinal);
        Assert.Contains("CultureInfo.GetCultureInfo(\"vi-VN\")", loc, StringComparison.Ordinal);
    }

    [Fact]
    public void EveryPartitionKind_HasLabel()
    {
        var en = Load("Strings.resx");
        foreach (var kind in Enum.GetNames<TsuDisk.Core.Model.PartitionKind>())
            Assert.True(en.ContainsKey($"Kind_{kind}"), $"Thiếu Kind_{kind}");
    }

    [Fact]
    public void EveryStepStatusAndRunState_HasLabel()
    {
        // Giao dien doc Step_{StepStatus} va Run_{RunState} theo ten enum (ADR-0009) - regex KeysUsedInGui khong thay.
        var en = Load("Strings.resx");
        foreach (var status in Enum.GetNames<TsuDisk.Core.Execution.StepStatus>())
            Assert.True(en.ContainsKey($"Step_{status}"), $"Thiếu Step_{status}");
        foreach (var state in Enum.GetNames<TsuDisk.Core.Execution.RunState>())
            Assert.True(en.ContainsKey($"Run_{state}"), $"Thiếu Run_{state}");
    }

    [Fact]
    public void KeysUsedInGui_Exist()
    {
        var keys = Load("Strings.resx").Keys.ToHashSet();
        var pattern = new System.Text.RegularExpressions.Regex(@"\{g:T (\w+)\}|(?:Loc\.Instance|\bl|\bL)(?:\.Format\(|\[)""(\w+)""");
        var used = GuiSources()
            .SelectMany(f => pattern.Matches(File.ReadAllText(f)))
            .Select(m => m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value)
            .ToHashSet();
        Assert.NotEmpty(used);
        Assert.Empty(used.Except(keys));
    }

    [Fact]
    public void Moi_loi_ma_kich_hoat_co_chuoi()
    {
        // LicenseWindow ghep khoa "LicenseErr_" + TsuLicenseError - KeysUsedInGui_Exist khong thay khoa ghep dong.
        var keys = Load("Strings.resx").Keys.ToHashSet();
        foreach (var e in Enum.GetValues<TsuDisk.Core.Pro.License.TsuLicenseError>())
            Assert.Contains("LicenseErr_" + e, keys);
    }

    [Fact]
    public void NoEmDash_InStrings()
    {
        Assert.DoesNotContain(Load("Strings.resx").Values, v => v.Contains((char)0x2014, StringComparison.Ordinal));
    }
}
