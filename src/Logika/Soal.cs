namespace Logika;

/// <summary>Kelas induk semua soal; data hanya diubah lewat properti yang memvalidasi.</summary>
public abstract class Soal
{
    private readonly int _id;
    private readonly List<string> _pilihan;
    private string _pertanyaan = string.Empty;
    private string _jawabanBenar = string.Empty;
    private string _pembahasan = string.Empty;

    // Belum ada aturan Id di proposal; tinjau ulang bila jadi kunci simpan atau harus unik.
    public int Id => _id;

    public string Pertanyaan
    {
        get => _pertanyaan;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Pertanyaan tidak boleh kosong.", nameof(Pertanyaan));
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
                throw new ArgumentException("Jawaban benar tidak boleh kosong.", nameof(JawabanBenar));

            var ditemukan = false;
            foreach (var pilihan in _pilihan)
            {
                if (SamaPersis(pilihan, value))
                {
                    ditemukan = true;
                    break;
                }
            }

            if (!ditemukan)
                throw new ArgumentException("Jawaban benar harus ada di daftar pilihan.", nameof(JawabanBenar));

            _jawabanBenar = value;
        }
    }

    public string Pembahasan
    {
        get => _pembahasan;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Pembahasan tidak boleh kosong.", nameof(Pembahasan));
            _pembahasan = value;
        }
    }

    protected Soal(int id, string pertanyaan, List<string> pilihan, string jawabanBenar, string pembahasan)
    {
        _id = id;

        if (pilihan is null)
            throw new ArgumentException("Pilihan tidak boleh null.", nameof(pilihan));
        if (pilihan.Count < 2)
            throw new ArgumentException("Pilihan minimal berisi 2 jawaban.", nameof(pilihan));

        _pilihan = new List<string>(pilihan);
        JawabanBenar = jawabanBenar;
        Pertanyaan = pertanyaan;
        Pembahasan = pembahasan;
    }

    public bool CekJawaban(string jawaban) => SamaPersis(_jawabanBenar, jawaban);

    public abstract string TampilkanPenjelasan();

    // Keputusan kelompok: persis sama, case-sensitive Ordinal, tanpa Trim (x beda dengan X).
    private static bool SamaPersis(string a, string b) => string.Equals(a, b, StringComparison.Ordinal);
}
