using GCodeArcAccuracyAuditor.Geometry;

namespace GCodeArcAccuracyAuditor.Analysis;

public sealed record AuditOptions
{
    public ApproximationRequest Approximation { get; init; } = ApproximationRequest.SegmentLength(0.5);

    public double RadiusTolerance { get; init; } = 0.01;

    public double TinySweepDegrees { get; init; } = 0.05;

    public double HugeRadius { get; init; } = 10_000;

    public double MaximumAllowedChordError { get; init; } = 0.05;
}
