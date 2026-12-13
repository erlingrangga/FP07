using Logika;

namespace Logika.Tests;

public class LatihanTests
{
    private static SoalMudah BuatSoal(int id, string jawaban = "4") => new(
        id,
        "Berapa hasil 2 + 2?",
        new List<string> { "3", "4", "5", "6" },
        jawaban,
        "Hasil dari 2 + 2 adalah 4.");

    [Fact]
    public void Jawab_DenganJawabanBenar_MenambahJumlahBenar()
    {
        var latihan = new Latihan(new[] { BuatSoal(1) }, new PenyimpananMemori(), 1);

        var hasil = latihan.Jawab("4");

        Assert.True(hasil);
        Assert.Equal(1, latihan.JumlahBenar);
    }

    [Fact]
    public void Jawab_DenganJawabanSalah_TidakMenambahJumlahBenar()
    {
        var latihan = new Latihan(new[] { BuatSoal(1) }, new PenyimpananMemori(), 1);

        var hasil = latihan.Jawab("3");

        Assert.False(hasil);
        Assert.Equal(0, latihan.JumlahBenar);
    }

    [Fact]
    public void Jawab_DenganJawabanDiLuarPilihan_MelemparJawabanTidakValidException()
    {
        var latihan = new Latihan(new[] { BuatSoal(1) }, new PenyimpananMemori(), 1);

        Assert.Throws<JawabanTidakValidException>(() => { _ = latihan.Jawab("jawaban lain"); });
    }

    [Fact]
    public void Jawab_SoalYangSudahDijawab_MelemparException()
    {
        var latihan = new Latihan(new[] { BuatSoal(1) }, new PenyimpananMemori(), 1);
        latihan.Jawab("4");

        Assert.Throws<InvalidOperationException>(() => { _ = latihan.Jawab("3"); });
    }

    [Fact]
    public void Lanjutkan_SebelumMenjawabSoal_MelemparException()
    {
        var latihan = new Latihan(new[] { BuatSoal(1) }, new PenyimpananMemori(), 1);

        Assert.Throws<InvalidOperationException>(() => latihan.Lanjutkan());
    }

    [Fact]
    public void SoalSelesai_DibangkitkanSetelahJawabanDiperiksa()
    {
        var latihan = new Latihan(new[] { BuatSoal(1) }, new PenyimpananMemori(), 1);
        SoalSelesaiEventArgs? diterima = null;
        latihan.SoalSelesai += (_, args) => diterima = args;

        latihan.Jawab("4");

        Assert.NotNull(diterima);
        Assert.True(diterima.Benar);
        Assert.Equal(1, diterima.Soal.Id);
    }

    [Fact]
    public void Lanjutkan_SampaiSelesai_MenyimpanProgresMelaluiIPenyimpanan()
    {
        var penyimpanan = new PenyimpananMemori();
        var soal = new[] { BuatSoal(1), BuatSoal(2) };
        var latihan = new Latihan(soal, penyimpanan, 2);

        latihan.Jawab("4");
        latihan.Lanjutkan();
        latihan.Jawab("3");
        latihan.Lanjutkan();

        var progres = penyimpanan.Muat();
        Assert.True(latihan.Selesai);
        Assert.True(latihan.ProgresSudahDisimpan);
        Assert.NotNull(progres);
        Assert.Equal(50, progres.Skor);
        Assert.Equal(new[] { 2 }, progres.LevelSelesai);
    }

    [Fact]
    public void PerbaruiProgres_MempertahankanLevelYangSebelumnyaSelesai()
    {
        var penyimpanan = new PenyimpananMemori();
        penyimpanan.Simpan(new HasilBelajar(80, 1, DateTime.Now));
        var latihan = new Latihan(new[] { BuatSoal(1) }, penyimpanan, 2);

        latihan.Jawab("4");
        latihan.Lanjutkan();

        Assert.Equal(new[] { 1, 2 }, penyimpanan.Muat()!.LevelSelesai);
    }
}

public class JawabanTidakValidExceptionTests
{
    [Fact]
    public void JawabanTidakValidException_MenyimpanPesanKesalahan()
    {
        var exception = new JawabanTidakValidException("Pilihan tidak tersedia.");

        Assert.Equal("Pilihan tidak tersedia.", exception.Message);
    }
}
