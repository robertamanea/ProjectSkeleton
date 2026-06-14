namespace TheAdventure;

public static class Solver
{
    public static int[]? Solve(Board board)
    {
        int n = board.Size;
        int[] queenCol = new int[n];
        bool[] usedCols = new bool[n];
        HashSet<char> usedRegions = new HashSet<char>();

        bool solved = Place(board, 0, queenCol, usedCols, usedRegions);
        if (solved)
        {
            return queenCol;
        }

        return null;
    }

    private static bool Place(Board board, int row, int[] queenCol, bool[] usedCols, HashSet<char> usedRegions)
    {
        int n = board.Size;

        if (row == n)
        {
            return true;
        }

        for (int col = 0; col < n; col++)
        {
            if (usedCols[col])
            {
                continue;
            }

            char region = board.RegionAt(new Position(row, col));
            if (usedRegions.Contains(region))
            {
                continue;
            }

            if (row > 0)
            {
                int lastCol = queenCol[row - 1];
                if (Math.Abs(lastCol - col) <= 1)
                    continue;

            }

            queenCol[row] = col;
            usedCols[col] = true;
            usedRegions.Add(region);

            if (Place(board, row + 1, queenCol, usedCols, usedRegions))
            {
                return true;
            }

            usedCols[col] = false;
            usedRegions.Remove(region);
        }

        return false;
    }
}
