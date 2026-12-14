
namespace Logika;

/// <summary>
/// Kelas induk abstrak untuk seluruh jenis soal AljaLearn.
/// </summary>
public abstract class Soal
{
    private readonly int _id;
    private readonly List<string> _pilihan;
    private string _pertanyaan = string.Empty;
    private string _jawabanBenar = string.Empty;
    private string _pembahasan = string.Empty;

    public int Id => _id;

    public string Pertanyaan
    {
        get => _pertanyaan;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(
                    "Pertanyaan tidak boleh kosong.", nameof(Pertanyaan));

            _pertanyaan = value;
        }
    }

    public IReadOnlyList<string> Pilihan => _pilihan.AsReadOnly();

    public string JawabanBenar
    {
        get => _jawabanBenar;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(
                    "Jawaban benar tidak boleh kosong.", nameof(JawabanBenar));

            if (!_pilihan.Contains(value, StringComparer.Ordinal))
                throw new ArgumentException(
                    "Jawaban benar harus ada di daftar pilihan.", nameof(JawabanBenar));

            _jawabanBenar = value;
        }
    }

    public string Pembahasan
    {
        get => _pembahasan;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(
                    "Pembahasan tidak boleh kosong.", nameof(Pembahasan));

            _pembahasan = value;
        }
    }

    protected Soal(
        int id,
        string pertanyaan,
        List<string> pilihan,
        string jawabanBenar,
        string pembahasan)
    {
        ArgumentNullException.ThrowIfNull(pilihan);

        if (pilihan.Count < 2)
            throw new ArgumentException(
                "Pilihan minimal berisi 2 jawaban.", nameof(pilihan));

        if (pilihan.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException(
                "Pilihan jawaban tidak boleh kosong.", nameof(pilihan));

        if (pilihan.Distinct(StringComparer.Ordinal).Count() != pilihan.Count)
            throw new ArgumentException(
                "Pilihan jawaban tidak boleh duplikat.", nameof(pilihan));

        _id = id;
        _pilihan = new List<string>(pilihan);

        Pertanyaan = pertanyaan;
        JawabanBenar = jawabanBenar;
        Pembahasan = pembahasan;
    }

    /// <summary>Memeriksa apakah jawaban pengguna benar.</summary>
    public bool CekJawaban(string jawaban)
    {
        return string.Equals(
            _jawabanBenar, jawaban, StringComparison.Ordinal);
    }

    /// <summary>Menampilkan pembahasan soal.</summary>
    public abstract string TampilkanPenjelasan();

    /// <summary>Menampilkan tingkat kesulitan soal.</summary>
    public abstract string TampilkanTingkatKesulitan();

    /// <summary>Menampilkan identitas singkat soal.</summary>
    public override string ToString()
    {
        return $"Soal {Id}: {Pertanyaan}";
    }
}
