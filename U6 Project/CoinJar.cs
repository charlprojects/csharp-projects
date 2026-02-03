using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace U6_Project
{
    internal class CoinJar
    {
        List<Coin> coins = new List<Coin>(); // List to hold coins in the jar

        public CoinJar()
        {
        }
        public void AddCoin(Coin coin) // Add a coin to the jar
        {
            coins.Add(coin);
        }

        public decimal GetTotalValue() // Calculate total value of all coins in the jar
        {
            decimal total = 0;
            foreach (var coin in coins)
            {
                total += coin.GetValue();
            }
            return total;
        }
    }
}
