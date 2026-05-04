using Collary.Framework.Core;

namespace Collary.Framework.Graphics;

/// <summary>
/// Exception thrown when renderer creation fails.
/// </summary>
[Serializable]
public sealed class RendererCreationException : CollaryException
{
    public RendererCreationException() 
        : base($"Renderer creation failed: {Native.SDL.SDL.SDL_GetError()}") { }
}

/// <summary>
/// Exception thrown when texture creation fails.
/// </summary>
[Serializable]
public sealed class TextureCreationException : CollaryException
{
    public TextureCreationException() 
        : base($"Texture creation failed: {Native.SDL.SDL.SDL_GetError()}") { }
}

/// <summary>
/// Exception thrown when font loading fails.
/// </summary>
[Serializable]
public sealed class OpenFontException : CollaryException
{
    public OpenFontException(string path) 
        : base($"Failed to open font '{path}': {Native.SDL.SDL.SDL_GetError()}") { }
}

/// <summary>
/// Exception thrown when TTF subsystem initialization fails.
/// </summary>
[Serializable]
public sealed class TtfInitializationException : CollaryException
{
    public TtfInitializationException() 
        : base($"TTF initialization failed: {Native.SDL.SDL.SDL_GetError()}") { }
}
