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

    [Fact]
    public void Describe_NullName_UsesUnknownCustomer()
    {
        string message = _logger.Describe(null, 61);

        Assert.Equal("okänd kund cyklade i 61 sekunder", message);
    }

    [Fact]
    public void Describe_NameWithSpaces_TrimsName()
    {
        string message = _logger.Describe("  Anna  ", 1080);

        Assert.Equal("Anna cyklade i 1080 sekunder", message);
        Assert.Equal(message, _logger.LastMessage);
    }
}