using System;
using System.Collections.Generic;
using System.Linq;

class Booking
{
    public string CustomerName { get; set; }
    public string Destination { get; set; }
    public double Price { get; set; }
    public int DurationInDay { get; set; }
    public bool IsInternational { get; set; }
}

class Program
{
    static void Main()
    {
        List<Booking> bookings = new List<Booking>()
        {
            new Booking { CustomerName="Ramesh", Destination="Kathmandu", Price=12000, DurationInDay=4, IsInternational=false },
            new Booking { CustomerName="Priya", Destination="Singapore", Price=50000, DurationInDay=5, IsInternational=true },
            new Booking { CustomerName="Anil", Destination="Lumbini", Price=10000, DurationInDay=2, IsInternational=false },
            new Booking { CustomerName="Nisha", Destination="Maldives", Price=60000, DurationInDay=6, IsInternational=true }

        };

        var result =
            bookings
                .Where(b => b.Price > 10000 && b.DurationInDay > 4)
                .Select(b => new
                {
                    b.CustomerName,
                    b.Destination,
                    Category = b.IsInternational ? "International" : "Domestic",
                    b.Price
                })
                .OrderBy(b => b.Category == "International")
                .ThenBy(b => b.Price);

        foreach (var item in result)
        {
            Console.WriteLine(
                $"Name: {item.CustomerName}, " +
                $"Destination: {item.Destination}, " +
                $"Category: {item.Category}, " +
                $"Price: Rs. {item.Price}");
        }
    }
}