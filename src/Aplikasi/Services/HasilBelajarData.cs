namespace Aplikasi.Services;

/// <summary>
/// Bentuk data sederhana untuk serialisasi JSON. Diletakkan di proyek Aplikasi agar
/// HasilBelajar di proyek Logika tidak perlu mengetahui format berkas.
/// </summary>
public sealed class HasilBelajarData
{
    public double Skor { get; set; }
    public List<int> LevelSelesai { get; set; } = new();
    public DateTime Tanggal { get; set; }
}
