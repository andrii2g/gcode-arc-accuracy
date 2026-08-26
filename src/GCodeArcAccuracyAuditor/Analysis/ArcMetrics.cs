namespace GCodeArcAccuracyAuditor.Analysis;

public sealed record ArcMetrics(
    double Radius,
    double StartRadius,
    double EndRadius,
    double RadiusMismatch,
    double RelativeRadiusMismatch,
    double SweepRadians,
    double SweepDegrees,
    double ArcLength,
    double ChordLength,
    int SegmentCount,
    double MaximumSegmentLength,
    double MaximumChordDeviation,
    double PolylineLength,
    double LengthLoss);
