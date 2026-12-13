using Logika;

namespace Logika.Tests;

public class PenyimpananMemoriTests
{
    [Fact]
    public void Muat_TanpaProgres_MengembalikanNull()
    {
        var penyimpanan = new PenyimpananMemori();

        Assert.Null(penyimpanan.Muat());
    }

    [Fact]
    public void SimpanLaluMuat_MengembalikanProgresYangSama()
    {
        var penyimpanan = new PenyimpananMemori();
        var tanggal = new DateTime(2026, 12, 14);
        penyimpanan.Simpan(new HasilBelajar(90, new[] { 1, 3 }, tanggal));

        var hasil = penyimpanan.Muat();

        Assert.NotNull(hasil);
        Assert.Equal(90, hasil.Skor);
        Assert.Equal(new[] { 1, 3 }, hasil.LevelSelesai);
        Assert.Equal(tanggal, hasil.Tanggal);
    }

    [Fact]
    public void Simpan_NilaiNull_MelemparArgumentNullException()
    {
        var penyimpanan = new PenyimpananMemori();

        Assert.Throws<ArgumentNullException>(() => penyimpanan.Simpan(null!));
    }
}
