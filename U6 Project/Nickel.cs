using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace U6_Project
{
    internal class Nickel : Coin
    {
        public override decimal Value // Nickel value
        {
            get { return 0.05m;}
        }
        public Nickel(int count) : base(count)
        {
            this.Count = count;
        }
        public override decimal GetValue() // Calculate total value of nickels
        {
            return Count * Value;
        }
    }
    }
