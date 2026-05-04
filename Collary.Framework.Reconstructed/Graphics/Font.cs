using Collary.Framework.Core;
using Collary.Framework.Graphics.Text;

namespace Collary.Framework.Graphics;

/// <summary>
/// Represents a TrueType font for text rendering.
/// </summary>
public sealed class Font : IDisposable
{
    private readonly nint _handle;
    private int _fontSize;
    private bool _disposed;

    /// <summary>
    /// Default font size in points.
    /// </summary>
    public static int DefaultPointSize { get; set; } = 16;

    private static bool _isInitialized;
    private static int _fontCount;

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="Font"/> class.
    /// </summary>
    public Font(string path, int pointSize)
    {
        EnsureTtfInitialized();
        _handle = OpenFontHandle(path, pointSize);
        _fontSize = pointSize;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Font"/> class with default size.
    /// </summary>
    public Font(string path) : this(path, DefaultPointSize) { }

    private static nint OpenFontHandle(string path, int pointSize)
    {
        var handle = Native.SDL.TTF.TTF_OpenFont(path, pointSize);
        if (handle == nint.Zero)
            throw new OpenFontException(path);
        
        _fontCount++;
        return handle;
    }

    private static void EnsureTtfInitialized()
    {
        if (!_isInitialized)
        {
            if (Native.SDL.TTF.TTF_Init() != 0)
                throw new TtfInitializationException();
            _isInitialized = true;
        }
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the font size in points.
    /// </summary>
    public int PointSize
    {
        get => _fontSize;
        set
        {
            Native.SDL.TTF.TTF_SetFontSize(_handle, value);
            _fontSize = value;
        }
    }

    /// <summary>
    /// Gets the height of the font in pixels.
    /// </summary>
    public int Height => Native.SDL.TTF.TTF_FontHeight(_handle);

    /// <summary>
    /// Gets or sets the font style.
    /// </summary>
    public FontStyle Style
    {
        get => (FontStyle)Native.SDL.TTF.TTF_GetFontStyle(_handle);
        set => Native.SDL.TTF.TTF_SetFontStyle(_handle, (int)value);
    }

    /// <summary>
    /// Gets or sets the outline thickness.
    /// </summary>
    public int Outline
    {
        get => Native.SDL.TTF.TTF_GetFontOutline(_handle);
        set => Native.SDL.TTF.TTF_SetFontOutline(_handle, value);
    }

    /// <summary>
    /// Gets or sets the font hinting mode.
    /// </summary>
    public FontHinting Hinting
    {
        get => (FontHinting)Native.SDL.TTF.TTF_GetFontHinting(_handle);
        set => Native.SDL.TTF.TTF_SetFontHinting(_handle, (int)value);
    }

    /// <summary>
    /// Gets the font family name.
    /// </summary>
    public string FamilyName => Native.SDL.TTF.TTF_FontFaceFamilyName(_handle) ?? "Unknown";

    #endregion

    #region Methods

    /// <summary>
    /// Measures the size of rendered text.
    /// </summary>
    public Vector2i MeasureText(string text, EncodingType encoding = EncodingType.Default)
    {
        int w, h;
        switch (encoding)
        {
            case EncodingType.Utf8:
                Native.SDL.TTF.TTF_SizeUTF8(_handle, text, out w, out h);
                break;
            case EncodingType.Unicode:
                Native.SDL.TTF.TTF_SizeUNICODE(_handle, text, out w, out h);
                break;
            default:
                Native.SDL.TTF.TTF_SizeText(_handle, text, out w, out h);
                break;
        }
        return new Vector2i(w, h);
    }

    #endregion

    #region IDisposable

    public void Dispose()
    {
        if (!_disposed)
        {
            Native.SDL.TTF.TTF_CloseFont(_handle);
            _fontCount--;
            
            if (_fontCount <= 0)
            {
                Native.SDL.TTF.TTF_Quit();
                _isInitialized = false;
            }
            
            _disposed = true;
        }
        GC.SuppressFinalize(this);
    }

    ~Font() => Dispose();

    #endregion
}
