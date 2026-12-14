using System.Drawing.Drawing2D;
using System.ComponentModel;
using Aplikasi.Services;
using Logika;

namespace Aplikasi;

/// <summary>
/// Antarmuka utama AljaLearn. Form hanya menampilkan data dan meneruskan tindakan pengguna
/// ke PengelolaLatihan; pemeriksaan jawaban dan perhitungan progres tetap berada di Logika.
/// </summary>
public sealed class FormUtama : Form
{
    private readonly PengelolaLatihan _pengelola;
    private readonly FlowLayoutPanel _konten;
    private string _namaLevelAktif = string.Empty;

    // Palet, ukuran, dan skala huruf dikumpulkan di sini supaya semua halaman konsisten
    private static readonly Color Latar = Color.FromArgb(246, 246, 244);
    private static readonly Color Permukaan = Color.White;
    private static readonly Color Garis = Color.FromArgb(218, 218, 214);
    private static readonly Color Teks = Color.FromArgb(31, 35, 40);
    private static readonly Color TeksKedua = Color.FromArgb(87, 94, 103);
    private static readonly Color Aksen = Color.FromArgb(36, 86, 166);
    private static readonly Color AksenGelap = Color.FromArgb(28, 70, 138);
    private static readonly Color AksenMuda = Color.FromArgb(232, 238, 248);
    private static readonly Color AksenTekan = Color.FromArgb(218, 228, 244);
    private static readonly Color Benar = Color.FromArgb(31, 122, 77);
    private static readonly Color BenarMuda = Color.FromArgb(230, 243, 236);
    private static readonly Color Salah = Color.FromArgb(166, 58, 43);
    private static readonly Color SalahMuda = Color.FromArgb(249, 233, 230);
    private static readonly Color Amber = Color.FromArgb(196, 130, 24);

    private const int LebarKonten = 640;
    private const int LebarKontenMinimum = 240;
    private const float Kecil = 10f;
    private const float Isi = 12f;
    private const float Sedang = 16f;
    private const float Judul = 20f;
    private const float Besar = 28f;

    private enum GayaTombol { Utama, Sekunder, Pilihan }

    private readonly Dictionary<(float, bool), Font> _fontCache = new();

    public FormUtama(PengelolaLatihan pengelola)
    {
        _pengelola = pengelola ?? throw new ArgumentNullException(nameof(pengelola));

        Text = "AljaLearn - Belajar Aljabar";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1000, 650);
        MinimumSize = new Size(520, 420);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Latar;

