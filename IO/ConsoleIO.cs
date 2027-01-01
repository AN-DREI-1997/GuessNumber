using System;
using System.Collections.Generic;
using System.Text;

namespace GuessNumber.IO
{
    public sealed class ConsoleIO : IReader, IWriter
    {
        public int ReadGuess()
        {
            while (true)
            {
                Console.Write("Ваше число: ");
                if (int.TryParse(Console.ReadLine(), out int v)) return v;
                Console.WriteLine("Введите целое число.");
            }
        }
        public void Show(string message) => Console.WriteLine(message);
    }
}
