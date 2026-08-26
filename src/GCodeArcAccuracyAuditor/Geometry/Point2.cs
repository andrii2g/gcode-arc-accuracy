namespace GCodeArcAccuracyAuditor.Geometry;

public readonly record struct Point2(double X, double Y)
{
    public static Vector2 operator -(Point2 left, Point2 right) =>
        new(left.X - right.X, left.Y - right.Y);

    public static Point2 operator +(Point2 point, Vector2 vector) =>
        new(point.X + vector.X, point.Y + vector.Y);

    public static Point2 operator -(Point2 point, Vector2 vector) =>
        new(point.X - vector.X, point.Y - vector.Y);
}
