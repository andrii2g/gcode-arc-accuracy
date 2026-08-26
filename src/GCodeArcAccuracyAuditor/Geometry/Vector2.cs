namespace GCodeArcAccuracyAuditor.Geometry;

public readonly record struct Vector2(double X, double Y)
{
    public double Length => Math.Sqrt((X * X) + (Y * Y));

    public Vector2 Normalize()
    {
        double length = Length;
        if (length <= GeometryMath.GeometryEpsilon)
        {
            throw new InvalidOperationException("A zero-length vector cannot be normalized.");
        }

        return this / length;
    }

    public Vector2 PerpendicularLeft() => new(-Y, X);

    public static Vector2 operator +(Vector2 left, Vector2 right) =>
        new(left.X + right.X, left.Y + right.Y);

    public static Vector2 operator -(Vector2 left, Vector2 right) =>
        new(left.X - right.X, left.Y - right.Y);

    public static Vector2 operator *(Vector2 vector, double scalar) =>
        new(vector.X * scalar, vector.Y * scalar);

    public static Vector2 operator /(Vector2 vector, double scalar) =>
        new(vector.X / scalar, vector.Y / scalar);
}
