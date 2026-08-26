using GCodeArcAccuracyAuditor.Analysis;
using GCodeArcAccuracyAuditor.Geometry;

namespace GCodeArcAccuracyAuditor.Tests.Integration;

public sealed class SampleFileAuditTests
{
    [Fact]
    public void ValidSampleAuditsWithoutInvalidGeometry()
    {
        AuditReport report = RunSample("valid-arcs.gcode");

        Assert.Equal(4, report.Summary.TotalArcCount);
        Assert.Equal(4, report.Summary.ValidArcCount);
        Assert.Equal(0, report.Summary.InvalidArcCount);
        Assert.Equal(0, report.Summary.ErrorCount);
        Assert.True(report.Summary.TotalTrueArcLength > 0);
    }

    [Fact]
    public void FullCircleSampleProducesTwoCompleteCircles()
    {
        AuditReport report = RunSample("full-circle.gcode");

        Assert.All(report.ArcResults, result => Assert.True(result.Geometry?.IsFullCircle));
        Assert.Equal(40 * Math.PI, report.Summary.TotalTrueArcLength, 9);
    }

    [Fact]
    public void SuspiciousSampleProducesStableRequiredDiagnostics()
    {
        AuditReport report = RunSample("suspicious-arcs.gcode");
        DiagnosticCode[] codes = report.ArcResults.SelectMany(result => result.Diagnostics).Select(diagnostic => diagnostic.Code).ToArray();

        Assert.Contains(DiagnosticCode.RadiusMismatch, codes);
        Assert.Contains(DiagnosticCode.RadiusToleranceExceeded, codes);
        Assert.Contains(DiagnosticCode.ImpossibleRadiusArc, codes);
        Assert.Contains(DiagnosticCode.ZeroRadius, codes);
        Assert.Contains(DiagnosticCode.MixedArcDefinition, codes);
        Assert.Contains(DiagnosticCode.HugeRadiusTinyArc, codes);
    }

    [Fact]
    public void UnsupportedPlaneSampleSkipsOnlyAffectedArc()
    {
        AuditReport report = RunSample("unsupported-plane.gcode");

        Assert.Equal(1, report.Summary.InvalidArcCount);
        Assert.Equal(1, report.Summary.ValidArcCount);
        Assert.Contains(report.ArcResults[0].Diagnostics, diagnostic => diagnostic.Code == DiagnosticCode.UnsupportedPlane);
    }

    private static AuditReport RunSample(string name)
    {
        string path = FindRepositoryFile("samples", name);
        return new AuditRunner().RunFile(path, new AuditOptions
        {
            Approximation = ApproximationRequest.SegmentLength(0.5),
            MaximumAllowedChordError = 0.05,
        });
    }

    private static string FindRepositoryFile(params string[] parts)
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            string candidate = Path.Combine([directory.FullName, .. parts]);
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        throw new FileNotFoundException($"Could not locate repository file: {Path.Combine(parts)}");
    }
}
