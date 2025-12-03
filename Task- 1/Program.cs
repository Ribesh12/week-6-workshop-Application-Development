using System;

public class Rectangle
{
    private double length;
    private double breadth;

    public double Length
    {
        get => length;
        set => length = value;
    }

    public double Breadth
    {
        get => breadth;
        set => breadth = value;
    }

    public double GetArea() => length * breadth;

    public double GetPerimeter() => 2 * (length + breadth);

    public string ShowDetails() => $"Length: {length}, Breadth: {breadth}";
}

public class Program
{
    public static void Main()
    {
        // Create rectangle object
        Rectangle r = new Rectangle();
        r.Length = 25;
        r.Breadth = 30;

        Console.WriteLine("Area: " + r.GetArea());
        Console.WriteLine("Perimeter: " + r.GetPerimeter());
        Console.WriteLine(r.ShowDetails());
    }
}