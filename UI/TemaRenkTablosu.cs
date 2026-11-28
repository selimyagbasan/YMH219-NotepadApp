namespace NotepadApp;

/// <summary>Menü ve durum çubuğunu temaya uygun çizmek için renk tablosu.</summary>
internal class TemaRenkTablosu : ProfessionalColorTable
{
    private readonly Tema t;

    public TemaRenkTablosu(Tema tema)
    {
        t = tema;
        UseSystemColors = false;
    }

    public override Color MenuItemSelected => t.VurguAcik;
    public override Color MenuItemBorder => t.VurguAcik;
    public override Color MenuItemSelectedGradientBegin => t.VurguAcik;
    public override Color MenuItemSelectedGradientEnd => t.VurguAcik;
    public override Color MenuItemPressedGradientBegin => t.VurguAcik;
    public override Color MenuItemPressedGradientMiddle => t.VurguAcik;
    public override Color MenuItemPressedGradientEnd => t.VurguAcik;
    public override Color MenuBorder => t.Kenar;
    public override Color ToolStripBorder => t.Kenar;
    public override Color ToolStripDropDownBackground => t.Arkaplan;
    public override Color ImageMarginGradientBegin => t.Arkaplan;
    public override Color ImageMarginGradientMiddle => t.Arkaplan;
    public override Color ImageMarginGradientEnd => t.Arkaplan;
    public override Color MenuStripGradientBegin => t.Arkaplan;
    public override Color MenuStripGradientEnd => t.Arkaplan;
    public override Color StatusStripGradientBegin => t.Yan;
    public override Color StatusStripGradientEnd => t.Yan;
    public override Color SeparatorDark => t.Kenar;
    public override Color SeparatorLight => t.Kenar;
    public override Color CheckBackground => t.VurguAcik;
    public override Color CheckSelectedBackground => t.VurguAcik;
    public override Color CheckPressedBackground => t.VurguAcik;
}
