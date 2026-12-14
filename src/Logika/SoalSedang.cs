
namespace Logika;

/// <summary>Soal tingkat sedang.</summary>
public class SoalSedang : Soal
{
    public SoalSedang(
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
        return $"Pembahasan bertahap: {Pembahasan}";
    }

    public override string TampilkanTingkatKesulitan()
    {
        return "Sedang";
    }
}
