using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace U6_Project
{
    internal abstract class Coin
    {
        public abstract decimal Value { get; } // Added abstract property for coin value
        public int Count { get; set; } // Property to hold the count of coins

        protected Coin(int count) // Constructor to initialize the count; only derived classes can call this
        {
            this.Count = count;

            while(true)
            {
                if (count < 0)
                {
                    Console.WriteLine("Count cannot be negative. Please enter a valid count:");
                    Console.ReadLine();
                    continue;
                }
                break;
            }
        }

        public abstract decimal GetValue(); // Abstract method to calculate total value of the coins
    }
}
