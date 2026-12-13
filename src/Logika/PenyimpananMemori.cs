namespace Logika;

/// <summary>
/// Implementasi IPenyimpanan yang hanya menyimpan data selama objek masih digunakan.
/// Cocok untuk pengujian tanpa membuat berkas.
/// </summary>
public class PenyimpananMemori : IPenyimpanan
{
    private readonly Dictionary<string, string> _data = new();

    public string? Muat(string kunci)
    {
        ValidasiKunci(kunci);
        return _data.TryGetValue(kunci, out var nilai) ? nilai : null;
    }

    public void Simpan(string kunci, string nilai)
    {
        ValidasiKunci(kunci);
        ArgumentNullException.ThrowIfNull(nilai);
        _data[kunci] = nilai;
    }

    private static void ValidasiKunci(string kunci)
    {
        if (string.IsNullOrWhiteSpace(kunci))
            throw new ArgumentException("Kunci penyimpanan tidak boleh kosong.", nameof(kunci));
    }
}
