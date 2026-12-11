
using Logika;

namespace Logika.Tests;

public class HasilBelajarTests
{
    [Fact]
    public void Konstruktor_DenganDataValid_MembuatHasilBelajar()
    {
        // Arrange
        var tanggal = new DateTime(2026, 12, 8);

        // Act
        var hasil = new HasilBelajar(80, 2, tanggal);

        // Assert
        Assert.Equal(80, hasil.Skor);
        Assert.Equal(2, hasil.Level);
        Assert.Equal(tanggal, hasil.Tanggal);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void Konstruktor_DenganSkorDiLuarRentang_MelemparException(double skor)
    {
        Assert.Throws<ArgumentException>(
            () => new HasilBelajar(skor, 1, DateTime.Now)
        );
    }

    [Fact]
    public void Konstruktor_DenganSkorNaN_MelemparException()
    {
        Assert.Throws<ArgumentException>(
            () => new HasilBelajar(double.NaN, 1, DateTime.Now)
        );
    }

    [Fact]
    public void Konstruktor_DenganLevelKurangDariSatu_MelemparException()
    {
        Assert.Throws<ArgumentException>(
            () => new HasilBelajar(80, 0, DateTime.Now)
        );
    }

    [Fact]
    public void Konstruktor_DenganSkorSeratus_Diterima()
    {
        var hasil = new HasilBelajar(100, 3, DateTime.Now);

        Assert.Equal(100, hasil.Skor);
    }
}
