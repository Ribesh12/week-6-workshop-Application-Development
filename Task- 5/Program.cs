using System;
using System.Collections.Generic;
using System.Linq;

class CashierSales
{
    public string CashierName { get; set; }
    public double Sales { get; set; }
}

class Applicant
{
    public string Name { get; set; }
    public int Age { get; set; }
}

class Music
{
    public string Title { get; set; }
    public int DurationSeconds { get; set; }
}

class Program
{
    static void Main()
    {
        // --- Aggregation Operators ---
        List<CashierSales> sales = new List<CashierSales>
        {
            new CashierSales { CashierName = "P", Sales = 5000 },
            new CashierSales { CashierName = "Q", Sales = 7000 },
            new CashierSales { CashierName = "R", Sales = 3000 }
        };

        int totalCashiers = sales.Count();
        double totalSales = sales.Sum(s => s.Sales);
        double highestSales = sales.Max(s => s.Sales);
        double lowestSales = sales.Min(s => s.Sales);
        double averageSales = sales.Average(s => s.Sales);

        Console.WriteLine("=== Aggregation Operators ===");
        Console.WriteLine($"Total Cashiers: {totalCashiers}");
        Console.WriteLine($"Total Sales: {totalSales}");
        Console.WriteLine($"Highest Sale: {highestSales}");
        Console.WriteLine($"Lowest Sale: {lowestSales}");
        Console.WriteLine($"Average Sale: {averageSales}");
        Console.WriteLine();

        // --- Quantifier Operators ---
        List<Applicant> applicants = new List<Applicant>
        {
            new Applicant { Name = "Krishna", Age = 17 },
            new Applicant { Name = "Gopal", Age = 20 },
            new Applicant { Name = "Rita", Age = 16 }
        };

        bool anyUnder18 = applicants.Any(a => a.Age < 18);
        bool allAbove16 = applicants.All(a => a.Age > 16);

        Console.WriteLine("=== Quantifier Operators ===");
        Console.WriteLine($"Any applicant under 18? {anyUnder18}");
        Console.WriteLine($"All applicants above 16? {allAbove16}");
        Console.WriteLine();

        // --- Element Operators with Hindi Songs ---
        List<Music> songs = new List<Music>
        {
             new Music { Title = "Shape of You", DurationSeconds = 263 },
             new Music { Title = "Blinding Lights", DurationSeconds = 200 },
             new Music { Title = "Bohemian Rhapsody", DurationSeconds = 354 }
        };

        var firstSong = songs.First();
        var lastSong = songs.Last();
        var firstAbove4Min = songs.First(s => s.DurationSeconds > 240);
        var safeSong = songs.FirstOrDefault(s => s.DurationSeconds > 600);

        Console.WriteLine("=== Element Operators ===");
        Console.WriteLine($"First song: {firstSong.Title}");
        Console.WriteLine($"Last song: {lastSong.Title}");
        Console.WriteLine($"First song above 4 minutes: {firstAbove4Min.Title}");
        Console.WriteLine($"First song above 10 minutes: {safeSong?.Title ?? "No song found"}");
    }
}