        _konten = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(32, 40, 32, 32),
            BackColor = Latar
        };
        _konten.Resize += (_, _) => AturLebarKonten();
        Controls.Add(_konten);
        AturLebarKonten();
        TampilkanHalamanUtama();
    }

    private void TampilkanHalamanUtama()
    {
        SiapkanHalaman();
        TambahMerek();
        TambahLabel("Belajar aljabar kelas VII melalui latihan bertahap dan pembahasan langkah demi langkah", Sedang, warna: TeksKedua, jarakBawah: 32);
        TambahLabel("Petunjuk penggunaan", Sedang, FontStyle.Bold, jarakBawah: 12);
        TambahLangkah(1, "Pilih tingkat kesulitan");
        TambahLangkah(2, "Baca soal dan pilih satu jawaban");
        TambahLangkah(3, "Pelajari pembahasan");
        TambahLangkah(4, "Selesaikan semua soal untuk menyimpan progres", jarakBawah: 32);
        TambahLabel("Progres terakhir", Sedang, FontStyle.Bold, jarakBawah: 12);

        try
        {
            var progres = _pengelola.Progres;
            if (progres is null)
            {
                TambahKartu("Belum ada progres tersimpan. Mulai latihan pertamamu.", warnaTeks: TeksKedua);
            }
            else
            {
                var baris = TambahBaris(statistik: true);
                TambahStat(baris, "Skor terakhir", $"{progres.Skor:0.##}", Aksen);
                TambahStat(baris, "Level selesai", string.Join(", ", progres.LevelSelesai.Select(NamaLevel)));
                TambahStat(baris, "Tanggal", $"{progres.Tanggal:dd MMM yyyy HH:mm}");
            }
        }
        catch (PenyimpananProgresException ex)
        {
            TambahKartu("Progres sebelumnya tidak dapat dibaca. Berkas tidak dihapus. " + ex.Message, SalahMuda, Salah);
        }

        var latihanBelumTersimpan = _pengelola.LatihanAktif is { Selesai: true, ProgresSudahDisimpan: false };
        if (latihanBelumTersimpan)
        {
            TambahKartu("Latihan sebelumnya sudah selesai, tetapi progres belum tersimpan. Simpan ulang sebelum memulai latihan baru.", SalahMuda, Salah);
            TambahTombol("Coba Simpan Progres Lagi", SimpanUlang, GayaTombol.Utama);
        }
        else
        {
            TambahTombol("Mulai Belajar", TampilkanPilihanLevel, GayaTombol.Utama);
        }
    }

    private void TampilkanPilihanLevel()
    {
        SiapkanHalaman();
        TambahLabel("Pilih Tingkat Kesulitan", Judul, FontStyle.Bold, jarakBawah: 8);
        TambahLabel("Mulailah dari level mudah atau pilih level yang ingin kamu latih.", Isi, warna: TeksKedua, jarakBawah: 24);
        TambahTombol("Mudah", () => MulaiLatihan("Mudah"), GayaTombol.Pilihan, titik: Benar);
        TambahTombol("Sedang", () => MulaiLatihan("Sedang"), GayaTombol.Pilihan, titik: Amber);
        TambahTombol("Sulit", () => MulaiLatihan("Sulit"), GayaTombol.Pilihan, titik: Salah);
        TambahTombol("Kembali", TampilkanHalamanUtama);
    }

    private void MulaiLatihan(string tingkatKesulitan)
    {
        try
        {
            _namaLevelAktif = tingkatKesulitan;
            var latihan = _pengelola.Mulai(tingkatKesulitan);
            latihan.SoalSelesai += KetikaSoalSelesai;
            TampilkanSoal();
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or InvalidDataException)
        {
            MessageBox.Show(this, ex.Message, "Latihan tidak dapat dimulai", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void TampilkanSoal()
    {
        var latihan = _pengelola.LatihanAktif;
        var soal = latihan?.SoalSaatIni;
        if (latihan is null || soal is null)
        {
            TampilkanHasil();
            return;
        }

        SiapkanHalaman();
        TambahLabel($"Level {_namaLevelAktif}  \u00B7  Soal {latihan.NomorSoal} dari {latihan.TotalSoal}", Kecil, warna: TeksKedua, jarakBawah: 8);
        TambahProgres(latihan.NomorSoal, latihan.TotalSoal);
        TambahKartu(soal.Pertanyaan, ukuran: Judul, tebal: true, jarakBawah: 8);
        TambahLabel($"Tingkat kesulitan: {soal.TampilkanTingkatKesulitan()}", Kecil, warna: TeksKedua, jarakBawah: 24);
        TambahLabel("Pilih satu jawaban", Isi, warna: TeksKedua, jarakBawah: 12);

        var huruf = 'A';
        foreach (var pilihan in soal.Pilihan)
        {
            var pilihanSaatIni = pilihan;
            TambahTombol(pilihanSaatIni, () => KirimJawaban(pilihanSaatIni), GayaTombol.Pilihan, huruf: (huruf++).ToString());
        }

    }

    private void KirimJawaban(string jawaban)
    {
        try
        {
            _pengelola.Jawab(jawaban);
        }
        catch (JawabanTidakValidException ex)
        {
            MessageBox.Show(this, ex.Message, "Jawaban tidak valid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(this, ex.Message, "Latihan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void KetikaSoalSelesai(object? pengirim, SoalSelesaiEventArgs e)
    {
        SiapkanHalaman();
        TambahKartu(e.Benar ? "Jawaban benar" : "Jawaban belum tepat",
            e.Benar ? BenarMuda : SalahMuda, e.Benar ? Benar : Salah, Judul, tebal: true, jarakBawah: 12);
        TambahLabel(e.Benar
            ? "Pelajari kembali langkah penyelesaiannya agar semakin paham."
            : $"Jawaban yang benar adalah: {e.Soal.JawabanBenar}", Isi, warna: TeksKedua, jarakBawah: 24);
        TambahLabel("Pembahasan", Sedang, FontStyle.Bold, jarakBawah: 8);
        TambahKartu(e.Soal.TampilkanPenjelasan(), ukuran: Sedang);
        TambahTombol("Soal Berikutnya", LanjutkanLatihan, GayaTombol.Utama);
    }

    private void LanjutkanLatihan()
    {
        try
        {
            _pengelola.Lanjutkan();
            if (_pengelola.LatihanAktif!.Selesai)
                TampilkanHasil();
            else
                TampilkanSoal();
        }
        catch (PenyimpananProgresException ex)
        {
            TampilkanHasil();
            MessageBox.Show(this,
                "Latihan selesai, tetapi progres belum berhasil disimpan. Kamu dapat mencoba menyimpan ulang dari halaman hasil.\n\n" + ex.Message,
                "Penyimpanan progres gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void TampilkanHasil()
    {
        var latihan = _pengelola.LatihanAktif;
        if (latihan is null)
        {
            TampilkanHalamanUtama();
            return;
        }

        SiapkanHalaman();
        TambahLabel("Latihan selesai", Besar, FontStyle.Bold, jarakBawah: 8);
        TambahLabel($"Level: {_namaLevelAktif}", Isi, warna: TeksKedua, jarakBawah: 24);

        var baris = TambahBaris(statistik: true);
        TambahStat(baris, "Skor", latihan.Skor.ToString(), Aksen, Besar);
        TambahStat(baris, "Jawaban benar", $"{latihan.JumlahBenar} dari {latihan.TotalSoal}", null, Besar);

        try
        {
            var progres = _pengelola.Progres;
            if (progres is not null)
                TambahLabel($"Level yang sudah diselesaikan: {string.Join(", ", progres.LevelSelesai.Select(NamaLevel))}", Isi, warna: TeksKedua, jarakBawah: 24);
        }
        catch (PenyimpananProgresException ex)
        {
            TambahLabel("Progres belum dapat dibaca: " + ex.Message, Kecil, warna: Salah, jarakBawah: 24);
        }

        if (!latihan.ProgresSudahDisimpan)
            TambahTombol("Coba Simpan Progres Lagi", SimpanUlang, GayaTombol.Utama);
        else
            TambahTombol("Ulangi Level", () => MulaiLatihan(_namaLevelAktif), GayaTombol.Utama);

        TambahTombol("Kembali ke Halaman Utama", TampilkanHalamanUtama);
    }

    private void SimpanUlang()
    {
        try
        {
            _pengelola.LatihanAktif!.SimpanProgres();
            TampilkanHasil();
            MessageBox.Show(this, "Progres berhasil disimpan.", "AljaLearn", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (PenyimpananProgresException ex)
        {
            MessageBox.Show(this, ex.Message, "Penyimpanan progres gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SiapkanHalaman()
    {
        _konten.SuspendLayout();
        _konten.Controls.Clear();
        _konten.ResumeLayout();
    }

    private Label BuatLabel(string teks, float ukuran, bool tebal, Color warna, int? lebarMaks = null) => new()
    {
        AutoSize = true,
        MaximumSize = new Size(lebarMaks ?? LebarKontenAktif, 0),
        Text = teks,
        Font = AmbilFont(ukuran, tebal),
        ForeColor = warna,
        BackColor = Color.Transparent
    };

    private void TambahLabel(string teks, float ukuran, FontStyle gaya = FontStyle.Regular,
        Color? warna = null, int jarakBawah = 16)
    {
        var label = BuatLabel(teks, ukuran, gaya.HasFlag(FontStyle.Bold), warna ?? Teks);
        label.Margin = new Padding(0, 0, 0, jarakBawah);
        _konten.Controls.Add(label);
    }

    private void TambahTombol(string teks, Action aksi, GayaTombol gaya = GayaTombol.Sekunder,
        Color? titik = null, string? huruf = null)
    {
        var utama = gaya == GayaTombol.Utama;
        var tombol = new TombolBulat
        {
            Text = teks,
            Font = AmbilFont(Isi, utama),
            AutoSize = false,
            Margin = new Padding(0, 0, 0, 12),
            Padding = new Padding(20, 8, 20, 8),
            ForeColor = utama ? Color.White : Teks,
            TextAlign = gaya == GayaTombol.Pilihan ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleCenter,
            WarnaDasar = utama ? Aksen : Permukaan,
            WarnaHover = utama ? AksenGelap : AksenMuda,
            WarnaTekan = utama ? AksenGelap : AksenTekan,
            WarnaGaris = utama ? Aksen : Garis,
            WarnaFokus = Aksen,
            WarnaTitik = titik,
            Huruf = huruf
        };
        tombol.AturUkuranResponsif(LebarKontenAktif);
        tombol.Click += (_, _) => aksi();
        _konten.Controls.Add(tombol);
    }

    private void TambahKartu(string teks, Color? latar = null, Color? warnaTeks = null,
        float ukuran = Isi, bool tebal = false, int jarakBawah = 24)
    {
        var lebar = LebarKontenAktif;
        var kartu = new KartuBulat
        {
            Tag = "kartu-konten",
            WarnaIsi = latar ?? Permukaan,
            WarnaGaris = latar is null ? Garis : (Color?)null,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(lebar, 0),
            MaximumSize = new Size(lebar, 0),
            Padding = new Padding(20),
            Margin = new Padding(0, 0, 0, jarakBawah)
        };
        var label = BuatLabel(teks, ukuran, tebal, warnaTeks ?? Teks, lebar - 40);
        label.Tag = "isi-kartu";
        label.Location = new Point(20, 20);
        kartu.Controls.Add(label);
        _konten.Controls.Add(kartu);
    }

    private FlowLayoutPanel TambahBaris(int jarakBawah = 24, bool statistik = false)
    {
        var lebar = LebarKontenAktif;
        var baris = new FlowLayoutPanel
        {
            Tag = statistik ? "baris-statistik" : "baris-responsif",
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            MinimumSize = new Size(lebar, 0),
            MaximumSize = new Size(lebar, 0),
            Padding = Padding.Empty,
            Margin = new Padding(0, 0, 0, jarakBawah)
        };
        _konten.Controls.Add(baris);
        return baris;
    }

    private void TambahStat(FlowLayoutPanel baris, string label, string nilai,
        Color? warnaNilai = null, float ukuranNilai = Isi)
    {
        var lebar = LebarKontenAktif;
        var kartu = new KartuBulat
        {
            Tag = "kartu-statistik",
            WarnaIsi = Permukaan,
            WarnaGaris = Garis,
            AutoSize = false,
            Margin = new Padding(0, 0, 12, 12)
        };
        var teksLabel = BuatLabel(label, Kecil, false, TeksKedua, lebar - 40);
        teksLabel.Tag = "label-statistik";
        teksLabel.Location = new Point(20, 16);
        var teksNilai = BuatLabel(nilai, ukuranNilai, true, warnaNilai ?? Teks, lebar - 40);
        teksNilai.Tag = "nilai-statistik";
        kartu.Controls.Add(teksLabel);
        kartu.Controls.Add(teksNilai);
        baris.Controls.Add(kartu);
        AturBarisStatistik(baris, lebar);
    }

    private void TambahMerek()
    {
        var baris = TambahBaris(8);
        var tanda = new KartuBulat
        {
            Tag = "ikon-tetap",
            WarnaIsi = Aksen,
            Radius = 12,
            Size = new Size(48, 48),
            Margin = new Padding(0, 0, 16, 0)
        };
        var x = BuatLabel("x", Judul, true, Color.White);
        x.AutoSize = false;
        x.Dock = DockStyle.Fill;
        x.TextAlign = ContentAlignment.MiddleCenter;
        tanda.Controls.Add(x);
        baris.Controls.Add(tanda);
        baris.Controls.Add(BuatLabel("AljaLearn", Besar, true, Teks));
    }

    private void TambahLangkah(int nomor, string teks, int jarakBawah = 12)
    {
        var baris = TambahBaris(jarakBawah);
        var lencana = new KartuBulat
        {
            WarnaIsi = AksenMuda,
            Radius = 14,
            Size = new Size(28, 28),
            Margin = new Padding(0, 0, 16, 0)
        };
        var angka = BuatLabel(nomor.ToString(), Kecil, true, Aksen);
        angka.AutoSize = false;
        angka.Dock = DockStyle.Fill;
        angka.TextAlign = ContentAlignment.MiddleCenter;
        lencana.Controls.Add(angka);
        baris.Controls.Add(lencana);

        var isi = BuatLabel(teks, Isi, false, Teks, LebarKontenAktif - 44);
        isi.Tag = "teks-langkah";
        isi.Margin = new Padding(0, 4, 0, 0);
        baris.Controls.Add(isi);
    }

    private void TambahProgres(int sekarang, int total)
    {
        var lebar = LebarKontenAktif;
        var rasioTerisi = total > 0 ? (double)Math.Clamp(sekarang, 0, total) / total : 0d;
        var jalur = new KartuBulat
        {
            Tag = "jalur-progres",
            WarnaIsi = Garis,
            Radius = 3,
            Size = new Size(lebar, 6),
            Margin = new Padding(0, 0, 0, 24)
        };
        jalur.Controls.Add(new KartuBulat
        {
            Tag = rasioTerisi,
            WarnaIsi = Aksen,
            Radius = 3,
            Dock = DockStyle.Left,
            Width = Math.Max(6, (int)Math.Round(lebar * rasioTerisi))
        });
        _konten.Controls.Add(jalur);
    }

    private Font AmbilFont(float ukuran, bool tebal)
    {
        if (!_fontCache.TryGetValue((ukuran, tebal), out var font))
        {
            font = new Font(tebal ? "Segoe UI Semibold" : "Segoe UI", ukuran);
            _fontCache[(ukuran, tebal)] = font;
        }
        return font;
    }

    private int LebarKontenAktif => Math.Clamp(
        _konten.ClientSize.Width - 32,
        LebarKontenMinimum,
        LebarKonten);

    private void AturLebarKonten()
    {
        if (_konten.ClientSize.Width <= 0)
            return;

        var lebar = LebarKontenAktif;
        var marginSamping = Math.Max(16, (_konten.ClientSize.Width - lebar) / 2);
        _konten.Padding = new Padding(marginSamping, 32, marginSamping, 32);
        foreach (Control kontrol in _konten.Controls)
            AturUkuranKontrol(kontrol, lebar);
    }

    private void AturUkuranKontrol(Control kontrol, int lebar)
    {
        switch (kontrol)
        {
            case TombolBulat tombol:
                tombol.AturUkuranResponsif(lebar);
                break;

            case Label label:
                label.MaximumSize = new Size(Math.Max(120, lebar - label.Margin.Horizontal), 0);
                break;

            case FlowLayoutPanel baris:
                baris.MinimumSize = new Size(lebar, 0);
                baris.MaximumSize = new Size(lebar, 0);
                baris.WrapContents = true;
                if (Equals(baris.Tag, "baris-statistik"))
                {
                    AturBarisStatistik(baris, lebar);
                }
                else
                {
                    foreach (Control anak in baris.Controls)
                    {
                        if (anak is Label teks && Equals(teks.Tag, "teks-langkah"))
                            teks.MaximumSize = new Size(Math.Max(120, lebar - 44), 0);
                        else if (anak is Label merek)
                            merek.MaximumSize = new Size(Math.Max(120, lebar - 64), 0);
                    }
                }
                break;

            case KartuBulat kartu when Equals(kartu.Tag, "kartu-konten"):
                kartu.MinimumSize = new Size(lebar, 0);
                kartu.MaximumSize = new Size(lebar, 0);
                foreach (Control anak in kartu.Controls)
                    if (anak is Label isiKartu)
                        isiKartu.MaximumSize = new Size(Math.Max(120, lebar - 40), 0);
                kartu.PerformLayout();
                break;

            case KartuBulat jalur when Equals(jalur.Tag, "jalur-progres"):
                jalur.Width = lebar;
                if (jalur.Controls.Count > 0 && jalur.Controls[0] is KartuBulat isi)
                {
                    var rasio = isi.Tag is double nilaiRasio
                        ? Math.Clamp(nilaiRasio, 0d, 1d)
                        : 0d;
                    isi.Width = (int)Math.Round(lebar * rasio);
                }
                break;
        }
    }

    private static void AturBarisStatistik(FlowLayoutPanel baris, int lebar)
    {
        var kartu = baris.Controls.OfType<KartuBulat>()
            .Where(x => Equals(x.Tag, "kartu-statistik"))
            .ToArray();
        if (kartu.Length == 0)
            return;

        var kolom = lebar >= 560 ? Math.Min(3, kartu.Length)
            : lebar >= 380 ? Math.Min(2, kartu.Length)
            : 1;
        const int jarak = 12;
        var lebarKartu = Math.Max(160, (lebar - jarak * kolom) / kolom);
        foreach (var item in kartu)
            AturUkuranKartuStatistik(item, lebarKartu);
    }

    private static void AturUkuranKartuStatistik(KartuBulat kartu, int lebar)
    {
        kartu.Width = lebar;
        Label? judul = null;
        Label? nilai = null;
        foreach (Control anak in kartu.Controls)
        {
            if (anak is not Label label)
                continue;

            label.MaximumSize = new Size(Math.Max(120, lebar - 40), 0);
            label.PerformLayout();
            if (Equals(label.Tag, "label-statistik"))
                judul = label;
            else if (Equals(label.Tag, "nilai-statistik"))
                nilai = label;
        }

        if (judul is null || nilai is null)
            return;

        judul.Location = new Point(20, 16);
        nilai.Location = new Point(20, judul.Bottom + 8);
        kartu.Height = nilai.Bottom + 16;
    }

    private static GraphicsPath BuatJalur(Rectangle r, int radius)
    {
        var jalur = new GraphicsPath();
        var d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
        if (d <= 0)
        {
            jalur.AddRectangle(r);
            return jalur;
        }
        jalur.AddArc(r.X, r.Y, d, d, 180, 90);
        jalur.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        jalur.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        jalur.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        jalur.CloseFigure();
        return jalur;
    }

    /// <summary>Panel dengan sudut membulat untuk kartu, lencana, dan garis progres.</summary>
    private sealed class KartuBulat : Panel
    {
        private Color _warnaIsi = Color.White;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color WarnaIsi
        {
            get => _warnaIsi;
            init
            {
                _warnaIsi = value;
                BackColor = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color? WarnaGaris { get; init; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Radius { get; init; } = 14;

        public KartuBulat()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? SystemColors.Control);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var jalur = BuatJalur(new Rectangle(0, 0, Width - 1, Height - 1), Radius);
            using (var kuas = new SolidBrush(_warnaIsi))
                g.FillPath(kuas, jalur);
            if (WarnaGaris is { } garis)
            {
                using var pena = new Pen(garis);
                g.DrawPath(pena, jalur);
            }
        }
    }

    /// <summary>Tombol dengan sudut membulat, status hover/tekan, titik warna, dan lencana huruf.</summary>
    private sealed class TombolBulat : Button
    {
        private bool _hover;
        private bool _tekan;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color WarnaDasar { get; init; } = Color.White;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color WarnaHover { get; init; } = Color.White;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color WarnaTekan { get; init; } = Color.White;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color WarnaGaris { get; init; } = Color.Gray;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color WarnaFokus { get; init; } = Color.Blue;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color? WarnaTitik { get; init; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string? Huruf { get; init; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Radius { get; init; } = 12;

        public TombolBulat()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
        }

        public void AturUkuranResponsif(int lebar)
        {
            var ruangIkon = WarnaTitik is not null ? 22 : Huruf is not null ? 40 : 0;
            var lebarTeks = Math.Max(80, lebar - Padding.Horizontal - ruangIkon);
            var opsiUkur = TextFormatFlags.WordBreak
                | TextFormatFlags.TextBoxControl
                | TextFormatFlags.NoPadding;
            var ukuranTeks = TextRenderer.MeasureText(
                Text,
                Font,
                new Size(lebarTeks, int.MaxValue),
                opsiUkur);

            Width = lebar;
            Height = Math.Max(52, ukuranTeks.Height + Padding.Vertical + 12);
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _tekan = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _tekan = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _tekan = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? SystemColors.Control);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var kotak = new Rectangle(0, 0, Width - 1, Height - 1);
            using var jalur = BuatJalur(kotak, Radius);
            using (var kuas = new SolidBrush(_tekan ? WarnaTekan : _hover ? WarnaHover : WarnaDasar))
                g.FillPath(kuas, jalur);
            var garisAksen = _hover && WarnaGaris != WarnaDasar;
            using (var pena = new Pen(garisAksen ? WarnaFokus : WarnaGaris))
                g.DrawPath(pena, jalur);

            if (Focused && ShowFocusCues)
            {
                using var jalurFokus = BuatJalur(Rectangle.Inflate(kotak, -3, -3), Math.Max(2, Radius - 3));
                using var penaFokus = new Pen(WarnaFokus, 2);
                g.DrawPath(penaFokus, jalurFokus);
            }

            var teksKotak = new Rectangle(Padding.Left, 0, Width - Padding.Horizontal, Height);
            if (WarnaTitik is { } titik)
            {
                using var kuasTitik = new SolidBrush(titik);
                g.FillEllipse(kuasTitik, Padding.Left, (Height - 10) / 2, 10, 10);
                teksKotak.X += 22;
                teksKotak.Width -= 22;
            }
            else if (Huruf is not null)
            {
                var chip = new Rectangle(Padding.Left - 4, (Height - 28) / 2, 28, 28);
                using var jalurChip = BuatJalur(chip, 8);
                using (var kuasChip = new SolidBrush(AksenMuda))
                    g.FillPath(kuasChip, jalurChip);
                TextRenderer.DrawText(g, Huruf, Font, chip, Aksen,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                teksKotak.X += 40;
                teksKotak.Width -= 40;
            }

            var rata = TextAlign == ContentAlignment.MiddleLeft ? TextFormatFlags.Left : TextFormatFlags.HorizontalCenter;
            TextRenderer.DrawText(g, Text, Font, teksKotak, ForeColor,
                rata | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak
                | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPadding);
        }
    }

    private static string NamaLevel(int level) => level switch
    {
        1 => "Mudah",
        2 => "Sedang",
        3 => "Sulit",
        _ => "Tidak diketahui"
    };
}
