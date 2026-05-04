namespace Collary.Framework.Graphics.Text;

/// <summary>
/// Text rendering quality modes.
/// </summary>
public enum DrawTextType
{
    /// <summary>
    /// Fastest, lowest quality. No anti-aliasing.
    /// </summary>
    Solid,

    /// <summary>
    /// Medium speed and quality with background color.
    /// </summary>
    Shaded,

    /// <summary>
    /// Slowest, highest quality with alpha blending.
    /// </summary>
    Blended
}

/// <summary>
/// Text encoding types.
/// </summary>
public enum EncodingType
{
    Default,
    Utf8,
    Unicode
}

/// <summary>
/// Font hinting modes for better text rendering.
/// </summary>
public enum FontHinting
{
    Normal = Native.SDL.TTF.TTF_HINTING_NORMAL,
    Light = Native.SDL.TTF.TTF_HINTING_LIGHT,
    LightSubpixel = Native.SDL.TTF.TTF_HINTING_LIGHT_SUBPIXEL,
    Mono = Native.SDL.TTF.TTF_HINTING_MONO,
    None = Native.SDL.TTF.TTF_HINTING_NONE
}

/// <summary>
/// Font style flags (can be combined).
/// </summary>
[Flags]
public enum FontStyle
{
    Normal = Native.SDL.TTF.TTF_STYLE_NORMAL,
    Bold = Native.SDL.TTF.TTF_STYLE_BOLD,
    Italic = Native.SDL.TTF.TTF_STYLE_ITALIC,
    Underline = Native.SDL.TTF.TTF_STYLE_UNDERLINE,
    Strikethrough = Native.SDL.TTF.TTF_STYLE_STRIKETHROUGH
}
