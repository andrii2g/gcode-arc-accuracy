namespace GCodeArcAccuracyAuditor.Geometry;

public enum ApproximationMode
{
    FixedSegmentCount,
    MaximumSegmentLength,
    MaximumChordError,
}

public readonly record struct ApproximationRequest(ApproximationMode Mode, double Value)
{
    public static ApproximationRequest Segments(int count) => new(ApproximationMode.FixedSegmentCount, count);

    public static ApproximationRequest SegmentLength(double millimetres) => new(ApproximationMode.MaximumSegmentLength, millimetres);

    public static ApproximationRequest ChordError(double millimetres) => new(ApproximationMode.MaximumChordError, millimetres);
}
public readonly record struct ChordDeviationMarker(Point2 ChordMidpoint, Point2 ArcMidpoint);


public sealed record ArcApproximation(
    IReadOnlyList<Point2> Points,
    IReadOnlyList<ArcSegment> Segments,
    ApproximationRequest Request,
    int SegmentCount,
    double PolylineLength,
    double MaximumSegmentLength,
    double MaximumChordDeviation,
    ChordDeviationMarker MaximumDeviationMarker);
