namespace Aplikasi.Services;

/// <summary>Struktur satu butir soal yang dibaca dari BankSoal.json.</summary>
public sealed class SoalData
{
    public int Id { get; init; }
    public string TingkatKesulitan { get; init; } = string.Empty;
    public string Topik { get; init; } = string.Empty;
    public string Pertanyaan { get; init; } = string.Empty;
    public List<string> PilihanJawaban { get; init; } = new();
    public string JawabanBenar { get; init; } = string.Empty;
    public string Pembahasan { get; init; } = string.Empty;
    public string Sumber { get; init; } = string.Empty;
    public string StatusValidasi { get; init; } = string.Empty;
}
