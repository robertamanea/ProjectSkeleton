using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure;

public struct Rgb
{
    public byte R { get; set; }
    public byte G { get; set; }
    public byte B { get; set; }

    public Rgb(byte r, byte g, byte b)
    {
        R = r;
        G = g;
        B = b;
    }
}

public unsafe class SdlApp : IDisposable
{
    private Sdl _sdl;
    private Window* _window;
    private Renderer* _renderer;
    private bool _disposed;

    public int LogicalWidth { get; }
    public int LogicalHeight { get; }

    public SdlApp(string title, int width, int height)
    {
        _sdl = new Sdl(new SdlContext());

        if (_sdl.Init(Sdl.InitVideo | Sdl.InitEvents | Sdl.InitTimer) < 0)
        {
            throw SdlError("Nu s-a pornit SDL.");
        }

        _window = _sdl.CreateWindow(
            title,
            Sdl.WindowposUndefined,
            Sdl.WindowposUndefined,
            width,
            height,
            (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi);

        if (_window == null)
        {
            throw SdlError("Nu s-a facut fereastra.");
        }

        _renderer = _sdl.CreateRenderer(_window, -1, (uint)RendererFlags.Accelerated);
        if (_renderer == null)
        {
            throw SdlError("Nu s-a facut rendererul.");
        }

        _sdl.RenderSetVSync(_renderer, 1);
        _sdl.RenderSetLogicalSize(_renderer, width, height);

        LogicalWidth = width;
        LogicalHeight = height;
    }

    private Exception SdlError(string message)
    {
        Exception? error = _sdl.GetErrorAsException();
        if (error != null)
        {
            return error;
        }

        return new InvalidOperationException(message);
    }

    public bool PollEvent(ref Event ev)
    {
        return _sdl.PollEvent(ref ev) != 0;
    }

    public void Clear(Rgb color)
    {
        SetColor(color);
        _sdl.RenderClear(_renderer);
    }

    public void Present()
    {
        _sdl.RenderPresent(_renderer);
    }

    public void FillRect(int x, int y, int w, int h, Rgb color)
    {
        SetColor(color);
        Rectangle<int> rect = new Rectangle<int>(new Vector2D<int>(x, y), new Vector2D<int>(w, h));
        _sdl.RenderFillRect(_renderer, ref rect);
    }

    public void OutlineRect(int x, int y, int w, int h, int thickness, Rgb color)
    {
        FillRect(x, y, w, thickness, color);
        FillRect(x, y + h - thickness, w, thickness, color);
        FillRect(x, y, thickness, h, color);
        FillRect(x + w - thickness, y, thickness, h, color);
    }

    public void DrawLine(int x1, int y1, int x2, int y2, Rgb color)
    {
        SetColor(color);
        _sdl.RenderDrawLine(_renderer, x1, y1, x2, y2);
    }

    private void SetColor(Rgb c)
    {
        _sdl.SetRenderDrawColor(_renderer, c.R, c.G, c.B, 255);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        if (_renderer != null)
        {
            _sdl.DestroyRenderer(_renderer);
            _renderer = null;
        }

        if (_window != null)
        {
            _sdl.DestroyWindow(_window);
            _window = null;
        }

        _sdl.Quit();
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
