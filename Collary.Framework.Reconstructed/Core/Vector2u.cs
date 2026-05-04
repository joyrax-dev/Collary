namespace Collary.Framework.Core;

/// <summary>
/// Represents a 2D vector with unsigned integer components.
/// </summary>
[System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
public struct Vector2u : IEquatable<Vector2u>
{
    public uint X;
    public uint Y;

    /// <summary>
    /// Initializes a new instance of the <see cref="Vector2u"/> struct.
    /// </summary>
    public Vector2u(uint x, uint y)
    {
        X = x;
        Y = y;
    }

    #region Operators

    public static bool operator ==(Vector2u left, Vector2u right) => left.Equals(right);

    public static bool operator !=(Vector2u left, Vector2u right) => !left.Equals(right);

    public static explicit operator Vector2i(Vector2u v) => new((int)v.X, (int)v.Y);

    public static explicit operator Vector2f(Vector2u v) => new(v.X, v.Y);

    #endregion

    #region Object Overrides

    public override string ToString() => $"[Vector2u] X({X}) Y({Y})";

    public override bool Equals(object? obj) => obj is Vector2u other && Equals(other);

    public bool Equals(Vector2u other) => X == other.X && Y == other.Y;

    public override int GetHashCode() => HashCode.Combine(X, Y);

    #endregion
}
