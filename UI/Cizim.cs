using System.Drawing.Drawing2D;

namespace NotepadApp;

internal static class Cizim
{
    /// <summary>Köşeleri yuvarlatılmış dikdörtgen yolu üretir.</summary>
    public static GraphicsPath Yuvarlak(Rectangle r, int yaricap)
    {
        int d = Math.Max(2, Math.Min(yaricap * 2, Math.Min(r.Width, r.Height)));
        var p = new GraphicsPath();
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
}
