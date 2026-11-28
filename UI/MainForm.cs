using System.Text.Json;

namespace NotepadApp;

public class MainForm : Form
{
    // ---- Veri / durum
    private readonly NotDeposu _depo = new();
    private Not _secili;          // Düzenlenen not (null = yeni not)
    private bool _yukleniyor;     // Programatik değişiklikleri olaylardan ayırmak için
    private bool _degisti;        // Kaydedilmemiş değişiklik var mı?
    private Tema _tema = Tema.Acik;

    // ---- Arayüz
    private MenuStrip menu;
    private StatusStrip durum;
    private ToolStripStatusLabel lblDurum;
    private ToolStripMenuItem mKoyu;
    private Panel pnlSol, pnlSolUst, pnlSag, pnlUst, pnlIcerik, pnlAlt, ayrac, cizgi;
    private FlowLayoutPanel akis;
    private YuvarlakPanel aramaKutusu;
    private Label lblBaslik, lblAltBaslik, lblTarih;
    private TextBox txtAra, txtBaslik, txtIcerik;
    private NotListesi lstNotlar;
    private ModernButton btnYeni, btnKaydet, btnDisaAktar, btnSil;

    public MainForm()
    {
        ArayuzuOlustur();
        TemaUygula(Tema.Acik);
        Load += (s, e) => BaslangicYukle();
        FormClosing += (s, e) => { if (!DegisiklikleriOnayla()) e.Cancel = true; };
    }

    // ================================================================ ARAYÜZ
    private void ArayuzuOlustur()
    {
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Notlarım";
        Size = new Size(1040, 680);
        MinimumSize = new Size(820, 520);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10F);
        DoubleBuffered = true;

        // ---------- Sağ: editör
        pnlSag = new Panel { Dock = DockStyle.Fill };

        pnlIcerik = new Panel { Dock = DockStyle.Fill, Padding = new Padding(40, 16, 40, 8) };
        txtIcerik = new TextBox
        {
            Multiline = true, BorderStyle = BorderStyle.None, Dock = DockStyle.Fill,
            ScrollBars = ScrollBars.Vertical, AcceptsReturn = true, AcceptsTab = true,
            Font = new Font("Segoe UI", 11.5F)
        };
        pnlIcerik.Controls.Add(txtIcerik);

