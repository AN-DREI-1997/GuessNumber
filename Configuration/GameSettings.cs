namespace GuessNumber.Configuration
{
    public sealed record GameSettings
    {
        public GameSettings(int Low, int High, int MaxAttempts)
        {
            if (Low >= High) throw new ArgumentException("Low must be < High");
            if (MaxAttempts <= 0) throw new ArgumentException("MaxAttempts must be > 0");

            this.Low = Low;
            this.High = High;
            this.MaxAttempts = MaxAttempts;
        }

        public int Low { get; init; }
        public int High { get; init; }
        public int MaxAttempts { get; init; }
    }
}
