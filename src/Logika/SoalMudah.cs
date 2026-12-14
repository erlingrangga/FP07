
namespace Logika;

/// <summary>Soal tingkat mudah.</summary>
public class SoalMudah : Soal
{
    public SoalMudah(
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
        return $"Pembahasan sederhana: {Pembahasan}";
    }

    public override string TampilkanTingkatKesulitan()
    {
        return "Mudah";
    }
}
