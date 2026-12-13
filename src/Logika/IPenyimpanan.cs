namespace Logika;

/// <summary>
/// Kontrak untuk menyimpan dan memuat progres belajar.
/// Latihan bergantung pada abstraksi ini, bukan pada implementasi JSON atau memori.
/// </summary>
public interface IPenyimpanan
{
    /// <summary>Memuat progres terakhir, atau null jika belum ada progres.</summary>
    HasilBelajar? Muat();

    /// <summary>Menyimpan progres belajar yang sudah selesai.</summary>
    void Simpan(HasilBelajar hasilBelajar);
}
