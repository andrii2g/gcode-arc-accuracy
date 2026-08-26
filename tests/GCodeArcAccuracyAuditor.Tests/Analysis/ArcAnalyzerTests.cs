using GCodeArcAccuracyAuditor.Analysis;
using GCodeArcAccuracyAuditor.GCode;
using GCodeArcAccuracyAuditor.Geometry;

namespace GCodeArcAccuracyAuditor.Tests.Analysis;

public sealed class ArcAnalyzerTests
{
    [Fact]
    public void ComputesCompleteMetricsWithoutReportingRecalculation()
    {
        MotionCommand command = new(
            3, "G3 X0 Y10 I-10 J0", MotionType.ArcCounterClockwise,
            new Point2(10, 0), new Point2(0, 10), 0, 0, -10, 0, null, null, true);

        ArcAuditResult result = new ArcAnalyzer().Analyze(command, new AuditOptions
        {
            Approximation = ApproximationRequest.Segments(2),
            MaximumAllowedChordError = 10,
        });

        ArcMetrics metrics = Assert.IsType<ArcMetrics>(result.Metrics);
        Assert.Equal(10, metrics.Radius, 12);
        Assert.Equal(90, metrics.SweepDegrees, 12);
        Assert.Equal(5 * Math.PI, metrics.ArcLength, 12);
        Assert.Equal(2, metrics.SegmentCount);
        Assert.True(metrics.LengthLoss > 0);
    }
}
