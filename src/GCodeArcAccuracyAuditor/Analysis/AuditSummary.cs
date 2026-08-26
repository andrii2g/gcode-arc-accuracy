using GCodeArcAccuracyAuditor.GCode;

namespace GCodeArcAccuracyAuditor.Analysis;

public sealed record AuditSummary(
    int MotionCommandCount,
    int RapidCount,
    int LinearCount,
    int ClockwiseArcCount,
    int CounterClockwiseArcCount,
    int ValidArcCount,
    int InvalidArcCount,
    int GeneratedSegmentCount,
    double TotalTrueArcLength,
    double TotalPolylineLength,
    double TotalLengthLoss,
    double? MinimumRadius,
    double? MeanRadius,
    double? MaximumRadius,
    double MaximumRadiusMismatch,
    double MeanChordDeviation,
    double MaximumChordDeviation,
    int InfoCount,
    int WarningCount,
    int ErrorCount,
    IReadOnlyDictionary<DiagnosticCode, int> DiagnosticCounts,
    ArcAuditResult? WorstArc)
{
    public int TotalArcCount => ClockwiseArcCount + CounterClockwiseArcCount;

    public static AuditSummary Create(IReadOnlyList<MotionCommand> motions, IReadOnlyList<ArcAuditResult> arcs)
    {
        ArcAuditResult[] valid = arcs.Where(result => result.IsValid).ToArray();
        ArcMetrics[] metrics = valid.Select(result => result.Metrics!).ToArray();
        AuditDiagnostic[] diagnostics = arcs.SelectMany(result => result.Diagnostics).ToArray();
        ArcAuditResult? worst = valid
            .OrderByDescending(result => result.Metrics!.MaximumChordDeviation)
            .ThenBy(result => result.Source.LineNumber)
            .FirstOrDefault();

        return new AuditSummary(
            motions.Count,
            motions.Count(command => command.MotionType == MotionType.Rapid),
            motions.Count(command => command.MotionType == MotionType.Linear),
            motions.Count(command => command.MotionType == MotionType.ArcClockwise),
            motions.Count(command => command.MotionType == MotionType.ArcCounterClockwise),
            valid.Length,
            arcs.Count - valid.Length,
            metrics.Sum(metric => metric.SegmentCount),
            metrics.Sum(metric => metric.ArcLength),
            metrics.Sum(metric => metric.PolylineLength),
            metrics.Sum(metric => metric.LengthLoss),
            metrics.Length == 0 ? null : metrics.Min(metric => metric.Radius),
            metrics.Length == 0 ? null : metrics.Average(metric => metric.Radius),
            metrics.Length == 0 ? null : metrics.Max(metric => metric.Radius),
            metrics.Length == 0 ? 0 : metrics.Max(metric => metric.RadiusMismatch),
            metrics.Length == 0 ? 0 : metrics.Average(metric => metric.MaximumChordDeviation),
            metrics.Length == 0 ? 0 : metrics.Max(metric => metric.MaximumChordDeviation),
            diagnostics.Count(diagnostic => diagnostic.Severity == DiagnosticSeverity.Info),
            diagnostics.Count(diagnostic => diagnostic.Severity == DiagnosticSeverity.Warning),
            diagnostics.Count(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error),
            diagnostics.GroupBy(diagnostic => diagnostic.Code).ToDictionary(group => group.Key, group => group.Count()),
            worst);
    }
}
