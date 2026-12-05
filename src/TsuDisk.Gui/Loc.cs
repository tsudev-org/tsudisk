using System.Globalization;
using System.Resources;
using System.Windows.Data;
using System.Windows.Markup;

namespace TsuDisk.Gui;

/// <summary>
/// Chuoi giao dien - CHI tieng Viet (ADR-0021 bo quy uoc, PRODUCT_POLICY muc 1): mot tep <c>Resources/Strings.resx</c>,
/// khong do ngon ngu he thong, khong muc chon Ngon ngu. XAML gan qua <c>{g:T PlanTitle}</c>.
/// </summary>
internal sealed class Loc
{
    private static readonly ResourceManager Strings = new("TsuDisk.Gui.Resources.Strings", typeof(Loc).Assembly);

    public static Loc Instance { get; } = new();

    /// <summary>Dinh dang so/ngay theo vi-VN, bat ke ngon ngu he thong.</summary>
    public CultureInfo Culture { get; } = CultureInfo.GetCultureInfo("vi-VN");

    public string this[string key] => Strings.GetString(key, CultureInfo.InvariantCulture) ?? key;

    public string Format(string key, params object[] args) => string.Format(Culture, this[key], args);
}

/// <summary><c>Text="{g:T PlanTitle}"</c> - chuoi tieng Viet tu <see cref="Loc"/>.</summary>
[MarkupExtensionReturnType(typeof(string))]
internal sealed class TExtension(string key) : MarkupExtension
{
    public string Key { get; set; } = key;

    public override object ProvideValue(IServiceProvider serviceProvider) =>
        new Binding($"[{Key}]") { Source = Loc.Instance, Mode = BindingMode.OneTime }.ProvideValue(serviceProvider);
}
