namespace GCodeArcAccuracyAuditor.Geometry;

public sealed record ArcGeometry(
    Point2 Start,
    Point2 End,
    Point2 Center,
    double StartRadius,
    double EndRadius,
    double Radius,
    double StartAngleRadians,
    double EndAngleRadians,
    double SweepRadians,
    ArcDirection Direction,
    ArcDefinitionKind DefinitionKind,
    bool IsFullCircle)
{
    public double ArcLength => Radius * SweepRadians;
}
