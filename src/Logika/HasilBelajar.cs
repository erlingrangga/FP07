namespace Logika;

/// <summary>
/// Menyimpan skor terakhir dan level yang telah diselesaikan pengguna.
/// Kelas ini hanya menyimpan data; proses baca/tulis berkas ditangani oleh IPenyimpanan.
/// </summary>
public class HasilBelajar
{
    private double _skor;
    private readonly List<int> _levelSelesai;
    private DateTime _tanggal;

    /// <summary>Skor terakhir dalam rentang 0 sampai 100.</summary>
    public double Skor
    {
        get => _skor;
        private set
        {
            if (!double.IsFinite(value) || value < 0 || value > 100)
                throw new ArgumentException("Skor harus berada di antara 0 dan 100.", nameof(Skor));

            _skor = value;
        }
    }

    /// <summary>Level tertinggi yang sudah diselesaikan.</summary>
    public int Level => _levelSelesai.Count == 0 ? 0 : _levelSelesai.Max();

    /// <summary>Daftar level unik yang sudah diselesaikan (1 = mudah, 2 = sedang, 3 = sulit).</summary>
    public IReadOnlyList<int> LevelSelesai => _levelSelesai.AsReadOnly();

    /// <summary>Waktu penyelesaian latihan terakhir.</summary>
    public DateTime Tanggal
    {
        get => _tanggal;
        private set
        {
            if (value == default)
                throw new ArgumentException("Tanggal pengerjaan tidak boleh kosong.", nameof(Tanggal));

            _tanggal = value;
        }
    }

    /// <summary>
    /// Membuat hasil belajar untuk satu level. Konstruktor ini dipertahankan agar pemanggil lama
    /// yang menggunakan parameter level tunggal tetap kompatibel.
    /// </summary>
    public HasilBelajar(double skor, int level, DateTime tanggal)
        : this(skor, new[] { level }, tanggal)
    {
    }

    /// <summary>Membuat hasil belajar dengan seluruh level yang telah diselesaikan.</summary>
    public HasilBelajar(double skor, IEnumerable<int> levelSelesai, DateTime tanggal)
    {
        Skor = skor;
        Tanggal = tanggal;

        if (levelSelesai is null)
            throw new ArgumentNullException(nameof(levelSelesai));

        var daftarLevel = levelSelesai.Distinct().OrderBy(level => level).ToList();
        if (daftarLevel.Count == 0)
            throw new ArgumentException("Minimal satu level harus sudah diselesaikan.", nameof(levelSelesai));

        if (daftarLevel.Any(level => level < 1 || level > 3))
            throw new ArgumentException("Level yang valid adalah 1 (mudah), 2 (sedang), dan 3 (sulit).", nameof(levelSelesai));

        _levelSelesai = daftarLevel;
    }

    /// <summary>
    /// Menghasilkan catatan baru setelah satu level selesai tanpa menghapus level yang sebelumnya
    /// sudah diselesaikan.
    /// </summary>
    public HasilBelajar Perbarui(double skor, int level, DateTime tanggal)
    {
        var levelBaru = _levelSelesai.Append(level);
        return new HasilBelajar(skor, levelBaru, tanggal);
    }
}
