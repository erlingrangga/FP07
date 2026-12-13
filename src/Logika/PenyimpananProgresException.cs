namespace Logika;

/// <summary>Exception khusus ketika progres tidak dapat dibaca atau disimpan.</summary>
public class PenyimpananProgresException : Exception
{
    public PenyimpananProgresException(string pesan)
        : base(pesan)
    {
    }

    public PenyimpananProgresException(string pesan, Exception innerException)
        : base(pesan, innerException)
    {
    }
}
