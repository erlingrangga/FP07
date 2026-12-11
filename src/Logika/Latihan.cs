
namespace Logika;

/// <summary>
/// Mengelola proses pengerjaan kumpulan soal.
/// </summary>
public class Latihan
{
    private readonly List<Soal> _daftarSoal;
    private int _indeksSoal;
    private int _jumlahBenar;
    private bool _sudahDijawab;

    public event EventHandler<SoalSelesaiEventArgs>? SoalSelesai;

    public Latihan(IEnumerable<Soal> daftarSoal)
    {
        if (daftarSoal is null)
            throw new ArgumentNullException(nameof(daftarSoal));

        _daftarSoal = new List<Soal>(daftarSoal);

        if (_daftarSoal.Count == 0)
            throw new ArgumentException(
                "Latihan harus memiliki minimal satu soal.",
                nameof(daftarSoal));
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

    public bool Jawab(string jawaban)
    {
        if (Selesai)
            throw new InvalidOperationException(
                "Latihan sudah selesai.");

        if (_sudahDijawab)
            throw new InvalidOperationException(
                "Soal ini sudah dijawab.");

        Soal soal = SoalSaatIni!;

        if (!soal.Pilihan.Contains(jawaban))
            throw new ArgumentException(
                "Jawaban tidak tersedia dalam pilihan.",
                nameof(jawaban));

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
        Soal = soal;
        Benar = benar;
    }
}
