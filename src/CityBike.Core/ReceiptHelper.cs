using System.Globalization;

namespace CityBike.Core;

public class ReceiptHelper
{
    public string Make(string? n, int s, int b, int t, string? e, bool x)
    {
        string r = "";
        if (n != null)
        {
            if (n.Length > 0)
            {
                r = r + "Hej " + n + "!\n";
            }
            else
            {
                r = r + "Hej!\n";
            }
        }
        else
        {
            r = r + "Hej!\n";
        }
        r = r + "Kvitto för cykel " + b + "\n";
        int m = s / 60;
        if (s % 60 != 0)
        {
            m = m + 1;
        }
        decimal p = 10 + m * 2.5m;
        if (p > 250)
        {
            p = 250;
        }
        r = r + "Tid: " + m + " påbörjade minuter\n";
        r = r + "Pris före rabatt: " + p.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',') + " kr\n";
        decimal d = 0;
        if (t == 1)
        {
            d = p * 0.1m;
        }
        else if (t == 2)
        {
            d = p * 0.2m;
        }
        else if (t == 3)
        {
            d = p * 0.5m;
        }
        if (d > 0)
        {
            r = r + "Rabatt: " + d.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',') + " kr\n";
        }
        decimal f = p - d;
        r = r + "Att betala: " + f.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',') + " kr\n";
        if (x)
        {
            if (e != null && e.Contains("@"))
            {
                r = r + "Skickas till " + e + "\n";
            }
            else
            {
                r = r + "Ingen giltig e-postadress, kvittot skickas inte\n";
            }
        }
        return r;
    }
}
