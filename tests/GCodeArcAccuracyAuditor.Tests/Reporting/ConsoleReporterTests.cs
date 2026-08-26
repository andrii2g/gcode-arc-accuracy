using System.Globalization;
using GCodeArcAccuracyAuditor.Analysis;
using GCodeArcAccuracyAuditor.Geometry;
using GCodeArcAccuracyAuditor.IO;
using GCodeArcAccuracyAuditor.Reporting;

namespace GCodeArcAccuracyAuditor.Tests.Reporting;

public sealed class ConsoleReporterTests
{
    [Fact]
    public void WritesDeterministicInvariantSummaryAndSourceDiagnostics()
    {
        AuditOptions options = new()
        {
            Approximation = ApproximationRequest.Segments(1),
            MaximumAllowedChordError = 0.01,
        };
        AuditReport report = new AuditRunner().Run("sample.gcode",
            [new SourceLine(1, "G0 X10"), new SourceLine(2, "G3 X0 Y10 I-10 J0 ; arc")], options);
        StringWriter writer = new(CultureInfo.GetCultureInfo("fr-FR"));
        new ConsoleReporter().Write(writer, report, options);
        string output = writer.ToString();
        Assert.Contains("G-code Arc Accuracy Auditor", output, StringComparison.Ordinal);
        Assert.Contains("Total true arc length:", output, StringComparison.Ordinal);
        Assert.Contains("15.708 mm", output, StringComparison.Ordinal);
        Assert.Contains("L2 ARC007 ChordErrorExceeded", output, StringComparison.Ordinal);
        Assert.Contains("source: G3 X0 Y10 I-10 J0 ; arc", output, StringComparison.Ordinal);
        Assert.DoesNotContain("15,708", output, StringComparison.Ordinal);
    }
}
