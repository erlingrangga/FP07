namespace Logika;

/// <summary>
/// Abstraksi untuk menyimpan dan memuat nilai progres.
/// Logika hanya mengenal interface ini sehingga tidak bergantung pada berkas atau antarmuka aplikasi.
/// </summary>
public interface IPenyimpanan
{
    /// <summary>Mengambil nilai berdasarkan kunci. Mengembalikan null bila kunci belum tersimpan.</summary>
    string? Muat(string kunci);

    /// <summary>Menyimpan nilai berdasarkan kunci.</summary>
    void Simpan(string kunci, string nilai);
}
