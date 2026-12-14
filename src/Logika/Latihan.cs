
namespace Logika;

/// <summary>
/// Mengelola proses pengerjaan kumpulan soal, pemeriksaan jawaban,
/// nilai, dan progres.
/// </summary>
public class Latihan
{
    private readonly List<Soal> _daftarSoal;
    private readonly IPenyimpanan _penyimpanan;
    private readonly IWaktu _waktu;
    private readonly int _level;

    private int _indeksSoal;
    private int _jumlahBenar;
    private bool _sudahDijawab;
    private bool _progresSudahDisimpan;

    public event EventHandler<SoalSelesaiEventArgs>? SoalSelesai;

    public Latihan(
        IEnumerable<Soal> daftarSoal,
        IPenyimpanan penyimpanan,
        int level,
        IWaktu waktu)
    {
        ArgumentNullException.ThrowIfNull(daftarSoal);
        ArgumentNullException.ThrowIfNull(penyimpanan);
        ArgumentNullException.ThrowIfNull(waktu);

        _daftarSoal = new List<Soal>(daftarSoal);

        if (_daftarSoal.Count == 0)
            throw new ArgumentException(
                "Latihan harus memiliki minimal satu soal.",
                nameof(daftarSoal));

        if (_daftarSoal.Any(soal => soal is null))
            throw new ArgumentException(
                "Daftar soal tidak boleh berisi null.",
                nameof(daftarSoal));

        if (level is < 1 or > 3)
            throw new ArgumentOutOfRangeException(
                nameof(level),
                "Level harus 1 (mudah), 2 (sedang), atau 3 (sulit).");

        _penyimpanan = penyimpanan;
        _waktu = waktu;
        _level = level;
    }

    public Soal? SoalSaatIni =>
        Selesai ? null : _daftarSoal[_indeksSoal];

    public int TotalSoal => _daftarSoal.Count;

    public int NomorSoal =>
        Selesai ? TotalSoal : _indeksSoal + 1;

    public int JumlahBenar => _jumlahBenar;

    public int Skor =>
        (int)Math.Round((double)_jumlahBenar / TotalSoal * 100);

    public bool Selesai => _indeksSoal >= TotalSoal;

    public bool ProgresSudahDisimpan => _progresSudahDisimpan;

    public bool Jawab(string jawaban)
    {
        if (Selesai)
            throw new InvalidOperationException("Latihan sudah selesai.");

        if (_sudahDijawab)
            throw new InvalidOperationException("Soal ini sudah dijawab.");

        if (string.IsNullOrWhiteSpace(jawaban) ||
            !SoalSaatIni!.Pilihan.Contains(jawaban))
        {
            throw new JawabanTidakValidException(
                "Jawaban tidak tersedia dalam pilihan.");
        }

        Soal soal = SoalSaatIni!;
        bool benar = soal.CekJawaban(jawaban);

        if (benar)
            _jumlahBenar++;

        _sudahDijawab = true;

        SoalSelesai?.Invoke(
            this,
            new SoalSelesaiEventArgs(soal, benar));

        return benar;
    }

    public void Lanjutkan()
    {
        if (Selesai)
            throw new InvalidOperationException(
                "Semua soal sudah selesai.");

        if (!_sudahDijawab)
            throw new InvalidOperationException(
                "Jawab soal terlebih dahulu.");

        _indeksSoal++;
        _sudahDijawab = false;

        if (Selesai)
            SimpanProgres();
    }

    /// <summary>
    /// Menyimpan hasil setelah seluruh soal selesai.
    /// </summary>
    public void SimpanProgres()
    {
        if (!Selesai)
            throw new InvalidOperationException(
                "Progres hanya dapat disimpan setelah seluruh soal selesai.");

        if (_progresSudahDisimpan)
            return;

        DateTime waktuSekarang = _waktu.Sekarang;

        var hasilSebelumnya = _penyimpanan.Muat();

        var hasilBaru = hasilSebelumnya is null
            ? new HasilBelajar(Skor, _level, waktuSekarang)
            : hasilSebelumnya.Perbarui(Skor, _level, waktuSekarang);

        _penyimpanan.Simpan(hasilBaru);

        _progresSudahDisimpan = true;
    }
}

/// <summary>
/// Menyimpan informasi ketika satu soal selesai dijawab.
/// </summary>
public class SoalSelesaiEventArgs : EventArgs
{
    public Soal Soal { get; }

    public bool Benar { get; }

    public SoalSelesaiEventArgs(Soal soal, bool benar)
    {
        Soal = soal ?? throw new ArgumentNullException(nameof(soal));
        Benar = benar;
    }
}
