using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace U6_Project
{
    internal class Quarter : Coin
    {
        public override decimal Value // Quarter value
        {
            get { return 0.25m; }
        }
        public Quarter(int count) : base(count)
        {
            this.Count = count;
        }
        public override decimal GetValue() // Calculate total value of quarters
        {
            return Count * Value;
        }
    }
    }