        pnlAlt = new Panel { Dock = DockStyle.Bottom, Height = 68, Padding = new Padding(40, 12, 40, 14) };
        akis = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false };
        btnKaydet = new ModernButton { Text = "Kaydet", Size = new Size(110, 40), Margin = new Padding(8, 0, 0, 0) };
        btnDisaAktar = new ModernButton { Text = "Dışa Aktar (.txt)", Size = new Size(150, 40), Margin = new Padding(8, 0, 0, 0) };
        btnSil = new ModernButton { Text = "Sil", Size = new Size(90, 40), Margin = new Padding(8, 0, 0, 0) };
        akis.Controls.Add(btnKaydet);
        akis.Controls.Add(btnDisaAktar);
        akis.Controls.Add(btnSil);
        pnlAlt.Controls.Add(akis);

        pnlUst = new Panel { Dock = DockStyle.Top, Height = 116, Padding = new Padding(40, 26, 40, 0) };
        cizgi = new Panel { Dock = DockStyle.Bottom, Height = 1 };
        lblTarih = new Label { Dock = DockStyle.Top, Height = 30, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9F) };
        txtBaslik = new TextBox
        {
            Dock = DockStyle.Top, BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI Semibold", 22F), PlaceholderText = "Başlıksız not"
        };
        pnlUst.Controls.Add(cizgi);
        pnlUst.Controls.Add(lblTarih);
        pnlUst.Controls.Add(txtBaslik);

        pnlSag.Controls.Add(pnlIcerik);
        pnlSag.Controls.Add(pnlAlt);
        pnlSag.Controls.Add(pnlUst);

        // ---------- Sol: not listesi
        ayrac = new Panel { Dock = DockStyle.Left, Width = 1 };
        pnlSol = new Panel { Dock = DockStyle.Left, Width = 340, Padding = new Padding(16, 20, 8, 0) };
        lstNotlar = new NotListesi { Dock = DockStyle.Fill };

        pnlSolUst = new Panel { Dock = DockStyle.Top, Height = 180 };
        btnYeni = new ModernButton { Text = "+  Yeni Not", Dock = DockStyle.Top, Height = 42 };
        var bosluk2 = new Panel { Dock = DockStyle.Top, Height = 10 };
        aramaKutusu = new YuvarlakPanel { Dock = DockStyle.Top, Height = 42, Padding = new Padding(14, 12, 14, 0) };
        txtAra = new TextBox { Dock = DockStyle.Top, BorderStyle = BorderStyle.None, PlaceholderText = "Notlarda ara..." };
        aramaKutusu.Controls.Add(txtAra);
        var bosluk1 = new Panel { Dock = DockStyle.Top, Height = 10 };
        lblAltBaslik = new Label { Dock = DockStyle.Top, Height = 26, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9F) };
        lblBaslik = new Label
        {
            Text = "Notlarım", Dock = DockStyle.Top, Height = 42,
            TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI Semibold", 20F)
        };
        pnlSolUst.Controls.Add(btnYeni);
        pnlSolUst.Controls.Add(bosluk2);
        pnlSolUst.Controls.Add(aramaKutusu);
        pnlSolUst.Controls.Add(bosluk1);
        pnlSolUst.Controls.Add(lblAltBaslik);
        pnlSolUst.Controls.Add(lblBaslik);

        pnlSol.Controls.Add(lstNotlar);
        pnlSol.Controls.Add(pnlSolUst);

        // ---------- Menü
        menu = new MenuStrip { RenderMode = ToolStripRenderMode.ManagerRenderMode, Padding = new Padding(8, 4, 0, 4) };
        var mDosya = new ToolStripMenuItem("&Dosya");
        mDosya.DropDownItems.Add(MenuOge("&Yeni Not", Keys.Control | Keys.N, (s, e) => YeniNot()));
        mDosya.DropDownItems.Add(MenuOge("&Kaydet", Keys.Control | Keys.S, (s, e) => NotuKaydet()));
        mDosya.DropDownItems.Add(new ToolStripSeparator());
        mDosya.DropDownItems.Add(MenuOge("Seçili Notu .txt Olarak &Dışa Aktar...", Keys.Control | Keys.E, (s, e) => DisaAktar()));
        mDosya.DropDownItems.Add(MenuOge("Notları JSON Dosyasından Y&ükle...", Keys.Control | Keys.O, (s, e) => DosyadanYukle()));
        mDosya.DropDownItems.Add(MenuOge("Notları Farklı Kaydet (JSON)...", Keys.None, (s, e) => FarkliKaydet()));
        mDosya.DropDownItems.Add(new ToolStripSeparator());
        mDosya.DropDownItems.Add(MenuOge("&Çıkış", Keys.Alt | Keys.F4, (s, e) => Close()));

        var mDuzen = new ToolStripMenuItem("D&üzen");
        mDuzen.DropDownItems.Add(MenuOge("Seçili Notu &Sil", Keys.Delete, (s, e) => NotuSil()));

        var mGorunum = new ToolStripMenuItem("&Görünüm");
        mKoyu = new ToolStripMenuItem("Koyu Tema") { CheckOnClick = true };
        mKoyu.CheckedChanged += (s, e) => TemaUygula(mKoyu.Checked ? Tema.Koyu : Tema.Acik);
        mGorunum.DropDownItems.Add(mKoyu);

        var mYardim = new ToolStripMenuItem("&Yardım");
        mYardim.DropDownItems.Add(MenuOge("Kayıt Dosyasının Konumu", Keys.None, (s, e) =>
            MessageBox.Show("Notlar şu dosyada saklanır:\n\n" + _depo.VarsayilanYol, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information)));
        mYardim.DropDownItems.Add(MenuOge("Hakkında", Keys.None, (s, e) =>
            MessageBox.Show("Notlarım\nYMH219 - Nesne Tabanlı Programlama\nFile I/O + JSON Serileştirme", "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information)));
        menu.Items.AddRange(new ToolStripItem[] { mDosya, mDuzen, mGorunum, mYardim });

        // ---------- Durum çubuğu
        durum = new StatusStrip { SizingGrip = false, RenderMode = ToolStripRenderMode.ManagerRenderMode };
        lblDurum = new ToolStripStatusLabel { Spring = true, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9F) };
        durum.Items.Add(lblDurum);

        // Docking sırası: Fill önce, kenara yaslananlar sonra, menü/durum en son
        Controls.Add(pnlSag);
        Controls.Add(ayrac);
        Controls.Add(pnlSol);
        Controls.Add(menu);
        Controls.Add(durum);
        MainMenuStrip = menu;

        // ---------- Olaylar
        btnYeni.Click += (s, e) => YeniNot();
        btnKaydet.Click += (s, e) => NotuKaydet();
        btnSil.Click += (s, e) => NotuSil();
        btnDisaAktar.Click += (s, e) => DisaAktar();
        txtAra.TextChanged += (s, e) => Listele(_secili?.Id);
        txtAra.Enter += (s, e) => aramaKutusu.KenarRengi = _tema.Vurgu;
        txtAra.Leave += (s, e) => aramaKutusu.KenarRengi = _tema.Kenar;
        lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;
        txtBaslik.TextChanged += (s, e) => AlanDegisti();
        txtIcerik.TextChanged += (s, e) => AlanDegisti();
    }

    private static ToolStripMenuItem MenuOge(string metin, Keys kisayol, EventHandler tikla)
    {
        var o = new ToolStripMenuItem(metin);
        if (kisayol != Keys.None) o.ShortcutKeys = kisayol;
        o.Click += tikla;
        return o;
    }

    // ================================================================== TEMA
    private void TemaUygula(Tema t)
    {
        _tema = t;
        SuspendLayout();

        BackColor = t.Arkaplan;
        ForeColor = t.Metin;

        foreach (var p in new Control[] { pnlSag, pnlIcerik, pnlAlt, pnlUst, akis })
            p.BackColor = t.Arkaplan;
        foreach (var p in new Control[] { pnlSol, pnlSolUst })
            p.BackColor = t.Yan;
        ayrac.BackColor = cizgi.BackColor = t.Kenar;

        lblBaslik.BackColor = lblAltBaslik.BackColor = t.Yan;
        lblBaslik.ForeColor = t.Metin;
        lblAltBaslik.ForeColor = t.Soluk;
        lblTarih.BackColor = t.Arkaplan;
        lblTarih.ForeColor = t.Soluk;

        txtBaslik.BackColor = txtIcerik.BackColor = t.Arkaplan;
        txtBaslik.ForeColor = txtIcerik.ForeColor = t.Metin;

        aramaKutusu.BackColor = t.Yan;
        aramaKutusu.DolguRengi = t.Girdi;
        aramaKutusu.KenarRengi = txtAra.Focused ? t.Vurgu : t.Kenar;
        txtAra.BackColor = t.Girdi;
        txtAra.ForeColor = t.Metin;

        lstNotlar.Renkler = t;

        btnYeni.RenkleriAyarla(t.Vurgu, t.VurguHover, Color.White, Color.Empty, t.Soluk);
        btnKaydet.RenkleriAyarla(t.Vurgu, t.VurguHover, Color.White, Color.Empty, t.Soluk);
        btnDisaAktar.RenkleriAyarla(Color.Transparent, t.Hover, t.Metin, t.Kenar, t.Soluk);
        btnSil.RenkleriAyarla(Color.Transparent, t.TehlikeAcik, t.Tehlike, Color.Empty, t.Soluk);

        ToolStripManager.Renderer = new ToolStripProfessionalRenderer(new TemaRenkTablosu(t)) { RoundedEdges = false };
        menu.BackColor = t.Arkaplan;
        MenuRenkle(menu.Items, t);
        durum.BackColor = t.Yan;
        lblDurum.ForeColor = t.Soluk;

        ResumeLayout(true);
        Invalidate(true);
    }

    private static void MenuRenkle(ToolStripItemCollection ogeler, Tema t)
    {
        foreach (ToolStripItem o in ogeler)
        {
            o.ForeColor = t.Metin;
            o.BackColor = t.Arkaplan;
            if (o is ToolStripMenuItem mi) MenuRenkle(mi.DropDownItems, t);
        }
    }

    // =========================================================== BAŞLANGIÇ
    private void BaslangicYukle()
    {
        try
        {
            _depo.Yukle();
            Durum($"{_depo.Notlar.Count} not yüklendi.");
        }
        catch (FileNotFoundException)
        {
            // İlk açılış: dosya henüz yok, hata değil.
            Durum("Kayıtlı not dosyası bulunamadı; ilk kayıtta oluşturulacak.");
        }
        catch (JsonException)
        {
            try
            {
                string yedek = _depo.BozukDosyayiYedekle();
                MessageBox.Show("Not dosyası bozuk olduğu için okunamadı.\nBozuk dosya yedeklendi:\n" + yedek +
                                "\n\nBoş bir not listesiyle başlanıyor.", "Bozuk Dosya", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Not dosyası bozuk ve yedeklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Durum("Bozuk dosya nedeniyle boş liste ile başlandı.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Not dosyası okunamadı: " + ex.Message, "Dosya Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Durum("Dosya okunamadı.");
        }

        Listele(null);
        Doldur(null);
    }

    // ============================================================ LİSTE / FORM
    private void Listele(Guid? seciliId)
    {
        _yukleniyor = true;
        string ara = txtAra.Text.Trim();
        var liste = _depo.Notlar
            .Where(n => ara.Length == 0
                        || n.Baslik.Contains(ara, StringComparison.CurrentCultureIgnoreCase)
                        || n.Icerik.Contains(ara, StringComparison.CurrentCultureIgnoreCase))
            .OrderByDescending(n => n.DuzenlemeTarihi)
            .ToArray();

        lstNotlar.BeginUpdate();
        lstNotlar.Items.Clear();
        lstNotlar.Items.AddRange(liste);
        if (seciliId.HasValue)
            lstNotlar.SelectedItem = liste.FirstOrDefault(n => n.Id == seciliId.Value);
        lstNotlar.EndUpdate();

        lblAltBaslik.Text = ara.Length == 0
            ? $"{_depo.Notlar.Count} not"
            : $"{liste.Length} / {_depo.Notlar.Count} not";
        _yukleniyor = false;
    }

    private void Doldur(Not not)
    {
        _yukleniyor = true;
        txtBaslik.Text = not?.Baslik ?? "";
        txtIcerik.Text = not?.Icerik ?? "";
        lblTarih.Text = not == null
            ? "Yeni not"
            : $"Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}   •   Son düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
        btnSil.Enabled = not != null;
        btnDisaAktar.Enabled = not != null;
        _degisti = false;
        _yukleniyor = false;
    }

    private void AlanDegisti()
    {
        if (_yukleniyor) return;
        _degisti = true;
        Durum("Kaydedilmemiş değişiklik var.");
    }

    private void LstNotlar_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_yukleniyor) return;
        var hedef = lstNotlar.SelectedItem as Not;
        if (hedef == null || hedef == _secili) return;

        if (!DegisiklikleriOnayla())
        {
            // Kullanıcı vazgeçti: eski seçime dön
            _yukleniyor = true;
            if (_secili != null) lstNotlar.SelectedItem = _secili; else lstNotlar.ClearSelected();
            _yukleniyor = false;
            return;
        }

        _secili = hedef;
        Doldur(hedef);
        _yukleniyor = true;
        lstNotlar.SelectedItem = hedef;
        _yukleniyor = false;
    }

    // =============================================================== İŞLEMLER
    private void YeniNot()
    {
        if (!DegisiklikleriOnayla()) return;
        _secili = null;
        _yukleniyor = true;
        lstNotlar.ClearSelected();
        _yukleniyor = false;
        Doldur(null);
        txtBaslik.Focus();
        Durum("Yeni not oluşturuluyor.");
    }

    private bool NotuKaydet()
    {
        string baslik = txtBaslik.Text.Trim();
        if (baslik.Length == 0)
        {
            MessageBox.Show("Lütfen notun başlığını girin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtBaslik.Focus();
            return false;
        }

        bool yeni = _secili == null;
        if (yeni)
        {
            _secili = new Not();
            _depo.Notlar.Add(_secili);
        }
        _secili.Baslik = baslik;
        _secili.Icerik = txtIcerik.Text;
        _secili.DuzenlemeTarihi = DateTime.Now;

        try
        {
            _depo.Kaydet();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Not dosyaya kaydedilemedi: " + ex.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        Listele(_secili.Id);
        Doldur(_secili);
        Durum(yeni ? "Not eklendi ve kaydedildi." : "Not güncellendi ve kaydedildi.");
        return true;
    }

    private void NotuSil()
    {
        if (_secili == null)
        {
            MessageBox.Show("Silmek için listeden bir not seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        var onay = MessageBox.Show($"\"{_secili.Baslik}\" notu silinsin mi?", "Silme Onayı",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (onay != DialogResult.Yes) return;

        _depo.Sil(_secili);
        try { _depo.Kaydet(); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Silme işlemi dosyaya yazılamadı: " + ex.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        _secili = null;
        Listele(null);
        Doldur(null);
        Durum("Not silindi.");
    }

    private void DisaAktar()
    {
        if (_secili == null)
        {
            MessageBox.Show("Dışa aktarmak için listeden bir not seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (_degisti && !DegisiklikleriOnayla()) return;
        if (_secili == null) return;

        using var sfd = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = DosyaAdiTemizle(_secili.Baslik) + ".txt"
        };
        if (sfd.ShowDialog() != DialogResult.OK) return;

        try
        {
            _depo.DisaAktar(_secili, sfd.FileName);
            Durum("Not dışa aktarıldı: " + sfd.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Dışa aktarma başarısız: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DosyadanYukle()
    {
        if (!DegisiklikleriOnayla()) return;
        using var ofd = new OpenFileDialog { Filter = "JSON dosyası (*.json)|*.json" };
        if (ofd.ShowDialog() != DialogResult.OK) return;

        var onay = MessageBox.Show("Mevcut not listesi, seçilen dosyadaki notlarla değiştirilecek. Devam edilsin mi?",
            "Yükle", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (onay != DialogResult.Yes) return;

        try
        {
            _depo.Yukle(ofd.FileName);
            _depo.Kaydet(); // varsayılan konuma da yaz
            _secili = null;
            Listele(null);
            Doldur(null);
            Durum($"{_depo.Notlar.Count} not yüklendi: {ofd.FileName}");
        }
        catch (FileNotFoundException)
        {
            MessageBox.Show("Seçilen dosya bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (JsonException)
        {
            MessageBox.Show("Dosya geçerli bir not dosyası değil (JSON hatalı).", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Dosya okunamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FarkliKaydet()
    {
        if (_degisti && !DegisiklikleriOnayla()) return;
        using var sfd = new SaveFileDialog { Filter = "JSON dosyası (*.json)|*.json", FileName = "notlar.json" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        try
        {
            _depo.Kaydet(sfd.FileName);
            Durum("Notlar kaydedildi: " + sfd.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ============================================================ YARDIMCILAR
    /// <summary>Kaydedilmemiş değişiklik varsa sorar. false dönerse işlem iptal edilmelidir.</summary>
    private bool DegisiklikleriOnayla()
    {
        if (!_degisti) return true;
        var sonuc = MessageBox.Show("Kaydedilmemiş değişiklikler var. Kaydedilsin mi?", "Değişiklikler",
            MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        if (sonuc == DialogResult.Cancel) return false;
        if (sonuc == DialogResult.Yes) return NotuKaydet();
        _degisti = false; // Hayır: değişiklikleri at
        return true;
    }

    private static string DosyaAdiTemizle(string ad)
    {
        foreach (char c in Path.GetInvalidFileNameChars()) ad = ad.Replace(c, '_');
        return string.IsNullOrWhiteSpace(ad) ? "not" : ad;
    }

    private void Durum(string mesaj) => lblDurum.Text = mesaj;
}
