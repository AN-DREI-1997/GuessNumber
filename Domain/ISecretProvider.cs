using System;
using System.Collections.Generic;
using System.Text;

namespace GuessNumber.Domain
{
    public interface ISecretProvider
    {
        int GetSecret(int low, int high);
    }
}
