using GCodeArcAccuracyAuditor.Analysis;
using GCodeArcAccuracyAuditor.GCode;
using GCodeArcAccuracyAuditor.Geometry;

namespace GCodeArcAccuracyAuditor.Tests.Analysis;

public sealed class DiagnosticsTests
{
    private readonly ArcAnalyzer analyzer = new();

    [Fact]
    public void Arc001ReportsAnyNumericalRadiusMismatch()
    {
        ArcAuditResult result = Analyze(Ij(new Point2(10, 0), new Point2(0, 10.001), -10, 0));
        AssertCode(result, DiagnosticCode.RadiusMismatch);
    }

    [Fact]
    public void Arc002RejectsImpossibleRadiusArc()
    {
        ArcAuditResult result = Analyze(Radius(new Point2(0, 0), new Point2(30, 0), 10));
        AssertCode(result, DiagnosticCode.ImpossibleRadiusArc);
    }

    [Fact]
    public void Arc003RejectsZeroRadius()
    {
        ArcAuditResult result = Analyze(Ij(new Point2(0, 0), new Point2(1, 0), 0, 0));
        AssertCode(result, DiagnosticCode.ZeroRadius);
    }

    [Fact]
    public void Arc004ReportsTinySweep()
    {
        ArcAuditResult result = Analyze(TinyHugeArc(), new AuditOptions { HugeRadius = 100_000 });
        AssertCode(result, DiagnosticCode.TinySweep);
    }

    [Fact]
    public void Arc005ReportsHugeRadiusTinyArc()
    {
        ArcAuditResult result = Analyze(TinyHugeArc(), new AuditOptions { HugeRadius = 1_000 });
        AssertCode(result, DiagnosticCode.HugeRadiusTinyArc);
    }

    [Fact]
    public void Arc006ReportsConfiguredRadiusToleranceViolation()
    {
        ArcAuditResult result = Analyze(
            Ij(new Point2(10, 0), new Point2(0, 10.1), -10, 0),
            new AuditOptions { RadiusTolerance = 0.01 });
        AssertCode(result, DiagnosticCode.RadiusToleranceExceeded);
    }

    [Fact]
    public void Arc007ReportsChordErrorPolicyViolation()
    {
        ArcAuditResult result = Analyze(
            Ij(new Point2(10, 0), new Point2(0, 10), -10, 0),
            new AuditOptions { Approximation = ApproximationRequest.Segments(1), MaximumAllowedChordError = 0.01 });
        AssertCode(result, DiagnosticCode.ChordErrorExceeded);
    }

    [Fact]
    public void Arc008RejectsRadiusNotationFullCircle()
    {
        ArcAuditResult result = Analyze(Radius(new Point2(0, 0), new Point2(0, 0), 10));
        AssertCode(result, DiagnosticCode.InvalidFullCircle);
    }

    [Fact]
    public void Arc009SkipsUnsupportedPlane()
    {
        MotionCommand command = Ij(new Point2(0, 0), new Point2(10, 0), 5, 0) with { IsSupportedPlane = false };
        ArcAuditResult result = Analyze(command);
        AssertCode(result, DiagnosticCode.UnsupportedPlane);
        Assert.False(result.IsValid);
    }

    [Fact]
    public void Arc010RejectsMixedArcDefinition()
    {
        MotionCommand command = Ij(new Point2(0, 0), new Point2(10, 0), 5, 0) with { R = 5 };
        ArcAuditResult result = Analyze(command);
        AssertCode(result, DiagnosticCode.MixedArcDefinition);
    }

    private ArcAuditResult Analyze(MotionCommand command, AuditOptions? options = null) =>
        analyzer.Analyze(command, options ?? new AuditOptions());

    private static void AssertCode(ArcAuditResult result, DiagnosticCode code) =>
        Assert.Contains(result.Diagnostics, diagnostic => diagnostic.Code == code && diagnostic.LineNumber == 42);

    private static MotionCommand TinyHugeArc()
    {
        double angle = 0.01 * Math.PI / 180;
        return Ij(
            new Point2(10_000, 0),
            new Point2(10_000 * Math.Cos(angle), 10_000 * Math.Sin(angle)),
            -10_000,
            0,
            MotionType.ArcCounterClockwise);
    }

    private static MotionCommand Ij(
        Point2 start,
        Point2 end,
        double i,
        double j,
        MotionType motion = MotionType.ArcCounterClockwise) =>
        new(42, "G3 test", motion, start, end, 0, 0, i, j, null, null, true);

    private static MotionCommand Radius(Point2 start, Point2 end, double radius) =>
        new(42, "G2 test", MotionType.ArcClockwise, start, end, 0, 0, null, null, radius, null, true);
}
