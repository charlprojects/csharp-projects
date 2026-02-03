using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace U6_Project
{
    internal class Dime : Coin
    {
        public override decimal Value // Dime value
        {
            get { return 0.10m; }
        }
        public Dime(int count) : base(count)
        {
            this.Count = count;
        }
        public override decimal GetValue() // Calculate total value of dimes
        {
            return Count * Value;
        }
    }
    }
