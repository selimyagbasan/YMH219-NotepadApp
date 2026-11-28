namespace NotepadApp;

/// <summary>
/// Tek bir notu temsil eden model sınıfı. JSON'a serileştirilir.
/// </summary>
public class Not
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Baslik { get; set; } = "";
    public string Icerik { get; set; } = "";
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

    // ListBox'ta gösterilecek metin
    public override string ToString()
        => $"{Baslik}  ({DuzenlemeTarihi:dd.MM.yyyy HH:mm})";
}
