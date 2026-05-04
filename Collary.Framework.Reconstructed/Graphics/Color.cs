using Collary.Native.SDL;

namespace Collary.Framework.Graphics;

/// <summary>
/// Represents an RGBA color with 8-bit channels.
/// </summary>
public sealed class Color : IEquatable<Color>
{
    /// <summary>
    /// Gets or sets the red component (0-255).
    /// </summary>
    public byte R { get; set; }

    /// <summary>
    /// Gets or sets the green component (0-255).
    /// </summary>
    public byte G { get; set; }

    /// <summary>
    /// Gets or sets the blue component (0-255).
    /// </summary>
    public byte B { get; set; }

    /// <summary>
    /// Gets or sets the alpha component (0-255).
    /// </summary>
    public byte A { get; set; }

    #region Predefined Colors

    public static Color Black => new(0, 0, 0, 255);
    public static Color White => new(255, 255, 255, 255);
    public static Color Red => new(255, 0, 0, 255);
    public static Color Green => new(0, 255, 0, 255);
    public static Color Blue => new(0, 0, 255, 255);
    public static Color Transparent => new(0, 0, 0, 0);

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="Color"/> class.
    /// </summary>
    public Color() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Color"/> class with specified RGBA values.
    /// </summary>
    public Color(byte r, byte g, byte b, byte a)
    {
        R = r;
        G = g;
        B = b;
        A = a;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Color"/> class with specified RGB values and full opacity.
    /// </summary>
    public Color(byte r, byte g, byte b) : this(r, g, b, 255) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Color"/> class from another color.
    /// </summary>
    public Color(Color color) : this(color.R, color.G, color.B, color.A) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Color"/> class from an SDL_Color.
    /// </summary>
    public Color(SDL.SDL_Color color) : this(color.r, color.g, color.b, color.a) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Color"/> class from a hex string (e.g., "#RRGGBBAA" or "#RRGGBB").
    /// </summary>
    public Color(string hex) => FromHex(hex);

    #endregion

    #region Hex Conversion

    /// <summary>
    /// Gets or sets the color as a hex string.
    /// </summary>
    public string Hex
    {
        get => ToHex(R, G, B, A);
        set => FromHex(value);
    }

    private void FromHex(string hex)
    {
        if (string.IsNullOrEmpty(hex))
            throw new ArgumentException("Hex string cannot be null or empty", nameof(hex));

        hex = hex.TrimStart('#');

        if (hex.Length != 6 && hex.Length != 8)
            throw new ArgumentException("Hex string must be 6 or 8 characters", nameof(hex));

        R = Convert.ToByte(hex.Substring(0, 2), 16);
        G = Convert.ToByte(hex.Substring(2, 2), 16);
        B = Convert.ToByte(hex.Substring(4, 2), 16);
        A = hex.Length == 8 ? Convert.ToByte(hex.Substring(6, 2), 16) : (byte)255;
    }

    private static string ToHex(byte r, byte g, byte b, byte a) 
        => $"#{r:X2}{g:X2}{b:X2}{a:X2}";

    #endregion

    #region SDL Interop

    /// <summary>
    /// Gets or sets the color as an SDL_Color structure.
    /// </summary>
    public SDL.SDL_Color SdlColor
    {
        get => new() { r = R, g = G, b = B, a = A };
        set
        {
            R = value.r;
            G = value.g;
            B = value.b;
            A = value.a;
        }
    }

    #endregion

    #region Equality

    public bool Equals(Color? other)
    {
        if (other is null) return false;
        return R == other.R && G == other.G && B == other.B && A == other.A;
    }

    public override bool Equals(object? obj) => Equals(obj as Color);

    public override int GetHashCode() => HashCode.Combine(R, G, B, A);

    public static bool operator ==(Color? left, Color? right) => Equals(left, right);

    public static bool operator !=(Color? left, Color? right) => !Equals(left, right);

    #endregion

    public override string ToString() => Hex;
}
