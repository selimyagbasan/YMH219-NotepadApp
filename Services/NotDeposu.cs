using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace NotepadApp;

/// <summary>
/// Not koleksiyonunu (List&lt;Not&gt;) tutar; JSON serileştirme ve dosya işlemlerini yapar.
/// Hatalar (dosya yok, bozuk JSON, erişim sorunu) çağıran tarafa fırlatılır.
/// </summary>
public class NotDeposu
{
    private static readonly JsonSerializerOptions JsonAyar = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // Türkçe karakterler okunabilir kalsın
    };

    public string VarsayilanYol { get; }
    public List<Not> Notlar { get; private set; } = new();

    public NotDeposu()
    {
        string klasor = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "YMH219-NotepadApp");
        VarsayilanYol = Path.Combine(klasor, "notlar.json");
    }

    /// <summary>JSON dosyasından notları okur. Dosya yoksa FileNotFoundException, bozuksa JsonException fırlatır.</summary>
    public void Yukle(string yol = null)
    {
        yol ??= VarsayilanYol;
        if (!File.Exists(yol))
            throw new FileNotFoundException("Not dosyası bulunamadı.", yol);

        string json = File.ReadAllText(yol, Encoding.UTF8);
        var liste = JsonSerializer.Deserialize<List<Not>>(json, JsonAyar);
        Notlar = liste?.Where(n => n != null).ToList() ?? new List<Not>();
    }

    /// <summary>Notları JSON olarak kaydeder (önce geçici dosyaya yazılır, sonra yerine taşınır).</summary>
    public void Kaydet(string yol = null)
    {
        yol ??= VarsayilanYol;
        string klasor = Path.GetDirectoryName(yol);
        if (!string.IsNullOrEmpty(klasor))
            Directory.CreateDirectory(klasor);

        string json = JsonSerializer.Serialize(Notlar, JsonAyar);
        string gecici = yol + ".tmp";
        File.WriteAllText(gecici, json, Encoding.UTF8);
        File.Move(gecici, yol, overwrite: true);
    }

    /// <summary>Bozuk dosyayı silmeden yeniden adlandırarak yedekler; yedeğin yolunu döndürür.</summary>
    public string BozukDosyayiYedekle(string yol = null)
    {
        yol ??= VarsayilanYol;
        string yedek = yol + ".bozuk-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
        File.Move(yol, yedek);
        return yedek;
    }

    /// <summary>Tek bir notu düz metin (.txt) olarak dışa aktarır.</summary>
    public void DisaAktar(Not not, string yol)
    {
        var sb = new StringBuilder();
        sb.AppendLine(not.Baslik);
        sb.AppendLine(new string('-', Math.Max(3, not.Baslik.Length)));
        sb.AppendLine($"Oluşturma : {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}");
        sb.AppendLine($"Düzenleme : {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}");
        sb.AppendLine();
        sb.Append(not.Icerik);
        File.WriteAllText(yol, sb.ToString(), Encoding.UTF8);
    }

    public void Sil(Not not) => Notlar.Remove(not);
}
