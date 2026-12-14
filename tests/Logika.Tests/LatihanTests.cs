
using Logika;

namespace Logika.Tests;

public class LatihanTests
{
    private static readonly IWaktu WaktuUji = new WaktuTetap(
        new DateTime(2026, 12, 14, 10, 0, 0));

    private static SoalMudah BuatSoal(int id, string jawaban = "4") => new(
        id,
        "Berapa hasil 2 + 2?",
        new List<string> { "3", "4", "5", "6" },
        jawaban,
        "Hasil dari 2 + 2 adalah 4.");

    private static Latihan BuatLatihan(
        IEnumerable<Soal> soal,
        IPenyimpanan? penyimpanan = null,
        int level = 1)
    {
        return new Latihan(
            soal,
            penyimpanan ?? new PenyimpananMemori(),
            level,
            WaktuUji);
    }

    [Fact]
    public void Jawab_DenganJawabanBenar_MenambahJumlahBenar()
    {
        var latihan = BuatLatihan(new[] { BuatSoal(1) });

        var hasil = latihan.Jawab("4");

        Assert.True(hasil);
        Assert.Equal(1, latihan.JumlahBenar);
    }

    [Fact]
    public void Jawab_DenganJawabanSalah_TidakMenambahJumlahBenar()
    {
        var latihan = BuatLatihan(new[] { BuatSoal(1) });

        var hasil = latihan.Jawab("3");

        Assert.False(hasil);
        Assert.Equal(0, latihan.JumlahBenar);
    }

    [Fact]
    public void Jawab_DenganJawabanDiLuarPilihan_MelemparJawabanTidakValidException()
    {
        var latihan = BuatLatihan(new[] { BuatSoal(1) });

        Assert.Throws<JawabanTidakValidException>(
            () => latihan.Jawab("jawaban lain"));
    }

    [Fact]
    public void Jawab_SoalYangSudahDijawab_MelemparException()
    {
        var latihan = BuatLatihan(new[] { BuatSoal(1) });
        latihan.Jawab("4");

        Assert.Throws<InvalidOperationException>(
            () => latihan.Jawab("3"));
    }

    [Fact]
    public void Lanjutkan_SebelumMenjawabSoal_MelemparException()
    {
        var latihan = BuatLatihan(new[] { BuatSoal(1) });

        Assert.Throws<InvalidOperationException>(
            () => latihan.Lanjutkan());
    }

    [Fact]
    public void SoalSelesai_DibangkitkanSetelahJawabanDiperiksa()
    {
        var latihan = BuatLatihan(new[] { BuatSoal(1) });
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
        var latihan = BuatLatihan(soal, penyimpanan, 2);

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
        Assert.Equal(WaktuUji.Sekarang, progres.Tanggal);
    }

    [Fact]
    public void PerbaruiProgres_MempertahankanLevelYangSebelumnyaSelesai()
    {
        var penyimpanan = new PenyimpananMemori();
        penyimpanan.Simpan(
            new HasilBelajar(80, 1, WaktuUji.Sekarang));

        var latihan = BuatLatihan(
            new[] { BuatSoal(1) },
            penyimpanan,
            2);

        latihan.Jawab("4");
        latihan.Lanjutkan();

        Assert.Equal(
            new[] { 1, 2 },
            penyimpanan.Muat()!.LevelSelesai);
    }
}

public class JawabanTidakValidExceptionTests
{
    [Fact]
    public void JawabanTidakValidException_MenyimpanPesanKesalahan()
    {
        var exception = new JawabanTidakValidException(
            "Pilihan tidak tersedia.");

        Assert.Equal(
            "Pilihan tidak tersedia.",
            exception.Message);
    }
}

internal sealed class WaktuTetap : IWaktu
{
    public DateTime Sekarang { get; }

    public WaktuTetap(DateTime sekarang)
    {
        Sekarang = sekarang;
    }
}
