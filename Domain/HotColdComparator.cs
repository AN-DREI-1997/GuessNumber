using System;
using System.Collections.Generic;
using System.Text;

namespace GuessNumber.Domain
{
    public sealed class HotColdComparator : IComparator
    {
        public string Compare(int guess, int secret)
        {
            int diff = Math.Abs(guess - secret);
            if (diff == 0) return "EQUAL";
            string dir = guess < secret ? "Больше" : "Меньше";
            string heat = diff <= 5 ? "горячо" : "холодно";
            return $"{dir} ({heat})";
        }
    }
}
