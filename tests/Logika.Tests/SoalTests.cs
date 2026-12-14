
using Logika;

namespace Logika.Tests;

public class SoalTests
{
    [Fact]
    public void SoalMudah_MengembalikanTingkatKesulitanMudah()
    {
        Soal soal = BuatSoalMudah();

        Assert.Equal("Mudah", soal.TampilkanTingkatKesulitan());
    }

    [Fact]
    public void SoalSedang_MengembalikanTingkatKesulitanSedang()
    {
        Soal soal = BuatSoalSedang();

        Assert.Equal("Sedang", soal.TampilkanTingkatKesulitan());
    }

    [Fact]
    public void SoalSulit_MengembalikanTingkatKesulitanSulit()
    {
        Soal soal = BuatSoalSulit();

        Assert.Equal("Sulit", soal.TampilkanTingkatKesulitan());
    }

    [Fact]
    public void TampilkanPenjelasan_MengembalikanPembahasanSesuaiLevel()
    {
        Assert.Equal(
            "Pembahasan sederhana: Langkah mudah.",
            BuatSoalMudah().TampilkanPenjelasan()
        );

        Assert.Equal(
            "Pembahasan bertahap: Langkah sedang.",
            BuatSoalSedang().TampilkanPenjelasan()
        );

        Assert.Equal(
            "Pembahasan mendalam: Langkah sulit.",
            BuatSoalSulit().TampilkanPenjelasan()
        );
    }

    [Fact]
    public void ToString_MengembalikanIdentitasSoal()
    {
        Soal soal = BuatSoalMudah();

        Assert.Equal("Soal 1: Berapa hasil 2 + 2?", soal.ToString());
    }

    [Fact]
    public void Konstruktor_PilihanDuplikat_MelemparArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new SoalMudah(
                1,
                "Pertanyaan",
                new List<string> { "2", "2" },
                "2",
                "Pembahasan"
            )
        );
    }

    [Fact]
    public void Konstruktor_JawabanBenarTidakAdaDalamPilihan_MelemparArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new SoalMudah(
                1,
                "Pertanyaan",
                new List<string> { "2", "3" },
                "4",
                "Pembahasan"
            )
        );
    }

    [Fact]
    public void Polimorfisme_SoalMenggunakanMethodSesuaiJenisnya()
    {
        List<Soal> daftarSoal = new()
        {
            BuatSoalMudah(),
            BuatSoalSedang(),
            BuatSoalSulit()
        };

        Assert.Equal(
            new[] { "Mudah", "Sedang", "Sulit" },
            daftarSoal.Select(soal => soal.TampilkanTingkatKesulitan())
        );

        Assert.Equal(
            new[]
            {
                "Pembahasan sederhana: Langkah mudah.",
                "Pembahasan bertahap: Langkah sedang.",
                "Pembahasan mendalam: Langkah sulit."
            },
            daftarSoal.Select(soal => soal.TampilkanPenjelasan())
        );
    }

    private static SoalMudah BuatSoalMudah()
    {
        return new SoalMudah(
            1,
            "Berapa hasil 2 + 2?",
            new List<string> { "3", "4", "5", "6" },
            "4",
            "Langkah mudah."
        );
    }

    private static SoalSedang BuatSoalSedang()
    {
        return new SoalSedang(
            2,
            "Berapa hasil 5 x 3?",
            new List<string> { "10", "15", "20", "25" },
            "15",
            "Langkah sedang."
        );
    }

    private static SoalSulit BuatSoalSulit()
    {
        return new SoalSulit(
            3,
            "Berapa hasil dari 12 x 12?",
            new List<string> { "124", "144", "164", "184" },
            "144",
            "Langkah sulit."
        );
    }
}
