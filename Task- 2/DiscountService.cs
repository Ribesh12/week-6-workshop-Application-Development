// DiscountService.cs
public delegate double DiscountStrategy(double price);

public class DiscountService
{
    public static double FestivalDiscount(double price)
    {
        return price - (price * 0.20); // 20% off
    }

    public static double SeasonalDiscount(double price)
    {
        return price - (price * 0.10); // 10% off
    }

    public static double NoDiscount(double price)
    {
        return price; // No discount
    }
}
