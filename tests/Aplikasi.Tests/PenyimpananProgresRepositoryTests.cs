using Aplikasi.Services;
using Logika;

namespace Aplikasi.Tests;

public class PenyimpananProgresRepositoryTests
{
    [Fact]
    public void SimpanDanMuat_MempertahankanSkorTanggalDanLevelSelesai()
    {
        var penyimpanan = new PenyimpananMemori();
        var repository = new PenyimpananProgresRepository(penyimpanan);
        var tanggal = new DateTime(2026, 12, 10, 13, 30, 0);
        var hasil = new HasilBelajar(90, new[] { 1, 3 }, tanggal);

        repository.Simpan(hasil);
        var hasilMuat = repository.Muat();

        Assert.NotNull(hasilMuat);
        Assert.Equal(90, hasilMuat.Skor);
        Assert.Equal(new[] { 1, 3 }, hasilMuat.LevelSelesai);
        Assert.Equal(tanggal, hasilMuat.Tanggal);
    }

    [Fact]
    public void Muat_TanpaData_MengembalikanNull()
    {
        var repository = new PenyimpananProgresRepository(new PenyimpananMemori());

        Assert.Null(repository.Muat());
    }
}
