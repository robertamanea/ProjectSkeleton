namespace TheAdventure;

public class FileLevelLoader : ILevelLoader
{
    private string _levelsFolder;

    public FileLevelLoader(string levelsFolder)
    {
        _levelsFolder = levelsFolder;
    }

    public Board Load(Difficulty difficulty)
    {
        string fileName;

        if (difficulty == Difficulty.Easy)
        {
            fileName = "easy.txt";
        }
        else
        {
            throw new InvalidLevelException("Nu exista nivel pentru dificultatea " + difficulty + ".");
        }

        string path = Path.Combine(_levelsFolder, fileName);
        if (!File.Exists(path))
        {
            throw new InvalidLevelException("Fisierul de nivel lipseste: " + path);
        }

        string[] lines = File.ReadAllLines(path);
        return Parse(lines, path);
    }

    private static Board Parse(string[] lines, string path)
    {
        List<string> clean = new List<string>();

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (line.Length > 0)
            {
                clean.Add(line);
            }
        }

        if (clean.Count == 0)
        {
            throw new InvalidLevelException("Fisier gol: " + path);
        }

        string header = clean[0].Trim();
        if (!header.StartsWith("size:", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidLevelException("Lipseste size pe primul rand in " + path + ".");
        }

        string numberText = header.Substring("size:".Length).Trim();
        int n;
        bool isNumber = int.TryParse(numberText, out n);

        if (!isNumber || n < 1)
        {
            throw new InvalidLevelException("Marime invalida in " + path + ".");
        }

        List<string> gridLines = new List<string>();
        for (int i = 1; i < clean.Count; i++)
        {
            gridLines.Add(clean[i].Trim());
        }

        if (gridLines.Count != n)
        {
            throw new InvalidLevelException("Grila are " + gridLines.Count + " randuri, dar size este " + n + " in " + path + ".");
        }

        for (int i = 0; i < gridLines.Count; i++)
        {
            if (gridLines[i].Length != n)
            {
                throw new InvalidLevelException("Grila nu este patrata in " + path + ".");
            }
        }

        Board board = new Board(gridLines.ToArray());

        ValidateRegions(board, n, path);
        ValidateSolvable(board, path);

        return board;
    }

    private static void ValidateRegions(Board board, int n, string path)
    {
        List<char> regions = new List<char>();

        for (int row = 0; row < n; row++)
        {
            for (int col = 0; col < n; col++)
            {
                char region = board.RegionAt(new Position(row, col));
                if (!regions.Contains(region))
                {
                    regions.Add(region);
                }
            }
        }

        if (regions.Count != n)
        {
            throw new InvalidLevelException("Sunt " + regions.Count + " regiuni, dar trebuie " + n + " in " + path + ".");
        }

        for (int i = 0; i < regions.Count; i++)
        {
            char region = regions[i];
            if (!IsContiguous(board, region))
            {
                throw new InvalidLevelException("Regiunea " + region + " nu este lipita bine in " + path + ".");
            }
        }
    }

    private static bool IsContiguous(Board board, char region)
    {
        List<Position> cells = new List<Position>();

        for (int row = 0; row < board.Size; row++)
        {
            for (int col = 0; col < board.Size; col++)
            {
                Position p = new Position(row, col);
                if (board.RegionAt(p) == region)
                {
                    cells.Add(p);
                }
            }
        }

        if (cells.Count == 0)
        {
            return false;
        }

        HashSet<Position> seen = new HashSet<Position>();
        Queue<Position> queue = new Queue<Position>();
        queue.Enqueue(cells[0]);
        seen.Add(cells[0]);

        while (queue.Count > 0)
        {
            Position p = queue.Dequeue();
            List<Position> neighbours = new List<Position>();
            neighbours.Add(new Position(p.Row - 1, p.Col));
            neighbours.Add(new Position(p.Row + 1, p.Col));
            neighbours.Add(new Position(p.Row, p.Col - 1));
            neighbours.Add(new Position(p.Row, p.Col + 1));

            for (int i = 0; i < neighbours.Count; i++)
            {
                Position nb = neighbours[i];
                if (board.Contains(nb) && board.RegionAt(nb) == region && !seen.Contains(nb))
                {
                    seen.Add(nb);
                    queue.Enqueue(nb);
                }
            }
        }

        return seen.Count == cells.Count;
    }

    private static void ValidateSolvable(Board board, string path)
    {
        if (Solver.Solve(board) == null)
        {
            throw new InvalidLevelException("Nivelul nu are solutie in " + path + ".");
        }
    }
}
