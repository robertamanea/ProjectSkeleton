namespace TheAdventure;

public class Board
{
    private char[,] _regions;
    private Mark[,] _marks;

    public int Size { get; }

    public Board(string[] level)
    {
        Size = level.Length;
        _regions = new char[Size, Size];
        _marks = new Mark[Size, Size];

        for (int row = 0; row < Size; row++)
        {
            for (int col = 0; col < Size; col++)
            {
                _regions[row, col] = level[row][col];
            }
        }
    }

    public char RegionAt(Position p)
    {
        return _regions[p.Row, p.Col];
    }

    public Mark MarkAt(Position p)
    {
        return _marks[p.Row, p.Col];
    }

    public void SetMark(Position p, Mark mark)
    {
        _marks[p.Row, p.Col] = mark;
    }

    public bool Contains(Position p)
    {
        if (p.Row < 0)
            return false;

        if (p.Row >= Size)
            return false;

        if (p.Col < 0)
            return false;

        if (p.Col >= Size)
            return false;

        return true;
    }

    // AI-generated
    public void Cycle(Position p)
    {
        _marks[p.Row, p.Col] = _marks[p.Row, p.Col] switch
        {
            Mark.None => Mark.X,
            Mark.X => Mark.Queen,
            _ => Mark.None,
        };
    }
    // end AI-generated
}