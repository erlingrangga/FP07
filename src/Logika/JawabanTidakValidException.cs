namespace Logika;

/// <summary>Exception yang digunakan ketika jawaban tidak tersedia pada pilihan soal.</summary>
public sealed class JawabanTidakValidException : Exception
{
    public JawabanTidakValidException(string pesan)
        : base(pesan)
    {
    }
}
