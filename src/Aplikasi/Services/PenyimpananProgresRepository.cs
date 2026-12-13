using System.Text.Json;
using Logika;

namespace Aplikasi.Services;

/// <summary>Mengubah HasilBelajar menjadi JSON dan menyimpannya melalui IPenyimpanan.</summary>
public sealed class PenyimpananProgresRepository
{
    private const string KunciProgres = "aljalearn.hasil-belajar.v1";
    private readonly IPenyimpanan _penyimpanan;

    public PenyimpananProgresRepository(IPenyimpanan penyimpanan)
    {
        _penyimpanan = penyimpanan ?? throw new ArgumentNullException(nameof(penyimpanan));
    }

    /// <summary>Memuat progres terakhir. Mengembalikan null jika pengguna belum menyelesaikan level.</summary>
    public HasilBelajar? Muat()
    {
        var json = _penyimpanan.Muat(KunciProgres);
        if (string.IsNullOrWhiteSpace(json))
            return null;

        try
        {
            var data = JsonSerializer.Deserialize<HasilBelajarData>(json);
            if (data is null)
                throw new JsonException("Data hasil belajar kosong.");

            return new HasilBelajar(data.Skor, data.LevelSelesai, data.Tanggal);
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException)
        {
            throw new PenyimpananProgresException("Data progres AljaLearn tidak memiliki format yang valid.", ex);
        }
    }

    /// <summary>Menyimpan skor, daftar level selesai, dan tanggal pengerjaan terakhir.</summary>
    public void Simpan(HasilBelajar hasilBelajar)
    {
        ArgumentNullException.ThrowIfNull(hasilBelajar);

        var data = new HasilBelajarData
        {
            Skor = hasilBelajar.Skor,
            LevelSelesai = hasilBelajar.LevelSelesai.ToList(),
            Tanggal = hasilBelajar.Tanggal
        };

        _penyimpanan.Simpan(KunciProgres, JsonSerializer.Serialize(data));
    }
}
