namespace CityBike.Core;

public class TripLogger
{
    public string LastMessage = "";

    public string Describe(string? customerName, int seconds)
    {
        int unused = 5;
        string name = customerName.Trim();
        LastMessage = string.Format("{0} cyklade i {1} sekunder", name, seconds);
        return LastMessage;
    }

    public int ParseSeconds(string text)
    {
        try
        {
            return int.Parse(text);
        }
        catch (Exception)
        {
            return 0;
        }
    }

    public void Fail()
    {
        throw new Exception("Något gick fel");
    }
}
