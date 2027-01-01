using GuessNumber.Configuration;
using GuessNumber.Domain;
using GuessNumber.IO;
using Xunit;

public class GameTests
{
    private sealed class ScriptedReader : IReader
    {
        private readonly Queue<int> _q;
        public ScriptedReader(params int[] guesses) => _q = new(guesses);
        public int ReadGuess() => _q.Dequeue();
    }

    private sealed class CollectingWriter : IWriter
    {
        public List<string> Messages { get; } = new();
        public void Show(string m) => Messages.Add(m);
    }

    [Fact]
    public void Player_Wins_When_Guesses_Secret()
    {
        var reader = new ScriptedReader(50, 75, 63);
        var writer = new CollectingWriter();
        var game = new Game(
            new FixedSecretProvider(63),
            reader,
            writer,
            new ClassicComparator(),
            new AppSettingsProvider(new GameSettings(1, 100, 7)));

        bool won = game.Play();

        Assert.True(won);
        Assert.Equal("Угадали за 3 попытки!", writer.Messages[^1]);
    }

    [Fact]
    public void Player_Loses_When_Attempts_Exhausted()
    {
        var reader = new ScriptedReader(1, 2, 3);
        var writer = new CollectingWriter();
        var game = new Game(
            new FixedSecretProvider(63),
            reader,
            writer,
            new ClassicComparator(),
            new AppSettingsProvider(new GameSettings(1, 100, 3)));

        Assert.False(game.Play());
        Assert.Contains("Загаданное число: 63", writer.Messages[^1]);
    }

    [Fact]
    public void HotCold_Comparator_Can_Be_Substituted()
    {
        var reader = new ScriptedReader(60, 63);
        var writer = new CollectingWriter();
        var game = new Game(
            new FixedSecretProvider(63),
            reader,
            writer,
            new HotColdComparator(),        // LSP: та же подстановка
            new AppSettingsProvider(new GameSettings(1, 100, 7)));

        Assert.True(game.Play());
        Assert.Contains(writer.Messages, message => message.Contains("горячо"));
        Assert.Contains("=== Игра: Угадай число ===", writer.Messages[0]);
    }
}
