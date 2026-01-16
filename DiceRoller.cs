using System;
using System.Collections.Generic;
using System.Text;

namespace DiceSimulator
{
    class DiceRoller
    {
        // Simulates rolling two 6-sided dice numberOfRolls times.
        public int[] RollDice(int numberOfRolls)
        {
            Random random = new Random();

            // Returns an array where the index represents the sum (2–12)
            int[] results = new int[13];

            // The value at each index is how many times that sum occurred.
            for (int i = 0; i < numberOfRolls; i++)
            {
                int die1 = random.Next(1, 7);
                int die2 = random.Next(1, 7);
                results[die1 + die2]++;
            }

            return results;
        }
    }
}

