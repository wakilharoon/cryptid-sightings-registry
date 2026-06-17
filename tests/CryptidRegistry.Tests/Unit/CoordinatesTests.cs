using CryptidRegistry.Domain.Common;

namespace CryptidRegistry.Tests.Unit;

public class CoordinatesTests
{
    [Fact]
    public void Constructor_WithValidCoordinates_CreatesInstance()
    {
        var coordinates = new Coordinates(51.5, -0.12);

        Assert.Equal(51.5, coordinates.Latitude);
        Assert.Equal(-0.12, coordinates.Longitude);
    }

    [Theory]
    [InlineData(-91)]
    [InlineData(91)]
    [InlineData(200)]
    public void Constructor_WithLatitudeOutOfRange_Throws(double invalidLatitude)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Coordinates(invalidLatitude, 0));
    }

    [Theory]
    [InlineData(-181)]
    [InlineData(181)]
    [InlineData(360)]
    public void Constructor_WithLongitudeOutOfRange_Throws(double invalidLongitude)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Coordinates(0, invalidLongitude));
    }

    [Fact]
    public void Equality_TwoCoordinatesWithSameValues_AreEqual()
    {
        var a = new Coordinates(40.0, 40.0);
        var b = new Coordinates(40.0, 40.0);

        Assert.Equal(a, b);
    }
}