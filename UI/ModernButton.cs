using System.Drawing.Drawing2D;

namespace NotepadApp;

/// <summary>Yuvarlatılmış köşeli, hover efektli düz buton.</summary>
public class ModernButton : Button
{
    private Color _dolgu = Color.Transparent, _dolguHover = Color.Gray, _yazi = Color.Black,
                  _kenar = Color.Empty, _yaziPasif = Color.Gray;
    private bool _hover, _basili;

    public int Yaricap { get; set; } = 10;

    public ModernButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        Font = new Font("Segoe UI Semibold", 10F);
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    public void RenkleriAyarla(Color dolgu, Color dolguHover, Color yazi, Color kenar, Color yaziPasif)
    {
        _dolgu = dolgu; _dolguHover = dolguHover; _yazi = yazi; _kenar = kenar; _yaziPasif = yaziPasif;
        Invalidate();
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; _basili = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { _basili = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _basili = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? SystemColors.Control);

        var r = new Rectangle(0, 0, Width - 1, Height - 1);
        using var yol = Cizim.Yuvarlak(r, Yaricap);

        Color dolgu = !Enabled ? Color.Transparent : (_hover || _basili ? _dolguHover : _dolgu);
        using (var firca = new SolidBrush(dolgu)) g.FillPath(firca, yol);

        if (_kenar != Color.Empty)
        {
            using var kalem = new Pen(_kenar);
            g.DrawPath(kalem, yol);
        }

        TextRenderer.DrawText(g, Text, Font, ClientRectangle, Enabled ? _yazi : _yaziPasif,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
            TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }
}
