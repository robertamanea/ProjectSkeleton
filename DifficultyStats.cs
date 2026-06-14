namespace TheAdventure;

public class DifficultyStats
{
    public int Wins { get; set; }
    public int Losses { get; set; }
    public int BestTimeSeconds { get; set; }

    public DifficultyStats()
    {
    }

    public DifficultyStats(int wins, int losses, int bestTimeSeconds)
    {
        Wins = wins;
        Losses = losses;
        BestTimeSeconds = bestTimeSeconds;
    }

    public static DifficultyStats Empty
    {
        get
        {
            return new DifficultyStats(0, 0, 0);
        }
    }

    public DifficultyStats AddWin(int timeSeconds)
    {
        int best = BestTimeSeconds;

        if (best == 0)
        {
            best = timeSeconds;
        }
        else if (timeSeconds < best)
        {
            best = timeSeconds;
        }

        return new DifficultyStats(Wins + 1, Losses, best);
    }

    public DifficultyStats AddLoss()
    {
        return new DifficultyStats(Wins, Losses + 1, BestTimeSeconds);
    }
}
