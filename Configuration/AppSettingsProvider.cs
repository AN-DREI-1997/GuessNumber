using System;
using System.Collections.Generic;
using System.Text;

namespace GuessNumber.Configuration
{
    // Configuration/AppSettingsProvider.cs — читает из конфига/переменных
    public sealed class AppSettingsProvider : ISettingsProvider
    {
        private readonly GameSettings _settings;
        public AppSettingsProvider(GameSettings settings) => _settings = settings;
        public GameSettings Load() => _settings;
    }
}
