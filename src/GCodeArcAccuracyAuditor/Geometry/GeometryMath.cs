namespace GCodeArcAccuracyAuditor.Geometry;

public static class GeometryMath
{
    public const double CoordinateEqualityEpsilon = 1e-9;
    public const double AngleEpsilon = 1e-12;
    public const double GeometryEpsilon = 1e-9;
    public const double TwoPi = 2 * Math.PI;

    public static double Distance(Point2 first, Point2 second) => (second - first).Length;

    public static Point2 Midpoint(Point2 first, Point2 second) =>
        new((first.X + second.X) / 2, (first.Y + second.Y) / 2);

    public static double NormalizeAngle(double angleRadians)
    {
        double normalized = angleRadians % TwoPi;
        return normalized < 0 ? normalized + TwoPi : normalized;
    }

    public static double Sweep(double startAngle, double endAngle, ArcDirection direction)
    {
        double sweep = direction == ArcDirection.CounterClockwise
            ? NormalizeAngle(endAngle - startAngle)
            : NormalizeAngle(startAngle - endAngle);

        return sweep <= AngleEpsilon ? TwoPi : sweep;
    }

    public static Point2 PointOnCircle(Point2 center, double radius, double angleRadians) =>
        new(
            center.X + (radius * Math.Cos(angleRadians)),
            center.Y + (radius * Math.Sin(angleRadians)));

    public static double Sagitta(double radius, double segmentAngleRadians) =>
        radius * (1 - Math.Cos(segmentAngleRadians / 2));

    public static bool NearlyEqual(double left, double right, double epsilon = GeometryEpsilon) =>
        Math.Abs(left - right) <= epsilon;

    public static bool NearlyEqual(Point2 left, Point2 right, double epsilon = CoordinateEqualityEpsilon) =>
        Distance(left, right) <= epsilon;
}
