
using Aplikasi.Services;
using Logika;

namespace Aplikasi.Tests;

public class PengelolaLatihanTests
{
    private static PengelolaLatihan BuatPengelola(
        out IPenyimpanan penyimpanan)
    {
        penyimpanan = new PenyimpananMemori();

        return new PengelolaLatihan(
            BankSoal.Muat(),
            penyimpanan,
            new WaktuSistem());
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

    [Theory]
    [InlineData("")]
    [InlineData("expert")]
    public void Mulai_DenganTingkatKesulitanTidakValid_MelemparException(
        string tingkatKesulitan)
    {
        var pengelola = BuatPengelola(out _);

        Assert.Throws<ArgumentException>(
            () => pengelola.Mulai(tingkatKesulitan));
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
    public void MenyelesaikanSatuLevel_MenyimpanProgresMelaluiIPenyimpananYangDiinjeksikan()
    {
        var pengelola = BuatPengelola(out var penyimpanan);
        var latihan = pengelola.Mulai("easy");

        SelesaikanLatihan(pengelola, latihan);

        var progres = penyimpanan.Muat();

        Assert.NotNull(progres);
        Assert.Equal(100, progres.Skor);
        Assert.Equal(new[] { 1 }, progres.LevelSelesai);
    }

    [Fact]
    public void MenyelesaikanDuaLevel_MempertahankanProgresSebelumnya()
    {
        var pengelola = BuatPengelola(out var penyimpanan);

        SelesaikanLatihan(
            pengelola,
            pengelola.Mulai("easy"));

        SelesaikanLatihan(
            pengelola,
            pengelola.Mulai("medium"));

        Assert.Equal(
            new[] { 1, 2 },
            penyimpanan.Muat()!.LevelSelesai);
    }

    [Fact]
    public void MenyelesaikanLevelDenganPenyimpananJson_ProgresTetapAdaSetelahPenyimpananDibukaUlang()
    {
        var folder = Path.Combine(
            Path.GetTempPath(),
            "AljaLearn.Tests",
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(folder);
        var tanggalSebelumUji = DateTime.Now;

        try
        {
            using (var penyimpanan = new PenyimpananJson(folder))
            {
                var pengelola = new PengelolaLatihan(
                    BankSoal.Muat(),
                    penyimpanan,
                    new WaktuSistem());

                SelesaikanLatihan(
                    pengelola,
                    pengelola.Mulai("mudah"));
            }

            using var penyimpananBaru = new PenyimpananJson(folder);
            var hasil = penyimpananBaru.Muat();

            Assert.NotNull(hasil);
            Assert.Equal(100, hasil.Skor);
            Assert.Equal(new[] { 1 }, hasil.LevelSelesai);
            Assert.True(hasil.Tanggal >= tanggalSebelumUji);
        }
        finally
        {
            if (Directory.Exists(folder))
                Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public void Mulai_LatihanSebelumnyaSelesaiTetapiGagalDisimpan_MenolakLatihanBaru()
    {
        var penyimpanan = new PenyimpananGagalSaatMenyimpan();

        var pengelola = new PengelolaLatihan(
            BankSoal.Muat(),
            penyimpanan,
            new WaktuSistem());

        var latihan = pengelola.Mulai("mudah");

        Assert.Throws<PenyimpananProgresException>(
            () => SelesaikanLatihan(pengelola, latihan));

        Assert.Throws<InvalidOperationException>(
            () => pengelola.Mulai("sedang"));
    }

    [Fact]
    public void Pengelola_MenerimaIPenyimpananSecaraLangsungUntukDiinjeksikanKeLatihan()
    {
        var penyimpanan = new PenyimpananMemori();

        var pengelola = new PengelolaLatihan(
            BankSoal.Muat(),
            penyimpanan,
            new WaktuSistem());

        var latihan = pengelola.Mulai("mudah");

        Assert.NotNull(latihan);
        Assert.Null(penyimpanan.Muat());
    }

    private static void SelesaikanLatihan(
        PengelolaLatihan pengelola,
        Latihan latihan)
    {
        while (!latihan.Selesai)
        {
            pengelola.Jawab(
                latihan.SoalSaatIni!.JawabanBenar);

            pengelola.Lanjutkan();
        }
    }

    private sealed class PenyimpananGagalSaatMenyimpan : IPenyimpanan
    {
        public HasilBelajar? Muat() => null;

        public void Simpan(HasilBelajar hasilBelajar)
        {
            throw new PenyimpananProgresException(
                "Simulasi kegagalan penyimpanan.");
        }
    }
}
