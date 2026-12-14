
using Logika;

namespace Aplikasi.Services;

/// <summary>
/// Menyiapkan latihan berdasarkan bank soal dan memberikan
/// IPenyimpanan serta IWaktu melalui constructor injection.
/// </summary>
public sealed class PengelolaLatihan
{
    private readonly BankSoal _bankSoal;
    private readonly IPenyimpanan _penyimpanan;
    private readonly IWaktu _waktu;

    private Latihan? _latihanAktif;

    public PengelolaLatihan(
        BankSoal bankSoal,
        IPenyimpanan penyimpanan,
        IWaktu waktu)
    {
        _bankSoal = bankSoal
            ?? throw new ArgumentNullException(nameof(bankSoal));

        _penyimpanan = penyimpanan
            ?? throw new ArgumentNullException(nameof(penyimpanan));

        _waktu = waktu
            ?? throw new ArgumentNullException(nameof(waktu));
    }

    public Latihan? LatihanAktif => _latihanAktif;

    public HasilBelajar? Progres => _penyimpanan.Muat();

    /// <summary>
    /// Memulai latihan berdasarkan tingkat kesulitan.
    /// </summary>
    public Latihan Mulai(string tingkatKesulitan)
    {
        if (string.IsNullOrWhiteSpace(tingkatKesulitan))
            throw new ArgumentException(
                "Tingkat kesulitan harus diisi.",
                nameof(tingkatKesulitan));

        if (_latihanAktif is not null && !_latihanAktif.Selesai)
            throw new InvalidOperationException(
                "Selesaikan latihan yang sedang berlangsung terlebih dahulu.");

        if (_latihanAktif is not null && !_latihanAktif.ProgresSudahDisimpan)
            throw new InvalidOperationException(
                "Simpan progres latihan sebelumnya terlebih dahulu.");

        var (namaLevel, nomorLevel) =
            tingkatKesulitan.Trim().ToLowerInvariant() switch
            {
                "easy" or "mudah" => ("Mudah", 1),
                "medium" or "sedang" => ("Sedang", 2),
                "hard" or "sulit" => ("Sulit", 3),

                _ => throw new ArgumentException(
                    "Tingkat kesulitan harus Mudah, Sedang, atau Sulit.",
                    nameof(tingkatKesulitan))
            };

        var daftarSoal = _bankSoal.BuatSoal(namaLevel);

        _latihanAktif = new Latihan(
            daftarSoal,
            _penyimpanan,
            nomorLevel,
            _waktu);

        return _latihanAktif;
    }

    public bool Jawab(string jawaban)
    {
        PastikanLatihanAktif();
        return _latihanAktif!.Jawab(jawaban);
    }

    public void Lanjutkan()
    {
        PastikanLatihanAktif();
        _latihanAktif!.Lanjutkan();
    }

    private void PastikanLatihanAktif()
    {
        if (_latihanAktif is null)
            throw new InvalidOperationException(
                "Belum ada latihan yang dimulai.");
    }
}
