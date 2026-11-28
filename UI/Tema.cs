namespace NotepadApp;

/// <summary>Uygulamanın renk paleti. Açık ve koyu olmak üzere iki hazır tema vardır.</summary>
public sealed class Tema
{
    public Color Arkaplan, Yan, Kenar, Hover;
    public Color Metin, Soluk;
    public Color Vurgu, VurguHover, VurguAcik;
    public Color Tehlike, TehlikeAcik;
    public Color Girdi;

    private static Color H(string hex) => ColorTranslator.FromHtml(hex);

    public static readonly Tema Acik = new()
    {
        Arkaplan = H("#FFFFFF"), Yan = H("#F7F8FA"), Kenar = H("#E5E7EB"), Hover = H("#EEF0F4"),
        Metin = H("#111827"), Soluk = H("#6B7280"),
        Vurgu = H("#4F46E5"), VurguHover = H("#4338CA"), VurguAcik = H("#E8EAFE"),
        Tehlike = H("#DC2626"), TehlikeAcik = H("#FEE2E2"),
        Girdi = H("#FFFFFF")
    };

    public static readonly Tema Koyu = new()
    {
        Arkaplan = H("#16181D"), Yan = H("#1D2026"), Kenar = H("#2F343E"), Hover = H("#262A33"),
        Metin = H("#F3F4F6"), Soluk = H("#9CA3AF"),
        Vurgu = H("#6366F1"), VurguHover = H("#818CF8"), VurguAcik = H("#2A2D4F"),
        Tehlike = H("#F87171"), TehlikeAcik = H("#3B1D1F"),
        Girdi = H("#262A33")
    };
}
