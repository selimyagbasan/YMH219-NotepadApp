using System.Drawing.Drawing2D;

namespace NotepadApp;

/// <summary>Notları kart görünümünde (başlık, önizleme, tarih) çizen ListBox.</summary>
public class NotListesi : ListBox
{
    private int _hover = -1;
    private Tema _renkler = Tema.Acik;

    public Tema Renkler
    {
        get => _renkler;
        set { _renkler = value; BackColor = value.Yan; Invalidate(); }
    }

    public NotListesi()
    {
        DrawMode = DrawMode.OwnerDrawFixed;
        BorderStyle = BorderStyle.None;
        IntegralHeight = false;
        ItemHeight = Olc(78);
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    private int Olc(int px) => (int)(px * DeviceDpi / 96f);

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int i = IndexFromPoint(e.Location);
        if (i != _hover) { _hover = i; Invalidate(); }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hover != -1) { _hover = -1; Invalidate(); }
    }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= Items.Count || Items[e.Index] is not Not not) return;

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        bool secili = (e.State & DrawItemState.Selected) != 0;

        using (var arka = new SolidBrush(_renkler.Yan)) g.FillRectangle(arka, e.Bounds);

        var kart = Rectangle.Inflate(e.Bounds, -Olc(6), -Olc(3));
        Color dolgu = secili ? _renkler.VurguAcik : (e.Index == _hover ? _renkler.Hover : _renkler.Yan);
        using (var yol = Cizim.Yuvarlak(kart, Olc(10)))
        using (var firca = new SolidBrush(dolgu))
            g.FillPath(firca, yol);

        if (secili)
        {
            var cubuk = new Rectangle(kart.X + Olc(4), kart.Y + Olc(16), Olc(3), kart.Height - Olc(32));
            using var yol = Cizim.Yuvarlak(cubuk, 1);
            using var firca = new SolidBrush(_renkler.Vurgu);
            g.FillPath(firca, yol);
        }

        int x = kart.X + Olc(18), w = kart.Width - Olc(30);
        const TextFormatFlags bayrak = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                                       TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis |
                                       TextFormatFlags.NoPrefix;

        using var fBaslik = new Font("Segoe UI Semibold", 10.5F);
        using var fOnizleme = new Font("Segoe UI", 9F);
        using var fTarih = new Font("Segoe UI", 8F);

        TextRenderer.DrawText(g, not.Baslik, fBaslik, new Rectangle(x, kart.Y + Olc(8), w, Olc(22)), _renkler.Metin, bayrak);
        TextRenderer.DrawText(g, Onizleme(not.Icerik), fOnizleme, new Rectangle(x, kart.Y + Olc(30), w, Olc(20)), _renkler.Soluk, bayrak);
        TextRenderer.DrawText(g, TarihMetni(not.DuzenlemeTarihi), fTarih, new Rectangle(x, kart.Y + Olc(50), w, Olc(16)), _renkler.Vurgu, bayrak);
    }

    private static string Onizleme(string icerik)
    {
        if (string.IsNullOrWhiteSpace(icerik)) return "İçerik yok";
        string tek = string.Join(" ", icerik.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)).Trim();
        return tek.Length > 120 ? tek[..120] : tek;
    }

    private static string TarihMetni(DateTime d)
    {
        if (d.Date == DateTime.Today) return $"Bugün {d:HH:mm}";
        if (d.Date == DateTime.Today.AddDays(-1)) return $"Dün {d:HH:mm}";
        return d.ToString("dd.MM.yyyy");
    }
}
