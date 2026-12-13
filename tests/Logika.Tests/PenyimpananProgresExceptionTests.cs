using Logika;

namespace Logika.Tests;

public class PenyimpananProgresExceptionTests
{
    [Fact]
    public void KonstruktorDenganInnerException_MempertahankanPenyebabAsli()
    {
        var penyebab = new IOException("akses disk gagal");
        var exception = new PenyimpananProgresException("Progres gagal disimpan.", penyebab);

        Assert.Equal("Progres gagal disimpan.", exception.Message);
        Assert.Same(penyebab, exception.InnerException);
    }
}
