namespace Logika;

/// <summary>Skor dan progres belajar pengguna.</summary>
public class HasilBelajar
{
    private double _skor;
    private int _level;
    private DateTime _tanggal;

    public double Skor
    {
        get => _skor;
        private set
        {
            if (double.IsNaN(value) || value < 0 || value > 100)
                throw new ArgumentException("Skor harus di antara 0 dan 100.", nameof(Skor));
            _skor = value;
        }
    }

    public int Level
    {
        get => _level;
        private set
        {
            if (value < 1)
                throw new ArgumentException("Level minimal 1.", nameof(Level));
            _level = value;
        }
    }

    public DateTime Tanggal
    {
        get => _tanggal;
        private set => _tanggal = value;
    }

    public HasilBelajar(double skor, int level, DateTime tanggal)
    {
        Skor = skor;
        Level = level;
        Tanggal = tanggal;
    }
}
