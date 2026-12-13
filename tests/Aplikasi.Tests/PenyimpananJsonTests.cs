using Aplikasi.Services;
using Logika;

namespace Aplikasi.Tests;

public class PenyimpananJsonTests
{
    [Fact]
    public void SimpanLaluMuat_DapatMengembalikanProgresSetelahObjekDibuatUlang()
    {
        var folder = BuatFolderSementara();
        var tanggal = new DateTime(2026, 12, 14, 10, 30, 0);

        try
        {
            using (var penyimpanan = new PenyimpananJson(folder))
                penyimpanan.Simpan(new HasilBelajar(85, new[] { 1, 2 }, tanggal));

            using var penyimpananBaru = new PenyimpananJson(folder);
            var hasil = penyimpananBaru.Muat();

            Assert.NotNull(hasil);
            Assert.Equal(85, hasil.Skor);
            Assert.Equal(new[] { 1, 2 }, hasil.LevelSelesai);
            Assert.Equal(tanggal, hasil.Tanggal);
        }
        finally
        {
            HapusFolderSementara(folder);
        }
    }


    [Fact]
    public void Muat_FormatLamaDariRepositorySebelumnya_MasihDapatDibaca()
    {
        var folder = BuatFolderSementara();
        var jalur = Path.Combine(folder, "progres.json");
        var tanggal = new DateTime(2026, 12, 12, 9, 0, 0);
        var dataHasilBelajar = System.Text.Json.JsonSerializer.Serialize(new
        {
            Skor = 75.0,
            LevelSelesai = new[] { 1, 2 },
            Tanggal = tanggal
        });
        var formatLama = System.Text.Json.JsonSerializer.Serialize(
            new Dictionary<string, string>
            {
                ["aljalearn.hasil-belajar.v1"] = dataHasilBelajar
            });

        try
        {
            File.WriteAllText(jalur, formatLama);
            using var penyimpanan = new PenyimpananJson(folder);

            var hasil = penyimpanan.Muat();

            Assert.NotNull(hasil);
            Assert.Equal(75, hasil.Skor);
            Assert.Equal(new[] { 1, 2 }, hasil.LevelSelesai);
            Assert.Equal(tanggal, hasil.Tanggal);
        }
        finally
        {
            HapusFolderSementara(folder);
        }
    }

    [Fact]
    public void Muat_TanpaBerkasProgres_MengembalikanNull()
    {
        var folder = BuatFolderSementara();
        try
        {
            using var penyimpanan = new PenyimpananJson(folder);
            Assert.Null(penyimpanan.Muat());
        }
        finally
        {
            HapusFolderSementara(folder);
        }
    }

    [Fact]
    public void Muat_DenganBerkasRusak_MelemparExceptionDanTidakMenghapusBerkas()
    {
        var folder = BuatFolderSementara();
        var jalur = Path.Combine(folder, "progres.json");

        try
        {
            File.WriteAllText(jalur, "{data rusak");
            using var penyimpanan = new PenyimpananJson(folder);

            Assert.Throws<PenyimpananProgresException>(() => { _ = penyimpanan.Muat(); });
            Assert.True(File.Exists(jalur));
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

            Assert.Throws<ObjectDisposedException>(() => { _ = penyimpanan.Muat(); });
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
