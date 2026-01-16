using System;

namespace DiceSimulator
{
    class Program
    {
        static void Main(string[] args)
        {
            // Welcome and get user input
            Console.WriteLine("Welcome to the dice throwing simulator!");
            Console.Write("How many dice rolls would you like to simulate? ");

            int rolls = int.Parse(Console.ReadLine());

            // Create DiceRoller object
            DiceRoller diceRoller = new DiceRoller();

            // Get results array from second class
            int[] results = diceRoller.RollDice(rolls);

            // Output header
            Console.WriteLine("\nDICE ROLLING SIMULATION RESULTS");
            Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
            Console.WriteLine($"Total number of rolls = {rolls}.\n");

            // Print histogram for sums 2 through 12
            for (int i = 2; i <= 12; i++)
            {
                int percentage = (int)Math.Round(results[i] * 100.0 / rolls);
                Console.Write($"{i}: ");

                for (int j = 0; j < percentage; j++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();
            }

            Console.WriteLine("\nThank you for using the dice throwing simulator. Goodbye!");
        }
    }
}
