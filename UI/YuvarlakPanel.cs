using System.Drawing.Drawing2D;

namespace NotepadApp;

/// <summary>Yuvarlatılmış köşeli, kenarlıklı panel (arama kutusu çerçevesi için).</summary>
public class YuvarlakPanel : Panel
{
    private Color _dolgu = Color.White, _kenar = Color.LightGray;
    public int Yaricap { get; set; } = 10;

    public Color DolguRengi { get => _dolgu; set { _dolgu = value; Invalidate(); } }
    public Color KenarRengi { get => _kenar; set { _kenar = value; Invalidate(); } }

    public YuvarlakPanel()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? BackColor);
        var r = new Rectangle(0, 0, Width - 1, Height - 1);
        using var yol = Cizim.Yuvarlak(r, Yaricap);
        using (var firca = new SolidBrush(_dolgu)) g.FillPath(firca, yol);
        using var kalem = new Pen(_kenar);
        g.DrawPath(kalem, yol);
    }
}
