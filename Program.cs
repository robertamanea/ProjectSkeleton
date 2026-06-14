namespace TheAdventure;

public static class Program
{
    public static void Main()
    {
        using var app = new SdlApp("Crowns", 800, 800);

        var game = new Game(app);
        game.Run();
    }
}