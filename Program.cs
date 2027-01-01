// Program.cs
using GuessNumber.Configuration;
using GuessNumber.Domain;
using GuessNumber.IO;

var settings = new AppSettingsProvider(new GameSettings(Low: 1, High: 100, MaxAttempts: 7));
var console = new ConsoleIO();

var game = new Game(
    new RandomSecretProvider(),
    console,
    console,
    new ClassicComparator(),
    settings);

game.Play();