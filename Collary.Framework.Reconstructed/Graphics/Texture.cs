using Collary.Framework.Core;

namespace Collary.Framework.Graphics;

/// <summary>
/// Represents a GPU texture for rendering.
/// </summary>
public sealed class Texture : IDisposable
{
    private readonly nint _handle;
    private bool _disposed;

    internal Texture(nint handle)
    {
        if (handle == nint.Zero)
            throw new ArgumentNullException(nameof(handle));
        _handle = handle;
    }

    internal Texture(int width, int height, Renderer renderer)
    {
        _handle = Native.SDL.SDL.SDL_CreateTexture(
            renderer.Handle,
            Native.SDL.SDL.SDL_PIXELFORMAT_RGBA8888,
            (int)Native.SDL.SDL.SDL_TextureAccess.SDL_TEXTUREACCESS_TARGET,
            width, height);

        if (_handle == nint.Zero)
            throw new TextureCreationException();
    }

    /// <summary>
    /// Gets the size of the texture.
    /// </summary>
    public Vector2i Size
    {
        get
        {
            Native.SDL.SDL.SDL_QueryTexture(_handle, out _, out _, out int w, out int h);
            return new Vector2i(w, h);
        }
    }

    internal nint Handle => _handle;

    public void Dispose()
    {
        if (!_disposed)
        {
            Native.SDL.SDL.SDL_DestroyTexture(_handle);
            _disposed = true;
        }
        GC.SuppressFinalize(this);
    }

    ~Texture() => Dispose();
}
