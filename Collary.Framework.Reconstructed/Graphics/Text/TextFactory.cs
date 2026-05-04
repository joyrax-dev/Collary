using Collary.Framework.Core;

namespace Collary.Framework.Graphics.Text;

/// <summary>
/// Factory for creating text textures from fonts.
/// </summary>
public sealed class TextFactory
{
    private readonly Renderer _renderer;

    /// <summary>
    /// Gets or sets the font used for text rendering.
    /// </summary>
    public Font? Font { get; set; }

    /// <summary>
    /// Gets or sets whether to wrap text.
    /// </summary>
    public bool IsWrapped { get; set; }

    /// <summary>
    /// Gets or sets the wrap length in pixels.
    /// </summary>
    public uint WrapLength { get; set; } = 0;

    /// <summary>
    /// Gets or sets the text rendering type.
    /// </summary>
    public DrawTextType RenderType { get; set; } = DrawTextType.Solid;

    /// <summary>
    /// Gets or sets the text encoding.
    /// </summary>
    public EncodingType Encoding { get; set; } = EncodingType.Default;

    /// <summary>
    /// Gets or sets the foreground color.
    /// </summary>
    public Color Foreground { get; set; } = Color.White;

    /// <summary>
    /// Gets or sets the background color (used in Shaded mode).
    /// </summary>
    public Color Background { get; set; } = Color.Transparent;

    /// <summary>
    /// Initializes a new instance of the <see cref="TextFactory"/> class.
    /// </summary>
    public TextFactory(Renderer renderer, Font font)
    {
        _renderer = renderer;
        Font = font;
    }

    /// <summary>
    /// Creates a texture from the specified text.
    /// </summary>
    public Texture Create(string text)
    {
        if (Font == null)
            throw new InvalidOperationException("Font is not set");

        var surface = CreateSurface(text);
        var textureHandle = Native.SDL.SDL.SDL_CreateTextureFromSurface(_renderer.Handle, surface);
        Native.SDL.SDL.SDL_FreeSurface(surface);

        if (textureHandle == nint.Zero)
            throw new TextureCreationException();

        return new Texture(textureHandle);
    }

    private nint CreateSurface(string text)
    {
        return IsWrapped ? CreateWrappedSurface(text) : CreateSurfaceInternal(text);
    }

    private nint CreateWrappedSurface(string text) => Encoding switch
    {
        EncodingType.Utf8 => RenderType switch
        {
            DrawTextType.Solid => Native.SDL.TTF.TTF_RenderUTF8_Solid_Wrapped(Font!.Handle, text, Foreground.SdlColor, WrapLength),
            DrawTextType.Shaded => Native.SDL.TTF.TTF_RenderUTF8_Shaded_Wrapped(Font!.Handle, text, Foreground.SdlColor, Background.SdlColor, WrapLength),
            DrawTextType.Blended => Native.SDL.TTF.TTF_RenderUTF8_Blended_Wrapped(Font!.Handle, text, Foreground.SdlColor, WrapLength),
            _ => throw new ArgumentOutOfRangeException()
        },
        EncodingType.Unicode => RenderType switch
        {
            DrawTextType.Solid => Native.SDL.TTF.TTF_RenderUNICODE_Solid_Wrapped(Font!.Handle, text, Foreground.SdlColor, WrapLength),
            DrawTextType.Shaded => Native.SDL.TTF.TTF_RenderUNICODE_Shaded_Wrapped(Font!.Handle, text, Foreground.SdlColor, Background.SdlColor, WrapLength),
            DrawTextType.Blended => Native.SDL.TTF.TTF_RenderUNICODE_Blended_Wrapped(Font!.Handle, text, Foreground.SdlColor, WrapLength),
            _ => throw new ArgumentOutOfRangeException()
        },
        _ => RenderType switch
        {
            DrawTextType.Solid => Native.SDL.TTF.TTF_RenderText_Solid_Wrapped(Font!.Handle, text, Foreground.SdlColor, WrapLength),
            DrawTextType.Shaded => Native.SDL.TTF.TTF_RenderText_Shaded_Wrapped(Font!.Handle, text, Foreground.SdlColor, Background.SdlColor, WrapLength),
            DrawTextType.Blended => Native.SDL.TTF.TTF_RenderText_Blended_Wrapped(Font!.Handle, text, Foreground.SdlColor, WrapLength),
            _ => throw new ArgumentOutOfRangeException()
        }
    };

    private nint CreateSurfaceInternal(string text) => Encoding switch
    {
        EncodingType.Utf8 => RenderType switch
        {
            DrawTextType.Solid => Native.SDL.TTF.TTF_RenderUTF8_Solid(Font!.Handle, text, Foreground.SdlColor),
            DrawTextType.Shaded => Native.SDL.TTF.TTF_RenderUTF8_Shaded(Font!.Handle, text, Foreground.SdlColor, Background.SdlColor),
            DrawTextType.Blended => Native.SDL.TTF.TTF_RenderUTF8_Blended(Font!.Handle, text, Foreground.SdlColor),
            _ => throw new ArgumentOutOfRangeException()
        },
        EncodingType.Unicode => RenderType switch
        {
            DrawTextType.Solid => Native.SDL.TTF.TTF_RenderUNICODE_Solid(Font!.Handle, text, Foreground.SdlColor),
            DrawTextType.Shaded => Native.SDL.TTF.TTF_RenderUNICODE_Shaded(Font!.Handle, text, Foreground.SdlColor, Background.SdlColor),
            DrawTextType.Blended => Native.SDL.TTF.TTF_RenderUNICODE_Blended(Font!.Handle, text, Foreground.SdlColor),
            _ => throw new ArgumentOutOfRangeException()
        },
        _ => RenderType switch
        {
            DrawTextType.Solid => Native.SDL.TTF.TTF_RenderText_Solid(Font!.Handle, text, Foreground.SdlColor),
            DrawTextType.Shaded => Native.SDL.TTF.TTF_RenderText_Shaded(Font!.Handle, text, Foreground.SdlColor, Background.SdlColor),
            DrawTextType.Blended => Native.SDL.TTF.TTF_RenderText_Blended(Font!.Handle, text, Foreground.SdlColor),
            _ => throw new ArgumentOutOfRangeException()
        }
    };
}
