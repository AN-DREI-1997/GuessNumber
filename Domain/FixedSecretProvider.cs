using System;
using System.Collections.Generic;
using System.Text;

namespace GuessNumber.Domain
{
    public sealed class FixedSecretProvider : ISecretProvider
    {
        private readonly int _value;
        public FixedSecretProvider(int value) => _value = value;
        public int GetSecret(int low, int high) => _value;
    }
}
