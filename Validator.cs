namespace TheAdventure;

public static class Validator
{
    // AI-generated
    public static HashSet<Position> FindConflicts(Board board)
    {
        List<Position> queens = AllQueens(board);
        HashSet<Position> conflicts = new HashSet<Position>();

        var sameRow = queens
            .GroupBy(q => q.Row)
            .Where(g => g.Count() > 1)
            .SelectMany(g => g);

        var sameCol = queens
            .GroupBy(q => q.Col)
            .Where(g => g.Count() > 1)
            .SelectMany(g => g);

        var sameRegion = queens
            .GroupBy(q => board.RegionAt(q))
            .Where(g => g.Count() > 1)
            .SelectMany(g => g);

        var adjacent = queens
            .SelectMany(a => queens, (a, b) => (a, b))
            .Where(pair => !pair.a.Equals(pair.b) && AreAdjacent(pair.a, pair.b))
            .SelectMany(pair => new[] { pair.a, pair.b });

        foreach (Position p in sameRow.Concat(sameCol).Concat(sameRegion).Concat(adjacent))
        {
            conflicts.Add(p);
        }

        return conflicts;
    }
    // end AI-generated

    public static bool IsWin(Board board)
    {
        List<Position> queens = AllQueens(board);

        if (queens.Count != board.Size)
        {
            return false;
        }

        return FindConflicts(board).Count == 0;
    }

    // AI-generated
    private static List<Position> AllQueens(Board board)
    {
        return (
            from row in Enumerable.Range(0, board.Size)
            from col in Enumerable.Range(0, board.Size)
            let p = new Position(row, col)
            where board.MarkAt(p) == Mark.Queen
            select p
        ).ToList();
    }
    // end AI-generated

    private static bool AreAdjacent(Position a, Position b)
    {
        int rowDiff = Math.Abs(a.Row - b.Row);
        int colDiff = Math.Abs(a.Col - b.Col);

        return rowDiff <= 1 && colDiff <= 1;
    }
}