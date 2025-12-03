// Program.cs
using System;

class Program
{
    static void Main(string[] args)
    {
        double price = 1000;

        // ---------------- Task 2.1 ----------------
        Console.WriteLine("=== Task 2.1: Calculator ===");
        Calculate add = new Calculate(Calculator.Add);
        Calculate sub = new Calculate(Calculator.Subtract);
        Console.WriteLine("Addition: " + add(10, 5));
        Console.WriteLine("Subtraction: " + sub(10, 5));

        // ---------------- Task 2.2 ----------------
        Console.WriteLine("\n=== Task 2.2: DiscountService ===");
        DiscountStrategy festival = new DiscountStrategy(DiscountService.FestivalDiscount);
        DiscountStrategy seasonal = new DiscountStrategy(DiscountService.SeasonalDiscount);
        DiscountStrategy noDisc = new DiscountStrategy(DiscountService.NoDiscount);

        Console.WriteLine("Festival Discount: " + festival(price));
        Console.WriteLine("Seasonal Discount: " + seasonal(price));
        Console.WriteLine("No Discount: " + noDisc(price));

        // ---------------- Task 2.3 ----------------
        Console.WriteLine("\n=== Task 2.3: Lambda Discount ===");
        Console.WriteLine("30% Lambda Discount: " + LambdaDiscount.Apply30PercentDiscount(price));
    }
}
