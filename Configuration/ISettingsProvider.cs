using System;
using System.Collections.Generic;
using System.Text;

namespace GuessNumber.Configuration
{
   public interface ISettingsProvider
    {
        GameSettings Load();
    }
}
