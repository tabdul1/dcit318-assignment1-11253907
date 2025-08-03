using System;

class GradeCalculatorRun
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("=== Assignment 1 Menu ===");
            Console.WriteLine("1. Grade Calculator");
            Console.WriteLine("2. Ticket Price Calculator");
            Console.WriteLine("3. Triangle Type Identifier");
            Console.WriteLine("4. Exit");
            Console.Write("Enter your choice (1-4): ");
            string? choice = Console.ReadLine();

            Console.WriteLine(); // Empty line for spacing

            switch (choice)
            {
                case "1":
                    GradeCalculator.Run();
                    break;
                case "2":
                    TicketPriceCalculator.Run();
                    break;
                case "3":
                    TriangleTypeIdentifier.Run();
                    break;
                case "4":
                    Console.WriteLine("Exiting program...");
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please enter 1, 2, 3, or 4.");
                    break;
            }

            Console.WriteLine(); // Another empty line before showing the menu again
        }
    }
}
