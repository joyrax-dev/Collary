using Collary.Framework.Core;
using Collary.Framework.Windowing;

namespace Collary.Framework.Graphics;

/// <summary>
/// Hardware-accelerated renderer for drawing graphics.
/// </summary>
public sealed class Renderer : IDisposable
{
    private readonly nint _handle;
    private bool _disposed;

    #region Constructor

    internal Renderer(Window window)
    {
        _handle = CreateRendererHandle(window);
        CurrentColor = Color.Black;
    }

    private static nint CreateRendererHandle(Window window)
    {
        var handle = Native.SDL.SDL.SDL_CreateRenderer(
            window.Handle, 
            -1, 
            Native.SDL.SDL.SDL_RendererFlags.SDL_RENDERER_TARGETTEXTURE |
            Native.SDL.SDL.SDL_RendererFlags.SDL_RENDERER_ACCELERATED);

        if (handle == nint.Zero)
            throw new RendererCreationException();

        Native.SDL.SDL.SDL_SetHint(Native.SDL.SDL.SDL_HINT_RENDER_SCALE_QUALITY, "1");
        return handle;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the current font for text rendering.
    /// </summary>
    public Font? Font { get; set; }

    /// <summary>
    /// Gets or sets the current drawing color.
    /// </summary>
    public Color CurrentColor
    {
        get
        {
            Native.SDL.SDL.SDL_GetRenderDrawColor(_handle, out byte r, out byte g, out byte b, out byte a);
            return new Color(r, g, b, a);
        }
        set => Native.SDL.SDL.SDL_SetRenderDrawColor(_handle, value.R, value.G, value.B, value.A);
    }

    /// <summary>
    /// Gets or sets the current render target texture.
    /// </summary>
    public Texture? Target
    {
        get
        {
            var target = Native.SDL.SDL.SDL_GetRenderTarget(_handle);
            return target == nint.Zero ? null : new Texture(target);
        }
        set => Native.SDL.SDL.SDL_SetRenderTarget(_handle, value?.Handle ?? nint.Zero);
    }

    #endregion

    #region Basic Operations

    /// <summary>
    /// Clears the renderer with the current draw color.
    /// </summary>
    public void Clear() => Native.SDL.SDL.SDL_RenderClear(_handle);

    /// <summary>
    /// Clears the renderer with the specified color.
    /// </summary>
    public void Clear(Color color)
    {
        var backup = CurrentColor;
        CurrentColor = color;
        Clear();
        CurrentColor = backup;
    }

    /// <summary>
    /// Presents the rendered content to the screen.
    /// </summary>
    public void Present() => Native.SDL.SDL.SDL_RenderPresent(_handle);

    #endregion

    #region Draw Methods

    /// <summary>
    /// Draws a texture at the specified position.
    /// </summary>
    public void Draw(Texture texture, Vector2i position)
    {
        var size = texture.Size;
        var dst = new Native.SDL.SDL.SDL_Rect
        {
            x = position.X,
            y = position.Y,
            w = size.X,
            h = size.Y
        };
        Native.SDL.SDL.SDL_RenderCopy(_handle, texture.Handle, nint.Zero, ref dst);
    }

    /// <summary>
    /// Draws a texture with source and destination rectangles.
    /// </summary>
    public void Draw(Texture texture, Rectangle sourceRect, Rectangle destRect)
    {
        var src = sourceRect.ToSDLRect;
        var dst = destRect.ToSDLRect;
        Native.SDL.SDL.SDL_RenderCopy(_handle, texture.Handle, ref src, ref dst);
    }

    #endregion

    #region Primitives

    /// <summary>
    /// Draws a line between two points.
    /// </summary>
    public void DrawLine(Vector2i start, Vector2i end, bool antiAliased = false)
    {
        if (!antiAliased)
            Native.SDL.SDL.SDL_RenderDrawLineF(_handle, start.X, start.Y, end.X, end.Y);
        else
            Native.SDL.SDL.GFX.aalineRGBA(_handle, (short)start.X, (short)start.Y, 
                (short)end.X, (short)end.Y, CurrentColor.R, CurrentColor.G, CurrentColor.B, CurrentColor.A);
    }

    /// <summary>
    /// Draws a point.
    /// </summary>
    public void DrawPoint(Vector2f point) => Native.SDL.SDL.SDL_RenderDrawPointF(_handle, point.X, point.Y);

    /// <summary>
    /// Draws a rectangle outline.
    /// </summary>
    public void DrawRectangle(Rectangle rect)
    {
        var dst = rect.ToSDLFRect;
        Native.SDL.SDL.SDL_RenderDrawRectF(_handle, ref dst);
    }

    /// <summary>
    /// Draws a rounded rectangle outline.
    /// </summary>
    public void DrawRoundedRectangle(Rectangle rect, short radius)
    {
        Native.SDL.SDL.GFX.roundedRectangleRGBA(_handle, (short)rect.X, (short)rect.Y,
            (short)(rect.X + rect.Width), (short)(rect.Y + rect.Height),
            radius, CurrentColor.R, CurrentColor.G, CurrentColor.B, CurrentColor.A);
    }

    /// <summary>
    /// Draws a filled rectangle.
    /// </summary>
    public void FillRectangle(Rectangle rect)
    {
        var dst = rect.ToSDLFRect;
        Native.SDL.SDL.SDL_RenderFillRectF(_handle, ref dst);
    }

    /// <summary>
    /// Draws a filled rounded rectangle.
    /// </summary>
    public void FillRoundedRectangle(Rectangle rect, short radius)
    {
        Native.SDL.SDL.GFX.roundedBoxRGBA(_handle, (short)rect.X, (short)rect.Y,
            (short)(rect.X + rect.Width), (short)(rect.Y + rect.Height),
            radius, CurrentColor.R, CurrentColor.G, CurrentColor.B, CurrentColor.A);
    }

    /// <summary>
    /// Draws a circle outline.
    /// </summary>
    public void DrawCircle(Vector2i center, short radius, bool antiAliased = false)
    {
        if (!antiAliased)
            Native.SDL.SDL.GFX.circleRGBA(_handle, (short)center.X, (short)center.Y,
                radius, CurrentColor.R, CurrentColor.G, CurrentColor.B, CurrentColor.A);
        else
            Native.SDL.SDL.GFX.aacircleRGBA(_handle, (short)center.X, (short)center.Y,
                radius, CurrentColor.R, CurrentColor.G, CurrentColor.B, CurrentColor.A);
    }

    /// <summary>
    /// Draws a filled circle.
    /// </summary>
    public void FillCircle(Vector2i center, short radius)
    {
        Native.SDL.SDL.GFX.filledCircleRGBA(_handle, (short)center.X, (short)center.Y,
            radius, CurrentColor.R, CurrentColor.G, CurrentColor.B, CurrentColor.A);
    }

    #endregion

    #region IDisposable

    public void Dispose()
    {
        if (!_disposed)
        {
            Native.SDL.SDL.SDL_DestroyRenderer(_handle);
            _disposed = true;
        }
        GC.SuppressFinalize(this);
    }

    ~Renderer() => Dispose();

    #endregion
}
