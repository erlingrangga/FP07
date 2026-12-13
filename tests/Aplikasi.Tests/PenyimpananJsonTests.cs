using Aplikasi.Services;
using Logika;

namespace Aplikasi.Tests;

public class PenyimpananJsonTests
{
    [Fact]
    public void SimpanLaluMuat_DapatMengembalikanNilaiSetelahObjekDibuatUlang()
    {
        var folder = BuatFolderSementara();

        try
        {
            using (var penyimpanan = new PenyimpananJson(folder))
                penyimpanan.Simpan("uji.skor", "85");

            using var penyimpananBaru = new PenyimpananJson(folder);
            Assert.Equal("85", penyimpananBaru.Muat("uji.skor"));
        }
        finally
        {
            HapusFolderSementara(folder);
        }
    }

    [Fact]
    public void Muat_KunciYangBelumAda_MengembalikanNull()
    {
        var folder = BuatFolderSementara();

        try
        {
            using var penyimpanan = new PenyimpananJson(folder);
            Assert.Null(penyimpanan.Muat("belum-ada"));
        }
        finally
        {
            HapusFolderSementara(folder);
        }
    }

    [Fact]
    public void Konstruktor_DenganJsonRusak_MelemparPenyimpananProgresException()
    {
        var folder = BuatFolderSementara();

        try
        {
            File.WriteAllText(Path.Combine(folder, "progres.json"), "{data rusak");
            Assert.Throws<PenyimpananProgresException>(() => new PenyimpananJson(folder));
            Assert.True(File.Exists(Path.Combine(folder, "progres.json")));
        }
        finally
        {
            HapusFolderSementara(folder);
        }
    }

    [Fact]
    public void OperasiSetelahDispose_MelemparObjectDisposedException()
    {
        var folder = BuatFolderSementara();

        try
        {
            var penyimpanan = new PenyimpananJson(folder);
            penyimpanan.Dispose();

            Assert.Throws<ObjectDisposedException>(() =>
{
    penyimpanan.Muat("uji");
});
        }
        finally
        {
            HapusFolderSementara(folder);
        }
    }

    private static string BuatFolderSementara()
    {
        var folder = Path.Combine(Path.GetTempPath(), "AljaLearn.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        return folder;
    }

    private static void HapusFolderSementara(string folder)
    {
        if (Directory.Exists(folder))
            Directory.Delete(folder, recursive: true);
    }
}
