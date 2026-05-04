using Collary.Framework.Core;

namespace Collary.Framework.Windowing;

/// <summary>
/// Configuration options for window creation.
/// </summary>
public struct WindowContext
{
    /// <summary>
    /// Gets or sets the window opacity (0.0 to 1.0).
    /// </summary>
    public float Opacity { get; set; } = 1.0f;

    /// <summary>
    /// Gets or sets the maximum window size.
    /// </summary>
    public Vector2i MaximumSize { get; set; } = new(1920, 1080);

    /// <summary>
    /// Gets or sets the minimum window size.
    /// </summary>
    public Vector2i MinimumSize { get; set; } = new(300, 300);

    /// <summary>
    /// Gets or sets whether the window is resizable.
    /// </summary>
    public bool Resizable { get; set; } = true;

    /// <summary>
    /// Gets or sets whether the window starts hidden.
    /// </summary>
    public bool StartupHidden { get; set; }

    /// <summary>
    /// Gets or sets whether the window stays on top.
    /// </summary>
    public bool AlwaysOnTop { get; set; }

    /// <summary>
    /// Gets or sets whether the window is borderless.
    /// </summary>
    public bool Borderless { get; set; }

    /// <summary>
    /// Gets or sets whether the window is hidden from the taskbar.
    /// </summary>
    public bool SkipTaskbar { get; set; }

    /// <summary>
    /// Gets or sets the window type.
    /// </summary>
    public WindowType Type { get; set; } = WindowType.Normal;

    /// <summary>
    /// Gets or sets the initial window state.
    /// </summary>
    public WindowState State { get; set; } = WindowState.Restore;

    /// <summary>
    /// Gets or sets the video context.
    /// </summary>
    public VideoContext Video { get; set; } = VideoContext.Default;

    /// <summary>
    /// Gets the default window context configuration.
    /// </summary>
    public static WindowContext Default => new();
}
