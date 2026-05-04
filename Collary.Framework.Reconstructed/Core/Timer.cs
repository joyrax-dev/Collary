namespace Collary.Framework.Core;

/// <summary>
/// High-resolution timer based on SDL performance counter.
/// </summary>
public sealed class Timer
{
    private ulong _startTicks;
    private ulong _pausedTicks;
    private bool _isStarted;
    private bool _isPaused;

    /// <summary>
    /// Gets the current tick count.
    /// </summary>
    public ulong Ticks
    {
        get
        {
            if (!_isStarted)
                return 0;

            return _isPaused ? _pausedTicks : Native.SDL.SDL.GetTicks64() - _startTicks;
        }
    }

    /// <summary>
    /// Gets the elapsed time in seconds.
    /// </summary>
    public float ElapsedSeconds => Ticks / 1000.0f;

    /// <summary>
    /// Starts the timer.
    /// </summary>
    public void Start()
    {
        _isStarted = true;
        _isPaused = false;
        _pausedTicks = 0;
        _startTicks = Native.SDL.SDL.GetTicks64();
    }

    /// <summary>
    /// Stops and resets the timer.
    /// </summary>
    public void Stop()
    {
        _isStarted = false;
        _isPaused = false;
        _pausedTicks = 0;
        _startTicks = 0;
    }

    /// <summary>
    /// Pauses the timer.
    /// </summary>
    public void Pause()
    {
        if (_isStarted && !_isPaused)
        {
            _isPaused = true;
            _pausedTicks = Native.SDL.SDL.GetTicks64() - _startTicks;
            _startTicks = 0;
        }
    }

    /// <summary>
    /// Resumes a paused timer.
    /// </summary>
    public void Resume()
    {
        if (_isStarted && _isPaused)
        {
            _isPaused = false;
            _startTicks = Native.SDL.SDL.GetTicks64() - _pausedTicks;
            _pausedTicks = 0;
        }
    }
}
