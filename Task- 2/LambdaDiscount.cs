// LambdaDiscount.cs
public delegate double DiscountStrategy(double price);

public class LambdaDiscount
{
    public static double Apply30PercentDiscount(double price)
    {
        // Lambda expression for 30% off
        DiscountStrategy thirtyPercent = p => p - (p * 0.30);
        return thirtyPercent(price);
    }
}
