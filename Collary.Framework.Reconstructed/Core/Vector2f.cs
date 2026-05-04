namespace Collary.Framework.Core;

/// <summary>
/// Represents a 2D vector with floating-point components.
/// </summary>
[System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
public struct Vector2f : IEquatable<Vector2f>
{
    public float X;
    public float Y;

    /// <summary>
    /// Initializes a new instance of the <see cref="Vector2f"/> struct.
    /// </summary>
    public Vector2f(float x, float y)
    {
        X = x;
        Y = y;
    }

    #region Operators

    public static Vector2f operator -(Vector2f v) => new(-v.X, -v.Y);

    public static Vector2f operator -(Vector2f v1, Vector2f v2) => new(v1.X - v2.X, v1.Y - v2.Y);

    public static Vector2f operator +(Vector2f v1, Vector2f v2) => new(v1.X + v2.X, v1.Y + v2.Y);

    public static Vector2f operator *(Vector2f v, float scalar) => new(v.X * scalar, v.Y * scalar);

    public static Vector2f operator *(float scalar, Vector2f v) => new(v.X * scalar, v.Y * scalar);

    public static Vector2f operator /(Vector2f v, float scalar) => new(v.X / scalar, v.Y / scalar);

    public static bool operator ==(Vector2f left, Vector2f right) => left.Equals(right);

    public static bool operator !=(Vector2f left, Vector2f right) => !left.Equals(right);

    public static explicit operator Vector2i(Vector2f v) => new((int)v.X, (int)v.Y);

    public static explicit operator Vector2u(Vector2f v) => new((uint)v.X, (uint)v.Y);

    #endregion

    #region Object Overrides

    public override string ToString() => $"[Vector2f] X({X}) Y({Y})";

    public override bool Equals(object? obj) => obj is Vector2f other && Equals(other);

    public bool Equals(Vector2f other) => X == other.X && Y == other.Y;

    public override int GetHashCode() => HashCode.Combine(X, Y);

    #endregion
}
