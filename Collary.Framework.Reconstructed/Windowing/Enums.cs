namespace Collary.Framework.Windowing;

/// <summary>
/// Video backend context options.
/// </summary>
public enum VideoContext
{
    Default,
    OpenGL,
    Vulkan
}

/// <summary>
/// Window position presets.
/// </summary>
public enum WindowPosition : int
{
    Centered = Native.SDL.SDL.SDL_WINDOWPOS_CENTERED,
    Undefined = Native.SDL.SDL.SDL.SDL_WINDOWPOS_UNDEFINED
}

/// <summary>
/// Window state options.
/// </summary>
public enum WindowState
{
    Restore,
    Minimize,
    Maximize,
    Fullscreen
}

/// <summary>
/// Window type options.
/// </summary>
public enum WindowType
{
    Normal,
    Utility,
    Tooltip,
    PopupMenu
}
