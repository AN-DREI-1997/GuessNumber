using System;
using System.Collections.Generic;
using System.Text;

namespace GuessNumber.Domain
{
    public interface IComparator
    {
        /// <returns>"EQUAL" | "Больше" | "Меньше" | иная подсказка</returns>
        string Compare(int guess, int secret);
    }
}
