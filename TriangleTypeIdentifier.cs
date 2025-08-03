using System;

public class TriangleTypeIdentifier
{
    public static void Run()
    {
        Console.WriteLine("=== Triangle Type Identifier ===");

        Console.Write("Enter length of side 1: ");
        double side1 = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Enter length of side 2: ");
        double side2 = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Enter length of side 3: ");
        double side3 = double.Parse(Console.ReadLine() ?? "0");

        string result = IdentifyTriangleType(side1, side2, side3);
        Console.WriteLine($"The triangle is: {result}");
    }

    private static string IdentifyTriangleType(double a, double b, double c)
    {
        if (a <= 0 || b <= 0 || c <= 0)
            return "Invalid: sides must be greater than zero.";

        if (a + b <= c || a + c <= b || b + c <= a)
            return "Invalid: sides do not form a triangle.";

        if (a == b && b == c)
            return "Equilateral";
        else if (a == b || a == c || b == c)
            return "Isosceles";
        else
            return "Scalene";
    }
}
