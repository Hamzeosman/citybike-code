using CityBike.Core;
using Xunit;

namespace CityBike.Tests;

public class TripLoggerTests
{
    private readonly TripLogger _logger = new();

    [Fact]
    public void Fail_Always_ThrowsInvalidOperationException()
    {
        Assert.Throws<InvalidOperationException>(() => _logger.Fail());
    }
}