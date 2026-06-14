using System.Text.Json;

namespace TheAdventure;

public class JsonGameStorage : IGameStorage
{
    private string _filePath;
    private static JsonSerializerOptions Options = MakeOptions();

    public JsonGameStorage(string filePath)
    {
        _filePath = filePath;
    }

    // AI-generated
    public DifficultyStats Load(Difficulty difficulty)
    {
        Dictionary<string, DifficultyStats> all = ReadAll();

        return all.TryGetValue(difficulty.ToString(), out DifficultyStats? stats) && stats is not null
            ? stats
            : DifficultyStats.Empty;
    }
    // end AI-generated

    public void Save(Difficulty difficulty, DifficultyStats stats)
    {
        Dictionary<string, DifficultyStats> all = ReadAll();
        all[difficulty.ToString()] = stats;

        string json = JsonSerializer.Serialize(all, Options);
        File.WriteAllText(_filePath, json);
    }

    private Dictionary<string, DifficultyStats> ReadAll()
    {
        if (!File.Exists(_filePath))
        {
            return new Dictionary<string, DifficultyStats>();
        }

        try
        {
            string json = File.ReadAllText(_filePath);
            Dictionary<string, DifficultyStats>? result = JsonSerializer.Deserialize<Dictionary<string, DifficultyStats>>(json);

            if (result == null)
            {
                return new Dictionary<string, DifficultyStats>();
            }

            return result;
        }
        catch (JsonException)
        {
            return new Dictionary<string, DifficultyStats>();
        }
    }

    private static JsonSerializerOptions MakeOptions()
    {
        JsonSerializerOptions options = new JsonSerializerOptions();
        options.WriteIndented = true;
        return options;
    }
}