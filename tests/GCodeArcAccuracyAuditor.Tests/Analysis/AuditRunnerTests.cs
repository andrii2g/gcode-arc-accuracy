using GCodeArcAccuracyAuditor.Analysis;
using GCodeArcAccuracyAuditor.Geometry;
using GCodeArcAccuracyAuditor.IO;

namespace GCodeArcAccuracyAuditor.Tests.Analysis;

public sealed class AuditRunnerTests
{
    [Fact]
    public void AggregatesMotionAndArcResultsDeterministically()
    {
        SourceLine[] lines =
        [
            new(1, "G90"),
            new(2, "G0 X10 Y0"),
            new(3, "G3 X0 Y10 I-10 J0"),
            new(4, "G2 X10 Y0 I0 J-10"),
        ];

        AuditReport report = new AuditRunner().Run("memory.gcode", lines, new AuditOptions
        {
            Approximation = ApproximationRequest.Segments(4),
            MaximumAllowedChordError = 10,
        });

        Assert.Equal(3, report.Summary.MotionCommandCount);
        Assert.Equal(1, report.Summary.RapidCount);
        Assert.Equal(1, report.Summary.ClockwiseArcCount);
        Assert.Equal(1, report.Summary.CounterClockwiseArcCount);
        Assert.Equal(2, report.Summary.ValidArcCount);
        Assert.Equal(8, report.Summary.GeneratedSegmentCount);
        Assert.Equal(10 * Math.PI, report.Summary.TotalTrueArcLength, 10);
        Assert.Equal(3, report.Summary.WorstArc?.Source.LineNumber);
    }

    [Fact]
    public void UnsupportedArcIsUnanalysedButLaterG17ArcIsValid()
    {
        SourceLine[] lines =
        [
            new(1, "G18"),
            new(2, "G2 X10 Z5 I5"),
            new(3, "G17"),
            new(4, "G3 X20 Y0 I5"),
        ];

        AuditReport report = new AuditRunner().Run("planes.gcode", lines, new AuditOptions());

        Assert.Equal(1, report.Summary.InvalidArcCount);
        Assert.Equal(1, report.Summary.ValidArcCount);
        Assert.Equal(1, report.Summary.WarningCount);
    }
}
