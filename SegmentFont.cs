namespace TheAdventure;

public static class SegmentFont
{
    private static readonly Dictionary<char, string> Segments = new Dictionary<char, string>
    {
        { '0', "ABCDEF" },
        { '1', "BC" },
        { '2', "ABGED" },
        { '3', "ABGCD" },
        { '4', "FGBC" },
        { '5', "AFGCD" },
        { '6', "AFGEDC" },
        { '7', "ABC" },
        { '8', "ABCDEFG" },
        { '9', "ABCDFG" },
    };

    private static int CharWidth(int height)
    {
        return height * 6 / 10;
    }

    private static int Spacing(int height)
    {
        return Math.Max(2, height / 4);
    }

    public static int Measure(string text, int height)
    {
        if (text.Length == 0)
            return 0;

        int width = text.Length * CharWidth(height);
        int spaces = (text.Length - 1) * Spacing(height);
        return width + spaces;
    }

    public static void Draw(SdlApp app, string text, int x, int y, int height, Rgb color)
    {
        int w = CharWidth(height);
        int step = w + Spacing(height);

        for (int i = 0; i < text.Length; i++)
        {
            char ch = char.ToUpperInvariant(text[i]);

            if (ch == ' ')
            {
            }
            else if (ch == 'X')
            {
                DrawX(app, x, y, w, height, color);
            }
            else if (Segments.ContainsKey(ch))
            {
                DrawSegments(app, Segments[ch], x, y, w, height, color);
            }
            else
            {
                app.OutlineRect(x, y, w, height, 2, color);
            }

            x += step;
        }
    }

    private static void DrawSegments(SdlApp app, string segments, int x, int y, int w, int h, Rgb color)
    {
        int t = Math.Max(2, h / 8);
        int half = (h - 3 * t) / 2;

        for (int i = 0; i < segments.Length; i++)
        {
            char segment = segments[i];

            if (segment == 'A')
            {
                app.FillRect(x + t, y, w - 2 * t, t, color);
            }
            else if (segment == 'G')
            {
                app.FillRect(x + t, y + t + half, w - 2 * t, t, color);
            }
            else if (segment == 'D')
            {
                app.FillRect(x + t, y + h - t, w - 2 * t, t, color);
            }
            else if (segment == 'F')
            {
                app.FillRect(x, y + t, t, half, color);
            }
            else if (segment == 'B')
            {
                app.FillRect(x + w - t, y + t, t, half, color);
            }
            else if (segment == 'E')
            {
                app.FillRect(x, y + 2 * t + half, t, half, color);
            }
            else if (segment == 'C')
            {
                app.FillRect(x + w - t, y + 2 * t + half, t, half, color);
            }
        }
    }

    private static void DrawX(SdlApp app, int x, int y, int w, int h, Rgb color)
    {
        int t = Math.Max(2, h / 8);

        for (int i = 0; i < t; i++)
        {
            app.DrawLine(x + i, y, x + w - t + i, y + h - 1, color);
            app.DrawLine(x + w - t + i, y, x + i, y + h - 1, color);
        }
    }
}
