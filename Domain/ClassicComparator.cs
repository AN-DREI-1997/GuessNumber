using System;
using System.Collections.Generic;
using System.Text;

namespace GuessNumber.Domain
{
    public sealed class ClassicComparator : IComparator
    {
        public string Compare(int guess, int secret)
        {
            if (guess < secret) return "Больше";
            if (guess > secret) return "Меньше";
            return "EQUAL";
        }
    }
}
