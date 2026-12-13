using System.Text.Json;
using Logika;

namespace Aplikasi.Services;

/// <summary>Membaca, memvalidasi, dan membuat objek soal dari BankSoal.json.</summary>
public sealed class BankSoal
{
    private readonly List<SoalData> _daftarSoal;

    public IReadOnlyList<SoalData> DaftarSoal => _daftarSoal.AsReadOnly();

    private BankSoal(List<SoalData> daftarSoal)
    {
        _daftarSoal = daftarSoal;
    }

    /// <summary>Membaca bank soal dari lokasi yang diberikan atau Content/BankSoal.json.</summary>
    public static BankSoal Muat(string? jalur = null)
    {
        jalur ??= Path.Combine(AppContext.BaseDirectory, "Content", "BankSoal.json");
        if (!File.Exists(jalur))
            throw new FileNotFoundException("BankSoal.json tidak ditemukan.", jalur);

        try
        {
            var json = File.ReadAllText(jalur);
            var daftar = JsonSerializer.Deserialize<List<SoalData>>(json, OpsiJson);
            if (daftar is null)
                throw new JsonException("Isi bank soal kosong.");

            Validasi(daftar);
            return new BankSoal(daftar.OrderBy(soal => soal.Id).ToList());
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException("BankSoal.json tidak memiliki format yang valid.", ex);
        }
    }

    /// <summary>Mengambil seluruh soal pada level yang diminta sebagai objek Logika.Soal.</summary>
    public List<Soal> BuatSoal(string tingkatKesulitan)
    {
        if (string.IsNullOrWhiteSpace(tingkatKesulitan))
            throw new ArgumentException("Tingkat kesulitan harus diisi.", nameof(tingkatKesulitan));

        var cocok = _daftarSoal
            .Where(soal => string.Equals(soal.TingkatKesulitan, tingkatKesulitan, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (cocok.Count == 0)
            throw new ArgumentException("Tingkat kesulitan tidak dikenal atau belum memiliki soal.", nameof(tingkatKesulitan));

        return cocok.Select(soal => soal.TingkatKesulitan.ToLowerInvariant() switch
        {
            "mudah" => (Soal)new SoalMudah(soal.Id, soal.Pertanyaan, soal.PilihanJawaban, soal.JawabanBenar, soal.Pembahasan),
            "sedang" => new SoalSedang(soal.Id, soal.Pertanyaan, soal.PilihanJawaban, soal.JawabanBenar, soal.Pembahasan),
            "sulit" => new SoalSulit(soal.Id, soal.Pertanyaan, soal.PilihanJawaban, soal.JawabanBenar, soal.Pembahasan),
            _ => throw new InvalidDataException($"Level soal dengan ID {soal.Id} tidak dikenal.")
        }).ToList();
    }

    private static void Validasi(IReadOnlyCollection<SoalData> daftar)
    {
        if (daftar.Count < 30)
            throw new InvalidDataException("Bank soal harus berisi minimal 30 butir.");

        if (daftar.Select(soal => soal.Id).Distinct().Count() != daftar.Count || daftar.Any(soal => soal.Id < 1))
            throw new InvalidDataException("Setiap soal harus memiliki ID positif dan unik.");

        foreach (var level in new[] { "Mudah", "Sedang", "Sulit" })
        {
            if (daftar.Count(soal => string.Equals(soal.TingkatKesulitan, level, StringComparison.OrdinalIgnoreCase)) == 0)
                throw new InvalidDataException($"Bank soal belum memiliki soal tingkat {level}.");
        }

        foreach (var soal in daftar)
        {
            if (string.IsNullOrWhiteSpace(soal.TingkatKesulitan) ||
                string.IsNullOrWhiteSpace(soal.Topik) ||
                string.IsNullOrWhiteSpace(soal.Pertanyaan) ||
                string.IsNullOrWhiteSpace(soal.Pembahasan) ||
                string.IsNullOrWhiteSpace(soal.Sumber))
                throw new InvalidDataException($"Soal dengan ID {soal.Id} memiliki bagian wajib yang kosong.");

            if (soal.PilihanJawaban is null || soal.PilihanJawaban.Count != 4 ||
                soal.PilihanJawaban.Any(string.IsNullOrWhiteSpace) ||
                soal.PilihanJawaban.Distinct(StringComparer.Ordinal).Count() != 4)
                throw new InvalidDataException($"Soal dengan ID {soal.Id} harus memiliki empat pilihan jawaban yang berbeda.");

            if (!soal.PilihanJawaban.Contains(soal.JawabanBenar, StringComparer.Ordinal))
                throw new InvalidDataException($"Kunci jawaban soal ID {soal.Id} tidak ada di pilihan jawaban.");

            if (soal.TingkatKesulitan is not "Mudah" and not "Sedang" and not "Sulit")
                throw new InvalidDataException($"Tingkat kesulitan soal ID {soal.Id} harus Mudah, Sedang, atau Sulit.");
        }
    }

    private static readonly JsonSerializerOptions OpsiJson = new()
    {
        PropertyNameCaseInsensitive = true
    };
}
