using GuessNumber.Configuration;

namespace GuessNumber.Configuration
{
    public sealed record GameSettings(int Low, int High, int MaxAttempts)
    {
        public GameSettings
        {
        if (Low >= High) throw new ArgumentException("Low must be < High");
        if (MaxAttempts <= 0) throw new ArgumentException("MaxAttempts must be > 0");
    }
}
}
