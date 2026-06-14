namespace TheAdventure;

public class BoardView
{
    private static readonly Dictionary<char, Rgb> RegionColors = new Dictionary<char, Rgb>
    {
        { 'A', new Rgb(255, 170, 210) },
        { 'B', new Rgb(25, 55, 130) },
        { 'C', new Rgb(255, 225, 80) },
        { 'D', new Rgb(55, 210, 200) },
        { 'E', new Rgb(230, 50, 190) },
        { 'F', new Rgb(120, 200, 255) },
        { 'G', new Rgb(150, 90, 220) },
        { 'H', new Rgb(214, 160, 190) },
        { 'I', new Rgb(170, 175, 185) },
        { 'J', new Rgb(200, 190, 140) },
    };

    private static readonly Rgb ConflictColor = new Rgb(220, 70, 70);
    private static readonly Rgb GridLine = new Rgb(40, 40, 50);
    private static readonly Rgb RegionBorder = new Rgb(20, 20, 28);
    private static readonly Rgb MarkColor = new Rgb(30, 30, 40);
    private static readonly Rgb CrownColor = new Rgb(35, 30, 20);

    private int _x0;
    private int _y0;
    private int _cell;
    private int _size;

    public BoardView(int boardSize, int screenWidth, int topMargin, int maxSide)
    {
        _size = boardSize;
        _cell = maxSide / boardSize;
        int side = _cell * boardSize;
        _x0 = (screenWidth - side) / 2;
        _y0 = topMargin;
    }

    public Position? CellAt(int pixelX, int pixelY)
    {
        int col = (pixelX - _x0) / _cell;
        int row = (pixelY - _y0) / _cell;

        if (row < 0 || row >= _size || col < 0 || col >= _size)
        {
            return null;
        }

        return new Position(row, col);
    }

    public void Render(SdlApp app, Board board, HashSet<Position> conflicts)
    {
        for (int row = 0; row < _size; row++)
        {
            for (int col = 0; col < _size; col++)
            {
                Position p = new Position(row, col);
                Rgb color;

                if (conflicts.Contains(p))
                {
                    color = ConflictColor;
                }
                else
                {
                    char region = board.RegionAt(p);
                    if (!RegionColors.TryGetValue(region, out color))
                    {
                        color = new Rgb(200, 200, 200);
                    }
                }

                app.FillRect(_x0 + col * _cell, _y0 + row * _cell, _cell, _cell, color);
            }
        }

        for (int i = 0; i <= _size; i++)
        {
            app.DrawLine(_x0 + i * _cell, _y0, _x0 + i * _cell, _y0 + _size * _cell, GridLine);
            app.DrawLine(_x0, _y0 + i * _cell, _x0 + _size * _cell, _y0 + i * _cell, GridLine);
        }

        DrawRegionBorders(app, board);

        for (int row = 0; row < _size; row++)
        {
            for (int col = 0; col < _size; col++)
            {
                Position p = new Position(row, col);
                int x = _x0 + col * _cell;
                int y = _y0 + row * _cell;

                if (board.MarkAt(p) == Mark.X)
                {
                    DrawX(app, x, y);
                }
                else if (board.MarkAt(p) == Mark.Queen)
                {
                    DrawCrown(app, x, y);
                }
            }
        }
    }

    private void DrawRegionBorders(SdlApp app, Board board)
    {
        int thickness = 4;

        for (int row = 0; row < _size; row++)
        {
            for (int col = 0; col < _size; col++)
            {
                Position p = new Position(row, col);
                char here = board.RegionAt(p);
                int x = _x0 + col * _cell;
                int y = _y0 + row * _cell;

                if (row == 0 || board.RegionAt(new Position(row - 1, col)) != here)
                    app.FillRect(x, y, _cell, thickness, RegionBorder);

                if (col == 0 || board.RegionAt(new Position(row, col - 1)) != here)
                    app.FillRect(x, y, thickness, _cell, RegionBorder);

                if (row == _size - 1)
                    app.FillRect(x, y + _cell - thickness, _cell, thickness, RegionBorder);

                if (col == _size - 1)
                    app.FillRect(x + _cell - thickness, y, thickness, _cell, RegionBorder);
            }
        }
    }

    private void DrawX(SdlApp app, int x, int y)
    {
        int pad = _cell / 3;
        int t = Math.Max(2, _cell / 14);
        int x1 = x + pad;
        int y1 = y + pad;
        int x2 = x + _cell - pad;
        int y2 = y + _cell - pad;

        for (int i = 0; i < t; i++)
        {
            app.DrawLine(x1 + i, y1, x2 + i, y2, MarkColor);
            app.DrawLine(x2 + i, y1, x1 + i, y2, MarkColor);
        }
    }

    private void DrawCrown(SdlApp app, int x, int y)
    {
        int w = _cell / 2;
        int h = _cell / 3;
        int left = x + (_cell - w) / 2;
        int top = y + (_cell - h) / 2;
        int small = Math.Max(3, _cell / 12);

        app.FillRect(left, top + h - small, w, small, CrownColor);
        app.FillRect(left, top + small, small, h - small, CrownColor);
        app.FillRect(left + w / 2 - small / 2, top, small, h, CrownColor);
        app.FillRect(left + w - small, top + small, small, h - small, CrownColor);
        app.FillRect(left, top + h - small * 2, w, small, CrownColor);
    }
}
