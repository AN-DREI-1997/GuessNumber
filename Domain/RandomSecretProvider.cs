using System;
using System.Collections.Generic;
using System.Text;

namespace GuessNumber.Domain
{
    public sealed class RandomSecretProvider : ISecretProvider
    {
        private readonly Random _rng;
        public RandomSecretProvider(Random? rng = null) => _rng = rng ?? new Random();
        public int GetSecret(int low, int high) => _rng.Next(low, high + 1);
    }
}
