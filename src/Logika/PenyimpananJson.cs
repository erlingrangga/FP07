using System.Text.Json;

namespace Logika;

/// <summary>Menyimpan progres sebagai berkas JSON di folder yang diberikan.</summary>
// TODO(kelompok): K5 - IDisposable belum ada (sesuai diagram proposal).
public class PenyimpananJson : IPenyimpanan
{
    private readonly string _jalur;
    private readonly Dictionary<string, string> _data;

    public PenyimpananJson(string folder)
    {
        if (string.IsNullOrWhiteSpace(folder))
            throw new ArgumentException("Folder tidak boleh kosong.", nameof(folder));

        Directory.CreateDirectory(folder);
        _jalur = Path.Combine(folder, "progres.json");
        // TODO(kelompok): K5 - JsonException bila progres.json rusak membuat aplikasi
        // tidak bisa dibuka; tentukan penanganannya (PenyimpananProgresException) bersama kelompok.
        _data = Baca();
    }

    public string? Muat(string kunci) => _data.TryGetValue(kunci, out var nilai) ? nilai : null;

    public void Simpan(string kunci, string nilai)
    {
        _data[kunci] = nilai;
        // TODO(kelompok): K5 - tangani IOException/UnauthorizedAccessException;
        // penulisan belum atomik dan _data sudah berubah sebelum file tertulis.
        File.WriteAllText(_jalur, JsonSerializer.Serialize(_data));
    }

    private Dictionary<string, string> Baca()
    {
        if (!File.Exists(_jalur))
            return new Dictionary<string, string>();

        var isi = File.ReadAllText(_jalur);
        // TODO(kelompok): K5 - JsonException bila progres.json rusak membuat aplikasi
        // tidak bisa dibuka; tentukan penanganannya (PenyimpananProgresException) bersama kelompok.
        return JsonSerializer.Deserialize<Dictionary<string, string>>(isi) ?? new Dictionary<string, string>();
    }
}
