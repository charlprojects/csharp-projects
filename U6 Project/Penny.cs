using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace U6_Project
{
    internal class Penny : Coin
    {
        public override decimal Value // Penny value
        {
            get { return 0.01m; }
        }
        public Penny(int count) : base(count)
        {
            this.Count = count;
        }
        public override decimal GetValue() // Calculate total value of pennies
        {
            return Count * Value;
        }
    }
}
