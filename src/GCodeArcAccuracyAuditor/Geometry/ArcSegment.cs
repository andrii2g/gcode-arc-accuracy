namespace GCodeArcAccuracyAuditor.Geometry;

public readonly record struct ArcSegment(Point2 Start, Point2 End)
{
    public double Length => GeometryMath.Distance(Start, End);
}
