using GuessNumber.Configuration;
using GuessNumber.Domain;
using GuessNumber.IO;

public sealed class Game
{
    private readonly ISecretProvider _secretProvider;
    private readonly IReader _reader;
    private readonly IWriter _writer;
    private readonly IComparator _comparator;
    private readonly ISettingsProvider _settingsProvider;

    public Game(ISecretProvider secretProvider,
                IReader reader,
                IWriter writer,
                IComparator comparator,
                ISettingsProvider settingsProvider)
    {
        _secretProvider = secretProvider;
        _reader = reader;
        _writer = writer;
        _comparator = comparator;
        _settingsProvider = settingsProvider;
    }

    /// <returns>true — угадал, false — попытки кончились</returns>
    public bool Play()
    {
        GameSettings s = _settingsProvider.Load();
        ShowSettings(s);
        int secret = _secretProvider.GetSecret(s.Low, s.High);

        for (int attempt = 1; attempt <= s.MaxAttempts; attempt++)
        {
            int guess = _reader.ReadGuess();
            string result = _comparator.Compare(guess, secret);

            if (result == "EQUAL")
            {
                _writer.Show($"Угадали за {attempt} попыток!");
                return true;
            }
            _writer.Show(result);
        }

        _writer.Show($"Попытки кончились. Загаданное число: {secret}");
        return false;
    }

    private void ShowSettings(GameSettings settings)
    {
        _writer.Show("=== Игра: Угадай число ===");
        _writer.Show($"Диапазон: {settings.Low}-{settings.High}");
        _writer.Show($"Количество попыток: {settings.MaxAttempts}");
    }
}
