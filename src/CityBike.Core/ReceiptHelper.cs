using System.Globalization;

namespace CityBike.Core;

public class ReceiptHelper
{
    private const int SecondsPerMinute = 60;
    private const decimal StudentDiscountRate = 0.1m;
    private const decimal PensionerDiscountRate = 0.2m;
    private const decimal StaffDiscountRate = 0.5m;

    public string Make(string? customerName, int seconds, int bikeId, int customerType, string? email, bool sendEmail)
    {
        string receipt = Greeting(customerName);
        receipt = receipt + "Kvitto för cykel " + bikeId + "\n";
        int startedMinutes = StartedMinutes(seconds);
        decimal price = 10 + startedMinutes * 2.5m;
        if (price > 250)
        {
            price = 250;
        }
        receipt = receipt + "Tid: " + startedMinutes + " påbörjade minuter\n";
        receipt = receipt + "Pris före rabatt: " + price.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',') + " kr\n";
        decimal discount = Discount(price, customerType);
        if (discount > 0)
        {
            receipt = receipt + "Rabatt: " + discount.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',') + " kr\n";
        }
        decimal amountToPay = price - discount;
        receipt = receipt + "Att betala: " + amountToPay.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',') + " kr\n";
        if (sendEmail)
        {
            receipt = receipt + EmailLine(email);
        }
        return receipt;
    }

    private static string Greeting(string? customerName)
    {
        if (string.IsNullOrEmpty(customerName))
        {
            return "Hej!\n";
        }
        return "Hej " + customerName + "!\n";
    }

    private static int StartedMinutes(int seconds)
    {
        int startedMinutes = seconds / SecondsPerMinute;
        if (seconds % SecondsPerMinute != 0)
        {
            startedMinutes = startedMinutes + 1;
        }
        return startedMinutes;
    }

    private static decimal Discount(decimal price, int customerType)
    {
        if (customerType == 1)
        {
            return price * StudentDiscountRate;
        }
        if (customerType == 2)
        {
            return price * PensionerDiscountRate;
        }
        if (customerType == 3)
        {
            return price * StaffDiscountRate;
        }
        return 0;
    }

    private static string EmailLine(string? email)
    {
        if (email != null && email.Contains("@"))
        {
            return "Skickas till " + email + "\n";
        }
        return "Ingen giltig e-postadress, kvittot skickas inte\n";
    }
}