using CityBike.Core;
using Xunit;

namespace CityBike.Tests;

public class ReceiptHelperTests
{
    private readonly ReceiptHelper _helper = new();

    [Fact]
    public void Make_Normal_18Min()
    {
        string expected =
            "Hej Anna!\n" +
            "Kvitto för cykel 7\n" +
            "Tid: 18 påbörjade minuter\n" +
            "Pris före rabatt: 55,00 kr\n" +
            "Att betala: 55,00 kr\n" +
            "Skickas till anna@example.com\n";

        string actual = _helper.Make("Anna", 1080, 7, CustomerType.Regular, "anna@example.com", true);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Make_Start_61Sek()
    {
        string expected =
            "Hej Anna!\n" +
            "Kvitto för cykel 7\n" +
            "Tid: 2 påbörjade minuter\n" +
            "Pris före rabatt: 15,00 kr\n" +
            "Att betala: 15,00 kr\n" +
            "Skickas till anna@example.com\n";

        string actual = _helper.Make("Anna", 61, 7, CustomerType.Regular, "anna@example.com", true);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Make_Noll_Sekunder()
    {
        string expected =
            "Hej Anna!\n" +
            "Kvitto för cykel 7\n" +
            "Tid: 0 påbörjade minuter\n" +
            "Pris före rabatt: 10,00 kr\n" +
            "Att betala: 10,00 kr\n" +
            "Skickas till anna@example.com\n";

        string actual = _helper.Make("Anna", 0, 7, CustomerType.Regular, "anna@example.com", true);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Make_Tak_100Min()
    {
        string expected =
            "Hej Anna!\n" +
            "Kvitto för cykel 7\n" +
            "Tid: 100 påbörjade minuter\n" +
            "Pris före rabatt: 250,00 kr\n" +
            "Att betala: 250,00 kr\n" +
            "Skickas till anna@example.com\n";

        string actual = _helper.Make("Anna", 6000, 7, CustomerType.Regular, "anna@example.com", true);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Make_Student_10Procent()
    {
        string expected =
            "Hej Anna!\n" +
            "Kvitto för cykel 7\n" +
            "Tid: 18 påbörjade minuter\n" +
            "Pris före rabatt: 55,00 kr\n" +
            "Rabatt: 5,50 kr\n" +
            "Att betala: 49,50 kr\n" +
            "Skickas till anna@example.com\n";

        string actual = _helper.Make("Anna", 1080, 7, CustomerType.Student, "anna@example.com", true);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Make_Pensionar_20Procent()
    {
        string expected =
            "Hej Anna!\n" +
            "Kvitto för cykel 7\n" +
            "Tid: 18 påbörjade minuter\n" +
            "Pris före rabatt: 55,00 kr\n" +
            "Rabatt: 11,00 kr\n" +
            "Att betala: 44,00 kr\n" +
            "Skickas till anna@example.com\n";

        string actual = _helper.Make("Anna", 1080, 7, CustomerType.Pensioner, "anna@example.com", true);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Make_Personal_50Procent()
    {
        string expected =
            "Hej Anna!\n" +
            "Kvitto för cykel 7\n" +
            "Tid: 18 påbörjade minuter\n" +
            "Pris före rabatt: 55,00 kr\n" +
            "Rabatt: 27,50 kr\n" +
            "Att betala: 27,50 kr\n" +
            "Skickas till anna@example.com\n";

        string actual = _helper.Make("Anna", 1080, 7, CustomerType.Staff, "anna@example.com", true);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Make_Namn_Null()
    {
        string expected =
            "Hej!\n" +
            "Kvitto för cykel 7\n" +
            "Tid: 18 påbörjade minuter\n" +
            "Pris före rabatt: 55,00 kr\n" +
            "Att betala: 55,00 kr\n" +
            "Skickas till anna@example.com\n";

        string actual = _helper.Make(null, 1080, 7, CustomerType.Regular, "anna@example.com", true);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Make_Namn_Tomt()
    {
        string expected =
            "Hej!\n" +
            "Kvitto för cykel 7\n" +
            "Tid: 18 påbörjade minuter\n" +
            "Pris före rabatt: 55,00 kr\n" +
            "Att betala: 55,00 kr\n" +
            "Skickas till anna@example.com\n";

        string actual = _helper.Make("", 1080, 7, CustomerType.Regular, "anna@example.com", true);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Make_Epost_Inte_Begard()
    {
        string expected =
            "Hej Anna!\n" +
            "Kvitto för cykel 7\n" +
            "Tid: 18 påbörjade minuter\n" +
            "Pris före rabatt: 55,00 kr\n" +
            "Att betala: 55,00 kr\n";

        string actual = _helper.Make("Anna", 1080, 7, CustomerType.Regular, "anna@example.com", false);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Make_Epost_Ogiltig()
    {
        string expected =
            "Hej Anna!\n" +
            "Kvitto för cykel 7\n" +
            "Tid: 18 påbörjade minuter\n" +
            "Pris före rabatt: 55,00 kr\n" +
            "Att betala: 55,00 kr\n" +
            "Ingen giltig e-postadress, kvittot skickas inte\n";

        string actual = _helper.Make("Anna", 1080, 7, CustomerType.Regular, "anna.example.com", true);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Make_Epost_Null()
    {
        string expected =
            "Hej Anna!\n" +
            "Kvitto för cykel 7\n" +
            "Tid: 18 påbörjade minuter\n" +
            "Pris före rabatt: 55,00 kr\n" +
            "Att betala: 55,00 kr\n" +
            "Ingen giltig e-postadress, kvittot skickas inte\n";

        string actual = _helper.Make("Anna", 1080, 7, CustomerType.Regular, null, true);

        Assert.Equal(expected, actual);
    }
}