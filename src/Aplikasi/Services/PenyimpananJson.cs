using System.Diagnostics;
using System.Text.Json;
using Logika;

namespace Aplikasi.Services;

/// <summary>
/// Implementasi IPenyimpanan menggunakan berkas JSON lokal di folder %AppData%\AljaLearn.
/// Kelas ini berada di proyek Aplikasi agar proyek Logika tidak bergantung pada sistem berkas (K7).
/// </summary>
public sealed class PenyimpananJson : IPenyimpanan, IDisposable
{
    private readonly string _jalur;
    private readonly object _gerbang = new();
    private Dictionary<string, string> _data;
    private bool _sudahDibuang;

    /// <summary>Menggunakan lokasi standar %AppData%\AljaLearn\progres.json.</summary>
    public PenyimpananJson()
        : this(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "AljaLearn"))
    {
    }

    /// <summary>Menggunakan folder khusus, terutama untuk pengujian.</summary>
    public PenyimpananJson(string folder)
    {
        if (string.IsNullOrWhiteSpace(folder))
            throw new ArgumentException("Folder penyimpanan tidak boleh kosong.", nameof(folder));

        _jalur = Path.Combine(folder, "progres.json");

        try
        {
            Directory.CreateDirectory(folder);
            _data = BacaBerkas();
        }
        catch (PenyimpananProgresException)
        {
            throw;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new PenyimpananProgresException("Folder progres AljaLearn tidak dapat dibuka.", ex);
        }
    }

    /// <inheritdoc />
    public string? Muat(string kunci)
    {
        ValidasiKunci(kunci);

        lock (_gerbang)
        {
            PastikanBelumDibuang();
            return _data.TryGetValue(kunci, out var nilai) ? nilai : null;
        }
    }

    /// <inheritdoc />
    public void Simpan(string kunci, string nilai)
    {
        ValidasiKunci(kunci);
        ArgumentNullException.ThrowIfNull(nilai);

        lock (_gerbang)
        {
            PastikanBelumDibuang();

            // Salinan dibuat terlebih dahulu agar data di memori tidak berubah bila penulisan gagal.
            var dataBaru = new Dictionary<string, string>(_data)
            {
                [kunci] = nilai
            };
            var jalurSementara = _jalur + "." + Guid.NewGuid().ToString("N") + ".tmp";

            try
            {
                var json = JsonSerializer.Serialize(dataBaru, OpsiJson);
                File.WriteAllText(jalurSementara, json);
                File.Move(jalurSementara, _jalur, overwrite: true);
                _data = dataBaru;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new PenyimpananProgresException("Progres AljaLearn gagal disimpan. Data sebelumnya tetap dipertahankan.", ex);
            }
            finally
            {
                BersihkanBerkasSementara(jalurSementara);
            }
        }
    }

    /// <summary>Menandai objek tidak dapat digunakan lagi.</summary>
    public void Dispose()
    {
        lock (_gerbang)
        {
            _sudahDibuang = true;
        }
    }

    private Dictionary<string, string> BacaBerkas()
    {
        if (!File.Exists(_jalur))
            return new Dictionary<string, string>();

        try
        {
            var json = File.ReadAllText(_jalur);
            var data = JsonSerializer.Deserialize<Dictionary<string, string>>(json, OpsiJson);
            if (data is null || data.Any(item => string.IsNullOrWhiteSpace(item.Key) || item.Value is null))
                throw new JsonException("Struktur data progres tidak sesuai.");

            return data;
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            throw new PenyimpananProgresException(
                "Berkas progres.json rusak atau tidak dapat dibaca. Berkas asli tidak dihapus.", ex);
        }
    }

    private static readonly JsonSerializerOptions OpsiJson = new()
    {
        WriteIndented = true
    };

    private static void ValidasiKunci(string kunci)
    {
        if (string.IsNullOrWhiteSpace(kunci))
            throw new ArgumentException("Kunci penyimpanan tidak boleh kosong.", nameof(kunci));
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
            // Kegagalan membersihkan berkas sementara tidak boleh menutupi error penyimpanan utama.
            Debug.WriteLine($"Berkas sementara tidak dapat dihapus: {ex.Message}");
        }
    }
}
