namespace TheAdventure;

public interface ILevelLoader
{
    Board Load(Difficulty difficulty);
}
