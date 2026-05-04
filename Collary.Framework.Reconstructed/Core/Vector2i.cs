namespace Collary.Framework.Core;

/// <summary>
/// Represents a 2D vector with integer components.
/// </summary>
[System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
public struct Vector2i : IEquatable<Vector2i>
{
    public int X;
    public int Y;

    /// <summary>
    /// Initializes a new instance of the <see cref="Vector2i"/> struct.
    /// </summary>
    public Vector2i(int x, int y)
    {
        X = x;
        Y = y;
    }

    #region Operators

    public static Vector2i operator -(Vector2i v) => new(-v.X, -v.Y);

    public static Vector2i operator -(Vector2i v1, Vector2i v2) => new(v1.X - v2.X, v1.Y - v2.Y);

    public static Vector2i operator +(Vector2i v1, Vector2i v2) => new(v1.X + v2.X, v1.Y + v2.Y);

    public static Vector2i operator *(Vector2i v, int scalar) => new(v.X * scalar, v.Y * scalar);

    public static Vector2i operator *(int scalar, Vector2i v) => new(v.X * scalar, v.Y * scalar);

    public static Vector2i operator /(Vector2i v, int scalar) => new(v.X / scalar, v.Y / scalar);

    public static bool operator ==(Vector2i left, Vector2i right) => left.Equals(right);

    public static bool operator !=(Vector2i left, Vector2i right) => !left.Equals(right);

    public static explicit operator Vector2f(Vector2i v) => new(v.X, v.Y);

    public static explicit operator Vector2u(Vector2i v) => new((uint)v.X, (uint)v.Y);

    #endregion

    #region Object Overrides

    public override string ToString() => $"[Vector2i] X({X}) Y({Y})";

    public override bool Equals(object? obj) => obj is Vector2i other && Equals(other);

    public bool Equals(Vector2i other) => X == other.X && Y == other.Y;

    public override int GetHashCode() => HashCode.Combine(X, Y);

    #endregion
}
