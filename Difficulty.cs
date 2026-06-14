namespace TheAdventure;

public enum Difficulty
{
    Easy = 7,
}

public static class DifficultyExtensions
{
    public static int GridSize(this Difficulty difficulty)
    {
        return (int)difficulty;
    }

    public static string Label(this Difficulty difficulty)
    {
        int number = (int)difficulty;
        return number + "X" + number;
    }
}
