
namespace Logika;

/// <summary>Soal tingkat sulit.</summary>
public class SoalSulit : Soal
{
    public SoalSulit(
        int id,
        string pertanyaan,
        List<string> pilihan,
        string jawabanBenar,
        string pembahasan)
        : base(id, pertanyaan, pilihan, jawabanBenar, pembahasan)
    {
    }

    public override string TampilkanPenjelasan()
    {
        return $"Pembahasan mendalam: {Pembahasan}";
    }

    public override string TampilkanTingkatKesulitan()
    {
        return "Sulit";
    }
}
