using Aplikasi.Services;
using Logika;

namespace Aplikasi.Tests;

public class BankSoalTests
{
    [Fact]
    public void Muat_BankSoalMemiliki30ButirDanTigaLevel()
    {
        var bank = BankSoal.Muat();

        Assert.Equal(30, bank.DaftarSoal.Count);
        Assert.Equal(10, bank.DaftarSoal.Count(soal => soal.TingkatKesulitan == "Mudah"));
        Assert.Equal(10, bank.DaftarSoal.Count(soal => soal.TingkatKesulitan == "Sedang"));
        Assert.Equal(10, bank.DaftarSoal.Count(soal => soal.TingkatKesulitan == "Sulit"));
    }

    [Fact]
    public void BuatSoal_MenghasilkanTurunanSoalSesuaiDenganTingkatKesulitan()
    {
        var bank = BankSoal.Muat();

        Assert.All(bank.BuatSoal("Mudah"), butir => Assert.IsType<SoalMudah>(butir));
        Assert.All(bank.BuatSoal("Sedang"), butir => Assert.IsType<SoalSedang>(butir));
        Assert.All(bank.BuatSoal("Sulit"), butir => Assert.IsType<SoalSulit>(butir));
    }
}
