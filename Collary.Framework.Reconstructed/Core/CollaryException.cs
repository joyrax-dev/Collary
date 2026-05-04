namespace Collary.Framework.Core;

/// <summary>
/// Base exception class for all Collary framework exceptions.
/// </summary>
public class CollaryException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CollaryException"/> class.
    /// </summary>
    public CollaryException() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="CollaryException"/> class with a specified error message.
    /// </summary>
    public CollaryException(string message) : base(message) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="CollaryException"/> class with a specified error message and inner exception.
    /// </summary>
    public CollaryException(string message, Exception innerException) : base(message, innerException) { }
}
