namespace Collary.Framework.Core;

/// <summary>
/// Extension methods for the framework.
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Converts a boolean value to SDL_bool.
    /// </summary>
    public static Native.SDL.SDL.SDL_bool ToSdlBool(this bool value) 
        => value ? Native.SDL.SDL.SDL_bool.SDL_TRUE : Native.SDL.SDL.SDL.SDL_bool.SDL_FALSE;
}
