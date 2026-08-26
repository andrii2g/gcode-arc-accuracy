using GCodeArcAccuracyAuditor.GCode;
using GCodeArcAccuracyAuditor.Geometry;

namespace GCodeArcAccuracyAuditor.Analysis;

public sealed class ArcAnalyzer
{
    private readonly ArcBuilder builder;
    private readonly ArcSegmenter segmenter;

    public ArcAnalyzer(ArcBuilder? builder = null, ArcSegmenter? segmenter = null)
    {
        this.builder = builder ?? new ArcBuilder();
        this.segmenter = segmenter ?? new ArcSegmenter();
    }

    public ArcAuditResult Analyze(MotionCommand command, AuditOptions options)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(options);
        if (!command.IsSupportedPlane)
        {
            return Invalid(command, new AuditDiagnostic(
                DiagnosticCode.UnsupportedPlane,
                DiagnosticSeverity.Warning,
                command.LineNumber,
                "Arc is in an unsupported plane; only G17/XY arcs are analyzed."));
        }

        ArcBuildResult build = builder.Build(command);
        if (!build.IsValid)
        {
            return Invalid(command, build.Issues.Select(issue => MapIssue(command, issue)).ToArray());
        }

        ArcGeometry arc = build.Arc!;
        ArcApproximation approximation = segmenter.Approximate(arc, options.Approximation);
        double radiusMismatch = Math.Abs(arc.StartRadius - arc.EndRadius);
        double relativeMismatch = arc.Radius > 0 ? radiusMismatch / arc.Radius : 0;
        double lengthLoss = arc.ArcLength - approximation.PolylineLength;
        if (lengthLoss < 0 && Math.Abs(lengthLoss) <= GeometryMath.GeometryEpsilon)
        {
            lengthLoss = 0;
        }

        ArcMetrics metrics = new(
            arc.Radius,
            arc.StartRadius,
            arc.EndRadius,
            radiusMismatch,
            relativeMismatch,
            arc.SweepRadians,
            arc.SweepRadians * 180 / Math.PI,
            arc.ArcLength,
            GeometryMath.Distance(arc.Start, arc.End),
            approximation.SegmentCount,
            approximation.MaximumSegmentLength,
            approximation.MaximumChordDeviation,
            approximation.PolylineLength,
            lengthLoss);
        List<AuditDiagnostic> diagnostics = [];

        if (radiusMismatch > GeometryMath.GeometryEpsilon)
        {
            diagnostics.Add(Diagnostic(command, DiagnosticCode.RadiusMismatch, DiagnosticSeverity.Info,
                "Arc endpoints have different center radii.", ("startRadius", arc.StartRadius), ("endRadius", arc.EndRadius), ("mismatch", radiusMismatch)));
        }

        if (radiusMismatch > options.RadiusTolerance)
        {
            diagnostics.Add(Diagnostic(command, DiagnosticCode.RadiusToleranceExceeded, DiagnosticSeverity.Warning,
                "Radius mismatch exceeds the configured tolerance.", ("mismatch", radiusMismatch), ("limit", options.RadiusTolerance)));
        }

        if (metrics.SweepDegrees < options.TinySweepDegrees)
        {
            diagnostics.Add(Diagnostic(command, DiagnosticCode.TinySweep, DiagnosticSeverity.Warning,
                "Arc sweep is below the configured tiny-sweep threshold.", ("sweepDegrees", metrics.SweepDegrees), ("limit", options.TinySweepDegrees)));
        }

        if (arc.Radius > options.HugeRadius && metrics.SweepDegrees < options.TinySweepDegrees)
        {
            diagnostics.Add(Diagnostic(command, DiagnosticCode.HugeRadiusTinyArc, DiagnosticSeverity.Warning,
                "A very large radius is combined with a tiny sweep.", ("radius", arc.Radius), ("sweepDegrees", metrics.SweepDegrees)));
        }

        if (approximation.MaximumChordDeviation > options.MaximumAllowedChordError + GeometryMath.GeometryEpsilon)
        {
            diagnostics.Add(Diagnostic(command, DiagnosticCode.ChordErrorExceeded, DiagnosticSeverity.Warning,
                "Maximum chordal deviation exceeds the policy threshold.", ("deviation", approximation.MaximumChordDeviation), ("limit", options.MaximumAllowedChordError)));
        }

        return new ArcAuditResult(command, arc, approximation, metrics, diagnostics);
    }

    private static ArcAuditResult Invalid(MotionCommand command, params AuditDiagnostic[] diagnostics) =>
        new(command, null, null, null, diagnostics);

    private static AuditDiagnostic MapIssue(MotionCommand command, ArcBuildIssue issue) => issue switch
    {
        ArcBuildIssue.MixedDefinition => new(DiagnosticCode.MixedArcDefinition, DiagnosticSeverity.Error, command.LineNumber, "Arc uses both I/J and R definitions."),
        ArcBuildIssue.ImpossibleRadius => new(DiagnosticCode.ImpossibleRadiusArc, DiagnosticSeverity.Error, command.LineNumber, "The endpoint chord is longer than the diameter specified by R."),
        ArcBuildIssue.ZeroRadius => new(DiagnosticCode.ZeroRadius, DiagnosticSeverity.Error, command.LineNumber, "Arc radius is zero or numerically indistinguishable from zero."),
        ArcBuildIssue.InvalidFullCircle => new(DiagnosticCode.InvalidFullCircle, DiagnosticSeverity.Error, command.LineNumber, "Full-circle arc syntax does not define a unique, non-zero circle."),
        ArcBuildIssue.MissingDefinition => new(DiagnosticCode.InvalidFullCircle, DiagnosticSeverity.Error, command.LineNumber, "Arc has neither an I/J center offset nor an R radius."),
        ArcBuildIssue.AmbiguousRadius => new(DiagnosticCode.ImpossibleRadiusArc, DiagnosticSeverity.Error, command.LineNumber, "Signed-R semantics did not select one unique center."),
        _ => throw new ArgumentOutOfRangeException(nameof(issue)),
    };

    private static AuditDiagnostic Diagnostic(
        MotionCommand command,
        DiagnosticCode code,
        DiagnosticSeverity severity,
        string message,
        params (string Name, double Value)[] details) =>
        new(code, severity, command.LineNumber, message, details.ToDictionary(detail => detail.Name, detail => detail.Value, StringComparer.Ordinal));
}
