
using Aplikasi.Services;
using Logika;

namespace Aplikasi.Tests;

public class PengelolaLatihanTests
{
    private static PengelolaLatihan BuatPengelola(
        out PenyimpananProgresRepository repository)
    {
        var bankSoal = BankSoal.Muat();
        var penyimpanan = new PenyimpananMemori();
        repository = new PenyimpananProgresRepository(penyimpanan);

        return new PengelolaLatihan(bankSoal, repository);
    }

    [Theory]
    [InlineData("easy", typeof(SoalMudah))]
    [InlineData("medium", typeof(SoalSedang))]
    [InlineData("hard", typeof(SoalSulit))]
    public void Mulai_MenghasilkanSoalSesuaiTingkatKesulitan(
        string tingkatKesulitan,
        Type tipeSoal)
    {
        var pengelola = BuatPengelola(out _);

        var latihan = pengelola.Mulai(tingkatKesulitan);

        Assert.Equal(10, latihan.TotalSoal);
        Assert.IsType(tipeSoal, latihan.SoalSaatIni);
    }

    [Fact]
    public void Mulai_DenganTingkatKesulitanTidakValid_MelemparException()
    {
        var pengelola = BuatPengelola(out _);

        Assert.Throws<ArgumentException>(
            () => pengelola.Mulai("expert"));
    }

    [Fact]
    public void Mulai_SaatLatihanBelumSelesai_MelemparException()
    {
        var pengelola = BuatPengelola(out _);

        pengelola.Mulai("easy");

        Assert.Throws<InvalidOperationException>(
            () => pengelola.Mulai("medium"));
    }

    [Fact]
    public void Lanjutkan_SetelahSemuaSoalSelesai_MenyimpanProgres()
    {
        var pengelola = BuatPengelola(out var repository);

        var latihan = pengelola.Mulai("easy");

        SelesaikanLatihan(pengelola, latihan);

        var hasil = repository.Muat();

        Assert.NotNull(hasil);
        Assert.Equal(100, hasil.Skor);
        Assert.Equal(new[] { 1 }, hasil.LevelSelesai);
    }

    [Fact]
    public void MenyelesaikanDuaLevel_MempertahankanProgresSebelumnya()
    {
        var pengelola = BuatPengelola(out var repository);

        var latihanMudah = pengelola.Mulai("easy");
        SelesaikanLatihan(pengelola, latihanMudah);

        var latihanSedang = pengelola.Mulai("medium");
        SelesaikanLatihan(pengelola, latihanSedang);

        var hasil = repository.Muat();

        Assert.NotNull(hasil);
        Assert.Equal(new[] { 1, 2 }, hasil.LevelSelesai);
    }

    private static void SelesaikanLatihan(
        PengelolaLatihan pengelola,
        Latihan latihan)
    {
        while (!latihan.Selesai)
        {
            var jawabanBenar = latihan.SoalSaatIni!.JawabanBenar;

            pengelola.Jawab(jawabanBenar);
            pengelola.Lanjutkan();
        }
    }
}
