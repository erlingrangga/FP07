
using Logika;

namespace Aplikasi.Services;

/// <summary>
/// Menghubungkan bank soal, proses latihan, dan penyimpanan progres.
/// </summary>
public sealed class PengelolaLatihan
{
    private readonly BankSoal _bankSoal;
    private readonly PenyimpananProgresRepository _repository;

    private Latihan? _latihanAktif;
    private int _levelAktif;

    public PengelolaLatihan(
        BankSoal bankSoal,
        PenyimpananProgresRepository repository)
    {
        _bankSoal = bankSoal
            ?? throw new ArgumentNullException(nameof(bankSoal));

        _repository = repository
            ?? throw new ArgumentNullException(nameof(repository));
    }

    public Latihan? LatihanAktif => _latihanAktif;

    public HasilBelajar? Progres => _repository.Muat();

    /// <summary>Memulai latihan berdasarkan tingkat kesulitan.</summary>
    public Latihan Mulai(string tingkatKesulitan)
    {
        if (_latihanAktif is not null && !_latihanAktif.Selesai)
            throw new InvalidOperationException(
                "Selesaikan latihan yang sedang berlangsung terlebih dahulu.");

        var (namaLevel, nomorLevel) = tingkatKesulitan.Trim().ToLowerInvariant() switch
        {
            "easy" or "mudah" => ("Mudah", 1),
            "medium" or "sedang" => ("Sedang", 2),
            "hard" or "sulit" => ("Sulit", 3),
            _ => throw new ArgumentException(
                "Tingkat kesulitan harus Easy, Medium, atau Hard.",
                nameof(tingkatKesulitan))
        };

        var daftarSoal = _bankSoal.BuatSoal(namaLevel);

        _latihanAktif = new Latihan(daftarSoal);
        _levelAktif = nomorLevel;

        return _latihanAktif;
    }

    /// <summary>Memeriksa jawaban pengguna.</summary>
    public bool Jawab(string jawaban)
    {
        PastikanLatihanAktif();
        return _latihanAktif!.Jawab(jawaban);
    }

    /// <summary>Berpindah soal dan menyimpan progres jika latihan selesai.</summary>
    public void Lanjutkan()
    {
        PastikanLatihanAktif();

        _latihanAktif!.Lanjutkan();

        if (_latihanAktif.Selesai)
            SimpanProgres();
    }

    private void SimpanProgres()
    {
        var hasilSebelumnya = _repository.Muat();

        var hasilBaru = hasilSebelumnya is null
            ? new HasilBelajar(
                _latihanAktif!.Skor,
                _levelAktif,
                DateTime.Now)
            : hasilSebelumnya.Perbarui(
                _latihanAktif!.Skor,
                _levelAktif,
                DateTime.Now);

        _repository.Simpan(hasilBaru);
    }

    private void PastikanLatihanAktif()
    {
        if (_latihanAktif is null)
            throw new InvalidOperationException(
                "Belum ada latihan yang dimulai.");
    }
}
