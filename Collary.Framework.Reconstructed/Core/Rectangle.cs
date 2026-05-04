using Collary.Native.SDL;

namespace Collary.Framework.Core;

/// <summary>
/// Represents a rectangle with floating-point coordinates.
/// </summary>
public sealed class Rectangle
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Width { get; set; }
    public float Height { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Rectangle"/> class.
    /// </summary>
    public Rectangle() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Rectangle"/> class with specified coordinates and size.
    /// </summary>
    public Rectangle(float x, float y, float width, float height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Rectangle"/> class from position and size vectors.
    /// </summary>
    public Rectangle(Vector2f position, Vector2f size) 
        : this(position.X, position.Y, size.X, size.Y) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Rectangle"/> class from an SDL_Rect.
    /// </summary>
    public Rectangle(SDL.SDL_Rect rect) 
        : this(rect.x, rect.y, rect.w, rect.h) { }

    #region SDL Interop

    /// <summary>
    /// Gets the SDL_Rect representation of this rectangle (integer coordinates).
    /// </summary>
    public SDL.SDL_Rect ToSDLRect => new()
    {
        x = (int)X,
        y = (int)Y,
        w = (int)Width,
        h = (int)Height
    };

    /// <summary>
    /// Gets the SDL_FRect representation of this rectangle (floating-point coordinates).
    /// </summary>
    public SDL.SDL_FRect ToSDLFRect => new()
    {
        x = X,
        y = Y,
        w = Width,
        h = Height
    };

    #endregion
}
