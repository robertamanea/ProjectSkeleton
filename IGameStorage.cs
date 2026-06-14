namespace TheAdventure;

public interface IGameStorage
{
    DifficultyStats Load(Difficulty difficulty);

    void Save(Difficulty difficulty, DifficultyStats stats);
}
