
using Logika;

namespace Logika.Tests;

public class LatihanTests
{
    [Fact]
    public void Jawab_DenganJawabanBenar_MenambahJumlahBenar()
    {
        // Arrange
        var soal = new SoalMudah(
            1,
            "Berapa hasil 2 + 2?",
            new List<string> { "3", "4", "5", "6" },
            "4",
            "Hasil dari 2 + 2 adalah 4."
        );

        var latihan = new Latihan(new List<Soal> { soal });

        // Act
        bool hasil = latihan.Jawab("4");

        // Assert
        Assert.True(hasil);
        Assert.Equal(1, latihan.JumlahBenar);
    }

    [Fact]
    public void Jawab_DenganJawabanSalah_TidakMenambahJumlahBenar()
    {
        // Arrange
        var soal = new SoalMudah(
            1,
            "Berapa hasil 2 + 2?",
            new List<string> { "3", "4", "5", "6" },
            "4",
            "Hasil dari 2 + 2 adalah 4."
        );

        var latihan = new Latihan(new List<Soal> { soal });

        // Act
        bool hasil = latihan.Jawab("3");

        // Assert
        Assert.False(hasil);
        Assert.Equal(0, latihan.JumlahBenar);
    }

    [Fact]
    public void Jawab_SoalYangSudahDijawab_MelemparException()
    {
        // Arrange
        var soal = new SoalMudah(
            1,
            "Berapa hasil 2 + 2?",
            new List<string> { "3", "4", "5", "6" },
            "4",
            "Hasil dari 2 + 2 adalah 4."
        );

        var latihan = new Latihan(new List<Soal> { soal });

        // Act
        latihan.Jawab("4");

        // Assert
        Assert.Throws<InvalidOperationException>(
            () => latihan.Jawab("3")
        );
    }

    [Fact]
    public void Lanjutkan_SebelumMenjawabSoal_MelemparException()
    {
        // Arrange
        var soal = new SoalMudah(
            1,
            "Berapa hasil 2 + 2?",
            new List<string> { "3", "4", "5", "6" },
            "4",
            "Hasil dari 2 + 2 adalah 4."
        );

        var latihan = new Latihan(new List<Soal> { soal });

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => latihan.Lanjutkan()
        );
    }

    [Fact]
    public void Skor_SetelahMenjawabSemuaSoal_MenghasilkanNilaiBenar()
    {
        // Arrange
        var soal1 = new SoalMudah(
            1,
            "Berapa hasil 2 + 2?",
            new List<string> { "3", "4", "5", "6" },
            "4",
            "Hasil dari 2 + 2 adalah 4."
        );

        var soal2 = new SoalMudah(
            2,
            "Berapa hasil 3 + 2?",
            new List<string> { "4", "5", "6", "7" },
            "5",
            "Hasil dari 3 + 2 adalah 5."
        );

        var latihan = new Latihan(new List<Soal> { soal1, soal2 });

        // Act
        latihan.Jawab("4");
        latihan.Lanjutkan();

        latihan.Jawab("4");
        latihan.Lanjutkan();

        // Assert
        Assert.Equal(1, latihan.JumlahBenar);
        Assert.Equal(50, latihan.Skor);
        Assert.True(latihan.Selesai);
    }
}
