
using System.Text.Json;
using Logika;

namespace Aplikasi.Services;

/// <summary>
/// Menyimpan progres belajar pengguna ke berkas JSON.
/// Data tersimpan secara lokal di komputer pengguna.
/// </summary>
public class PenyimpananBerkas : IPenyimpanan
{
    private readonly string _jalur;

    public PenyimpananBerkas(string namaAplikasi)
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            namaAplikasi
        );

        Directory.CreateDirectory(folder);
        _jalur = Path.Combine(folder, "progres.json");
    }

    public HasilBelajar? Muat()
    {
        try
        {
            if (!File.Exists(_jalur))
                return null;

            var json = File.ReadAllText(_jalur);
            return JsonSerializer.Deserialize<HasilBelajar>(json);
        }
        catch (Exception e) when (e is IOException or JsonException)
        {
            return null;
        }
    }

    public void Simpan(HasilBelajar hasilBelajar)
    {
        ArgumentNullException.ThrowIfNull(hasilBelajar);

        try
        {
            var json = JsonSerializer.Serialize(hasilBelajar);
            File.WriteAllText(_jalur, json);
        }
        catch (IOException)
        {
            // Gagal menyimpan; aplikasi tetap berjalan.
        }
    }
}
