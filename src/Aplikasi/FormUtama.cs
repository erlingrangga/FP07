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
    private bool _autoscalingBelumTampakSaatLoad;

    public FormUtama(PengelolaLatihan pengelola)
    {
        _pengelola = pengelola ?? throw new ArgumentNullException(nameof(pengelola));

        Text = "AljaLearn - Belajar Aljabar";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1000, 650);
        MinimumSize = new Size(850, 600);
        AutoScaleMode = AutoScaleMode.Font;
        Load += KetikaFormDimuat;
        Shown += KetikaFormDitampilkan;

        _konten = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(28),
            BackColor = SystemColors.Window
        };

        _konten.SizeChanged += (_, _) => PerbaruiLebarLabel();
        Controls.Add(_konten);
        TampilkanHalamanUtama();
    }

    private void TampilkanHalamanUtama()
    {
        SiapkanHalaman();
        TambahLabel("AljaLearn", 30, FontStyle.Bold);
        TambahLabel("Belajar aljabar kelas VII melalui latihan bertahap dan pembahasan langkah demi langkah.", 16);
        TambahLabel("Petunjuk penggunaan", 18, FontStyle.Bold);
        TambahLabel("1. Pilih tingkat kesulitan.  2. Baca soal dan pilih satu jawaban.  3. Pelajari pembahasan.  4. Selesaikan semua soal untuk menyimpan progres.", 14);
        TambahLabel("Progres terakhir", 18, FontStyle.Bold);

        try
        {
            var progres = _pengelola.Progres;
            TambahLabel(progres is null
                ? "Belum ada progres tersimpan. Mulai latihan pertamamu!"
                : $"Skor terakhir: {progres.Skor:0.##} | Level selesai: {string.Join(", ", progres.LevelSelesai.Select(NamaLevel))} | Tanggal: {progres.Tanggal:dd MMM yyyy HH:mm}", 14);
        }
        catch (PenyimpananProgresException ex)
        {
            TambahLabel("Progres sebelumnya tidak dapat dibaca. Berkas tidak dihapus. " + ex.Message, 14, FontStyle.Bold);
        }

        var latihanBelumTersimpan = _pengelola.LatihanAktif is { Selesai: true, ProgresSudahDisimpan: false };
        if (latihanBelumTersimpan)
        {
            TambahLabel("Latihan sebelumnya sudah selesai, tetapi progres belum tersimpan. Simpan ulang sebelum memulai latihan baru.", 16, FontStyle.Bold);
            TambahTombol("Coba Simpan Progres Lagi", SimpanUlang, lebar: 320);
        }
        else
        {
            TambahTombol("Mulai Belajar", TampilkanPilihanLevel, lebar: 420);
        }
    }

    private void KetikaFormDimuat(object? pengirim, EventArgs e)
    {
        _autoscalingBelumTampakSaatLoad = !AutoScaleDimensions.Equals(CurrentAutoScaleDimensions);
        var areaKerja = Screen.FromControl(this).WorkingArea;


        SesuaikanUkuranAwal(areaKerja);
    }

    private void KetikaFormDitampilkan(object? pengirim, EventArgs e)
    {
        var areaKerja = Screen.FromControl(this).WorkingArea;
        if (!_autoscalingBelumTampakSaatLoad && areaKerja.Contains(Bounds))
            return;


        SesuaikanUkuranAwal(areaKerja);
    }

    private void SesuaikanUkuranAwal(Rectangle areaKerja)
    {
        var lebarMaksimum = Math.Max(1, areaKerja.Width);
        var tinggiMaksimum = Math.Max(1, areaKerja.Height);

        MinimumSize = new Size(
            Math.Min(MinimumSize.Width, lebarMaksimum),
            Math.Min(MinimumSize.Height, tinggiMaksimum));

        Size = new Size(
            Math.Clamp(Bounds.Width, MinimumSize.Width, lebarMaksimum),
            Math.Clamp(Bounds.Height, MinimumSize.Height, tinggiMaksimum));

        Location = new Point(
            areaKerja.Left + (areaKerja.Width - Bounds.Width) / 2,
            areaKerja.Top + (areaKerja.Height - Bounds.Height) / 2);
    }

    private void TampilkanPilihanLevel()
    {
        SiapkanHalaman();
        TambahLabel("Pilih Tingkat Kesulitan", 26, FontStyle.Bold);
        TambahLabel("Mulailah dari level mudah atau pilih level yang ingin kamu latih.", 16);
        TambahTombol("Mudah", () => MulaiLatihan("Mudah"), lebar: 420);
        TambahTombol("Sedang", () => MulaiLatihan("Sedang"), lebar: 420);
        TambahTombol("Sulit", () => MulaiLatihan("Sulit"), lebar: 420);
        TambahTombol("Kembali", TampilkanHalamanUtama, lebar: 180);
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
        TambahLabel($"Level {_namaLevelAktif}  |  Soal {latihan.NomorSoal} dari {latihan.TotalSoal}", 16, FontStyle.Bold);
        TambahLabel(soal.Pertanyaan, 22, FontStyle.Bold);
        TambahLabel("Pilih satu jawaban:", 16);

        foreach (var pilihan in soal.Pilihan)
        {
            var pilihanSaatIni = pilihan;
            TambahTombol(pilihanSaatIni, () => KirimJawaban(pilihanSaatIni), lebar: 620);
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
        TambahLabel(e.Benar ? "Jawaban benar!" : "Jawaban belum tepat.", 24, FontStyle.Bold);
        TambahLabel(e.Benar
            ? "Bagus! Pelajari kembali langkah penyelesaiannya agar semakin paham."
            : $"Jawaban yang benar adalah: {e.Soal.JawabanBenar}", 16);
        TambahLabel("Pembahasan", 18, FontStyle.Bold);
        TambahLabel(e.Soal.TampilkanPenjelasan(), 16);
        TambahTombol("Soal Berikutnya", LanjutkanLatihan, lebar: 300);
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
        TambahLabel("Latihan selesai!", 28, FontStyle.Bold);
        TambahLabel($"Level: {_namaLevelAktif}", 16);
        TambahLabel($"Skor: {latihan.Skor}", 24, FontStyle.Bold);
        TambahLabel($"Jawaban benar: {latihan.JumlahBenar} dari {latihan.TotalSoal} soal.", 16);

        try
        {
            var progres = _pengelola.Progres;
            if (progres is not null)
                TambahLabel($"Level yang sudah diselesaikan: {string.Join(", ", progres.LevelSelesai.Select(NamaLevel))}", 16);
        }
        catch (PenyimpananProgresException ex)
        {
            TambahLabel("Progres belum dapat dibaca: " + ex.Message, 14);
        }

        if (!latihan.ProgresSudahDisimpan)
            TambahTombol("Coba Simpan Progres Lagi", SimpanUlang, lebar: 320);
        else
            TambahTombol("Ulangi Level", () => MulaiLatihan(_namaLevelAktif), lebar: 240);

        TambahTombol("Kembali ke Halaman Utama", TampilkanHalamanUtama, lebar: 320);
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

    private void TambahLabel(string teks, float ukuran, FontStyle gaya = FontStyle.Regular)
    {
        var label = new Label
        {
            AutoSize = true,
            MaximumSize = new Size(HitungLebarMaksimumLabel(), 0),
            Text = teks,
            Font = new Font("Segoe UI", ukuran, gaya),
            Margin = new Padding(0, 0, 0, 18)
        };
        _konten.Controls.Add(label);
    }

    private int HitungLebarMaksimumLabel()
    {
        var lebarTersedia = _konten.ClientSize.Width
            - _konten.Padding.Horizontal
            - SystemInformation.VerticalScrollBarWidth;

        return Math.Max(1, lebarTersedia);
    }

    private void PerbaruiLebarLabel()
    {
        var lebarMaksimum = HitungLebarMaksimumLabel();

        _konten.SuspendLayout();
        try
        {
            foreach (var label in _konten.Controls.OfType<Label>())
                label.MaximumSize = new Size(lebarMaksimum, 0);
        }
        finally
        {
            _konten.ResumeLayout(performLayout: true);
        }
    }

    private void TambahTombol(string teks, Action aksi, int lebar)
    {
        var tombol = new Button
        {
            Text = teks,
            Font = new Font("Segoe UI", 14),
            Size = new Size(lebar, 52),
            Margin = new Padding(0, 0, 0, 12),
            UseVisualStyleBackColor = true
        };
        tombol.Click += (_, _) => aksi();
        _konten.Controls.Add(tombol);
    }

    private static string NamaLevel(int level) => level switch
    {
        1 => "Mudah",
        2 => "Sedang",
        3 => "Sulit",
        _ => "Tidak diketahui"
    };
}
