
using Logika;

namespace Aplikasi.Services;

/// <summary>
/// Mengelola akses progres belajar melalui IPenyimpanan.
/// </summary>
public sealed class PenyimpananProgresRepository
{
    private readonly IPenyimpanan _penyimpanan;

    public PenyimpananProgresRepository(IPenyimpanan penyimpanan)
    {
        _penyimpanan = penyimpanan ?? throw new ArgumentNullException(nameof(penyimpanan));
    }

    /// <summary>Memuat progres terakhir.</summary>
    public HasilBelajar? Muat()
    {
        return _penyimpanan.Muat();
    }

    /// <summary>Menyimpan progres belajar.</summary>
    public void Simpan(HasilBelajar hasilBelajar)
    {
        ArgumentNullException.ThrowIfNull(hasilBelajar);
        _penyimpanan.Simpan(hasilBelajar);
    }
}
