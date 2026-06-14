using System.Diagnostics;
using Silk.NET.SDL;

namespace TheAdventure;

public class Game
{
    private const int MaxMistakes = 3;
    private const Difficulty Level = Difficulty.Easy;

    private static readonly Rgb Background = new Rgb(26, 27, 38);
    private static readonly Rgb HeaderColor = new Rgb(245, 245, 250);
    private static readonly Rgb MistakeColor = new Rgb(235, 110, 110);
    private static readonly Rgb WinColor = new Rgb(130, 210, 140);
    private static readonly Rgb LoseColor = new Rgb(235, 110, 110);
    private static readonly Rgb StatColor = new Rgb(245, 245, 250);

    private const int BoardTopMargin = 120;
    private const int BoardMaxSide = 620;

    private SdlApp _app;
    private ILevelLoader _levelLoader;
    private IGameStorage _storage;

    private GameState _state;
    private Board? _board;
    private BoardView? _view;
    private HashSet<Position> _conflicts;
    private int _mistakes;

    private Stopwatch _timer;
    private int _finalTimeSeconds;
    private DifficultyStats _currentStats;

    public Game(SdlApp app)
    {
        _app = app;
        _levelLoader = new FileLevelLoader(Path.Combine(AppContext.BaseDirectory, "levels"));
        _storage = new JsonGameStorage(Path.Combine(AppContext.BaseDirectory, "stats.json"));
        _state = GameState.Playing;
        _conflicts = new HashSet<Position>();
        _timer = new Stopwatch();
        _currentStats = DifficultyStats.Empty;

        StartGame();
    }

    public void Run()
    {
        Event ev = new Event();
        bool quit = false;

        while (!quit)
        {
            while (_app.PollEvent(ref ev))
            {
                if (ev.Type == (uint)EventType.Quit)
                {
                    quit = true;
                    break;
                }

                quit = HandleEvent(ref ev);
                if (quit)
                {
                    break;
                }
            }

            Render();
        }
    }

    private bool HandleEvent(ref Event ev)
    {
        if (IsKeyDown(ref ev, KeyCode.Escape))
        {
            return true;
        }

        if (_state == GameState.Playing)
        {
            HandlePlayingEvent(ref ev);
        }

        return false;
    }

    private void StartGame()
    {
        try
        {
            _board = _levelLoader.Load(Level);
        }
        catch (InvalidLevelException)
        {
            _board = null;
            return;
        }

        _view = new BoardView(_board.Size, _app.LogicalWidth, BoardTopMargin, BoardMaxSide);
        _conflicts = new HashSet<Position>();
        _mistakes = 0;

        _timer.Restart();
        _state = GameState.Playing;
    }

    private void HandlePlayingEvent(ref Event ev)
    {
        if (ev.Type != (uint)EventType.Mousebuttondown)
        {
            return;
        }

        if (ev.Button.Button != (byte)MouseButton.Primary)
        {
            return;
        }

        if (_view == null || _board == null)
        {
            return;
        }

        Position? clickedCell = _view.CellAt(ev.Button.X, ev.Button.Y);
        if (!clickedCell.HasValue)
        {
            return;
        }

        Position p = clickedCell.Value;
        bool wasConflicting = _conflicts.Contains(p);
        _board.Cycle(p);

        _conflicts = Validator.FindConflicts(_board);

        if (_board.MarkAt(p) == Mark.Queen && _conflicts.Contains(p) && !wasConflicting)
        {
            _mistakes++;
            if (_mistakes >= MaxMistakes)
            {
                EndGame(false);
                return;
            }
        }

        if (Validator.IsWin(_board))
        {
            EndGame(true);
        }
    }

    private void EndGame(bool won)
    {
        _timer.Stop();
        _finalTimeSeconds = (int)_timer.Elapsed.TotalSeconds;

        DifficultyStats stats = _storage.Load(Level);
        if (won)
        {
            stats = stats.AddWin(_finalTimeSeconds);
        }
        else
        {
            stats = stats.AddLoss();
        }

        _storage.Save(Level, stats);
        _currentStats = stats;

        _state = won switch
        {
            true => GameState.Won,
            false => GameState.Lost,
        };
    }

    // AI-generated
    private void Render()
    {
        switch (_state)
        {
            case GameState.Playing:
                RenderBoard();
                break;
            case GameState.Won:
                RenderBoard();
                RenderEndScreen(WinColor);
                break;
            case GameState.Lost:
                RenderBoard();
                RenderEndScreen(LoseColor);
                break;
        }

        _app.Present();
    }
    // end AI-generated

    private void RenderBoard()
    {
        _app.Clear(Background);

        int fontHeight = 30;

        SegmentFont.Draw(_app, Level.Label(), 40, 45, fontHeight, HeaderColor);

        string mistakeText = _mistakes + " " + MaxMistakes;
        int mw = SegmentFont.Measure(mistakeText, fontHeight);
        SegmentFont.Draw(_app, mistakeText, _app.LogicalWidth - mw - 40, 45, fontHeight, MistakeColor);

        if (_view != null && _board != null)
        {
            _view.Render(_app, _board, _conflicts);
        }
    }

    private void RenderEndScreen(Rgb bannerColor)
    {
        int midY = _app.LogicalHeight / 2;

        _app.FillRect(0, midY - 90, _app.LogicalWidth, 60, bannerColor);

        int fontHeight = 34;

        DrawCentered(FormatTime(_finalTimeSeconds), midY - 10, fontHeight, StatColor);
        DrawCentered(FormatTime(_currentStats.BestTimeSeconds), midY + 35, fontHeight, WinColor);
        DrawCentered(_currentStats.Wins + " " + _currentStats.Losses, midY + 80, fontHeight, StatColor);
    }

    private void DrawCentered(string text, int y, int height, Rgb color)
    {
        int w = SegmentFont.Measure(text, height);
        int x = (_app.LogicalWidth - w) / 2;
        SegmentFont.Draw(_app, text, x, y, height, color);
    }

    private static string FormatTime(int totalSeconds)
    {
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        return minutes + " " + seconds.ToString("00");
    }

    private static bool IsKeyDown(ref Event ev, KeyCode key)
    {
        if (ev.Type != (uint)EventType.Keydown)
        {
            return false;
        }

        if ((KeyCode)ev.Key.Keysym.Scancode == key)
        {
            return true;
        }

        return false;
    }
}