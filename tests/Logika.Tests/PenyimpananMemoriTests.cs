using Logika;

namespace Logika.Tests;

public class PenyimpananMemoriTests
{
    [Fact]
    public void SimpanLaluMuat_MengembalikanNilaiYangSama()
    {
        var penyimpanan = new PenyimpananMemori();
        penyimpanan.Simpan("skor", "90");

        Assert.Equal("90", penyimpanan.Muat("skor"));
    }

    [Fact]
    public void Muat_KunciYangBelumAda_MengembalikanNull()
    {
        var penyimpanan = new PenyimpananMemori();

        Assert.Null(penyimpanan.Muat("belum-ada"));
    }

    [Fact]
    public void Simpan_DenganKunciKosong_MelemparArgumentException()
    {
        var penyimpanan = new PenyimpananMemori();

        Assert.Throws<ArgumentException>(() => penyimpanan.Simpan(" ", "nilai"));
    }
}
