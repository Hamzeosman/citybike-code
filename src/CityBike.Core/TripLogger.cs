using System.Globalization;

namespace CityBike.Core;

public class TripLogger
{
    private const string UnknownCustomer = "okänd kund";

    public string LastMessage { get; private set; } = "";

    public string Describe(string? customerName, int seconds)
    {
        string name = string.IsNullOrWhiteSpace(customerName) ? UnknownCustomer : customerName.Trim();
        LastMessage = string.Format(CultureInfo.InvariantCulture, "{0} cyklade i {1} sekunder", name, seconds);
        return LastMessage;
    }

    public int ParseSeconds(string text)
    {
        return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int seconds)
            ? seconds
            : 0;
    }

    public void Fail()
    {
        throw new InvalidOperationException("Något gick fel");
    }
}