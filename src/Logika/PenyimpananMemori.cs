namespace Logika;

/// <summary>
/// Implementasi IPenyimpanan yang hanya menyimpan progres selama objek masih digunakan.
/// Cocok untuk pengujian dan sesi sementara.
/// </summary>
public class PenyimpananMemori : IPenyimpanan
{
    private HasilBelajar? _hasilBelajar;

    public HasilBelajar? Muat()
    {
        if (_hasilBelajar is null)
            return null;

        return new HasilBelajar(
            _hasilBelajar.Skor,
            _hasilBelajar.LevelSelesai,
            _hasilBelajar.Tanggal);
    }

    public void Simpan(HasilBelajar hasilBelajar)
    {
        ArgumentNullException.ThrowIfNull(hasilBelajar);

        _hasilBelajar = new HasilBelajar(
            hasilBelajar.Skor,
            hasilBelajar.LevelSelesai,
            hasilBelajar.Tanggal);
    }
}
