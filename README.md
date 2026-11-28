# YMH219-NotepadApp

Nesne Tabanlı Programlama (YMH 219) ek uygulama ödevi: notları kalıcı olarak saklayan bir **Not Defteri** uygulaması.
Uygulama kapatılıp açılsa bile notlar korunur; notlar JSON dosyasına serileştirilir.

## Kullanılan Teknolojiler
- C# / .NET 8 (`net8.0-windows`)
- Windows Forms
- `System.IO` (File, Path, Directory) – dosya işlemleri
- `System.Text.Json` – serileştirme / seri durumdan çıkarma (ek NuGet paketi gerekmez)
- Visual Studio 2022

## Kurulum ve Çalıştırma
1. Depoyu klonlayın: `git clone https://github.com/<kullanici-adi>/YMH219-NotepadApp.git`
2. `YMH219-NotepadApp.csproj` dosyasını Visual Studio 2022 ile açın (.NET 8 SDK ve "Masaüstü geliştirme" iş yükü gerekir).
3. `F5` ile çalıştırın. (Komut satırı: `dotnet run`)

Notlar `%AppData%\YMH219-NotepadApp\notlar.json` dosyasında saklanır (Yardım → Kayıt Dosyasının Konumu).

## Temel Özellikler
- Başlık + içerikten oluşan not **ekleme, listeleme, düzenleme ve silme**
- Notlar `Not` sınıfı ve `List<Not>` koleksiyonu ile yönetilir
- Her notun **oluşturma ve düzenleme tarihi** tutulur
- Notlar JSON olarak kaydedilir, uygulama açılışında **otomatik yüklenir**
- Seçili notu **düz metin (.txt)** olarak dışa aktarma
- Notları farklı bir JSON dosyasına kaydetme / JSON dosyasından yükleme
- **Hata yönetimi:** dosya yoksa (ilk açılış) sorunsuz başlar; bozuk JSON dosyası silinmeden yedeklenir ve boş listeyle devam edilir; yazma/okuma/erişim hataları kullanıcıya bildirilir
- Kaydedilmemiş değişiklik uyarısı, silme onayı, durum çubuğu geri bildirimleri
- Modern, sade arayüz: kart görünümlü liste, yuvarlatılmış kontroller, **açık/koyu tema** (Görünüm → Koyu Tema)
- İsteğe bağlı geliştirmeler: **başlık/içeriğe göre arama**, **her işlemden sonra otomatik kaydetme** (ekle/düzenle/sil sonrası dosyaya yazılır)

## Proje Yapısı
| Klasör / Dosya | Görev |
|---|---|
| `Models/Not.cs` | Not modeli (Id, Baslik, Icerik, OlusturmaTarihi, DuzenlemeTarihi) |
| `Services/NotDeposu.cs` | `List<Not>` yönetimi, JSON kaydet/yükle, .txt dışa aktarma |
| `UI/MainForm.cs` | Ana pencere ve olay yönetimi |
| `UI/NotListesi.cs` | Kart görünümlü özel not listesi (owner-draw ListBox) |
| `UI/ModernButton.cs`, `UI/YuvarlakPanel.cs` | Yuvarlatılmış köşeli özel kontroller |
| `UI/Tema.cs`, `UI/TemaRenkTablosu.cs` | Açık / koyu tema renk paleti |
| `Program.cs` | Giriş noktası |

Katmanlar ayrıdır: arayüz (`UI`) veri işlemlerini yalnızca `NotDeposu` üzerinden yapar.

## Ekran Görüntüleri
> `screenshots/` klasörüne kendi ekran görüntülerinizi ekleyip aşağıdaki bağlantıları güncelleyin.

![Ana ekran] ![alt text](<Ekran görüntüsü 2026-11-29 013911.png>)

## Bilinen Sınırlamalar / Geliştirme Notları
- Düz metin düzenleyici kullanılır (RichTextBox ile biçimlendirme yoktur).
- Tema tercihi uygulama kapatılınca hatırlanmaz (her açılışta açık tema).
- Kategori/etiket desteği yoktur.
- Yalnızca Windows'ta çalışır (Windows Forms).

## Öğrenci Bilgileri
- Ad Soyad: SelimYağbasan
- Öğrenci No: 250541111
