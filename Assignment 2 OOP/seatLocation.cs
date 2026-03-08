using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_2_OOP
{
    internal struct seatLocation
    {
        public char row;
        public int number;
        public seatLocation(char row, int number)
        {
            this.row = row;
            this.number = number;
        }
        public override string ToString()
        {
            return $"{row}-{number}";
        }
    }
}
