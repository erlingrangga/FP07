using System.Text;
using System.Text.Json;
using Logika;

namespace Aplikasi.Services;

/// <summary>
/// Implementasi IPenyimpanan dengan satu berkas JSON lokal di %AppData%\AljaLearn.
/// Diletakkan di proyek Aplikasi agar proyek Logika tidak mengakses sistem berkas (K7).
/// </summary>
public sealed class PenyimpananJson : IPenyimpanan, IDisposable
{
    private readonly string _jalurBerkas;
    private readonly object _gerbang = new();
    private bool _sudahDibuang;

    private static readonly JsonSerializerOptions OpsiJson = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    /// <summary>Menggunakan lokasi standar %AppData%\AljaLearn\progres.json.</summary>
    public PenyimpananJson()
        : this(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "AljaLearn"))
    {
    }

    /// <summary>Konstruktor dengan folder khusus, terutama untuk pengujian.</summary>
    public PenyimpananJson(string folder)
    {
        if (string.IsNullOrWhiteSpace(folder))
            throw new ArgumentException("Folder penyimpanan tidak boleh kosong.", nameof(folder));

        var folderLengkap = Path.GetFullPath(folder);
        _jalurBerkas = Path.Combine(folderLengkap, "progres.json");

        try
        {
            Directory.CreateDirectory(folderLengkap);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new PenyimpananProgresException("Folder progres AljaLearn tidak dapat dibuat atau diakses.", ex);
        }
    }

    public HasilBelajar? Muat()
    {
        lock (_gerbang)
        {
            PastikanBelumDibuang();

            if (!File.Exists(_jalurBerkas))
                return null;

            try
            {
                var json = File.ReadAllText(_jalurBerkas, Encoding.UTF8);
                var data = BacaData(json);
                if (data is null)
                    throw new JsonException("Isi berkas progres kosong atau tidak sesuai format.");

                return new HasilBelajar(data.Skor, data.LevelSelesai, data.Tanggal);
            }
            catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException or ArgumentException)
            {
                throw new PenyimpananProgresException(
                    "Berkas progres.json rusak atau tidak dapat dibaca. Berkas asli tidak dihapus.", ex);
            }
        }
    }

    public void Simpan(HasilBelajar hasilBelajar)
    {
        ArgumentNullException.ThrowIfNull(hasilBelajar);

        lock (_gerbang)
        {
            PastikanBelumDibuang();

            var data = new HasilBelajarData
            {
                Skor = hasilBelajar.Skor,
                LevelSelesai = hasilBelajar.LevelSelesai.ToList(),
                Tanggal = hasilBelajar.Tanggal
            };

            var json = JsonSerializer.Serialize(data, OpsiJson);
            var jalurSementara = _jalurBerkas + "." + Guid.NewGuid().ToString("N") + ".tmp";

            try
            {
                File.WriteAllText(jalurSementara, json, new UTF8Encoding(false));
                File.Move(jalurSementara, _jalurBerkas, overwrite: true);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new PenyimpananProgresException(
                    "Progres AljaLearn gagal disimpan. Berkas progres sebelumnya tetap dipertahankan.", ex);
            }
            finally
            {
                BersihkanBerkasSementara(jalurSementara);
            }
        }
    }

    /// <summary>Menutup penggunaan objek penyimpanan; operasi berikutnya akan ditolak.</summary>
    public void Dispose()
    {
        lock (_gerbang)
        {
            _sudahDibuang = true;
        }
    }

    private static HasilBelajarData? BacaData(string json)
    {
        using var dokumen = JsonDocument.Parse(json);
        var akar = dokumen.RootElement;

        // Membaca format progres langsung yang digunakan versi sekarang.
        if (akar.ValueKind == JsonValueKind.Object &&
            (akar.TryGetProperty("skor", out _) || akar.TryGetProperty("Skor", out _)))
        {
            return akar.Deserialize<HasilBelajarData>(OpsiJson);
        }

        // Kompatibilitas dengan format lama: dictionary berisi JSON hasil belajar.
        if (akar.ValueKind == JsonValueKind.Object &&
            akar.TryGetProperty("aljalearn.hasil-belajar.v1", out var nilaiLama) &&
            nilaiLama.ValueKind == JsonValueKind.String)
        {
            return JsonSerializer.Deserialize<HasilBelajarData>(nilaiLama.GetString()!, OpsiJson);
        }

        throw new JsonException("Struktur berkas progres tidak dikenali.");
    }

    private void PastikanBelumDibuang()
    {
        ObjectDisposedException.ThrowIf(_sudahDibuang, this);
    }

    private static void BersihkanBerkasSementara(string jalur)
    {
        try
        {
            if (File.Exists(jalur))
                File.Delete(jalur);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            System.Diagnostics.Debug.WriteLine($"Berkas sementara tidak dapat dihapus: {ex.Message}");
        }
    }
}
