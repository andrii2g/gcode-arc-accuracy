using GCodeArcAccuracyAuditor.GCode;
using GCodeArcAccuracyAuditor.Geometry;

namespace GCodeArcAccuracyAuditor.Analysis;

public sealed record ArcAuditResult(
    MotionCommand Source,
    ArcGeometry? Geometry,
    ArcApproximation? Approximation,
    ArcMetrics? Metrics,
    IReadOnlyList<AuditDiagnostic> Diagnostics)
{
    public bool IsValid => Geometry is not null && Approximation is not null && Metrics is not null;
}
