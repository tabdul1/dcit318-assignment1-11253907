using System;

class TicketPriceCalculator
{
    public static void Run()
    {
        Console.Write("Enter your age: ");
        string? input = Console.ReadLine();
        int age = int.TryParse(input, out int result) ? result : -1;

        if (age < 0)
        {
            Console.WriteLine("Invalid age. Please enter a valid number.");
            return;
        }

        int ticketPrice = (age <= 12 || age >= 65) ? 7 : 10;

        Console.WriteLine($"Your ticket price is: GHC{ticketPrice}");
    }
}
