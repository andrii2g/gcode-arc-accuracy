using System.Xml.Linq;
using GCodeArcAccuracyAuditor.Analysis;
using GCodeArcAccuracyAuditor.Geometry;
using GCodeArcAccuracyAuditor.IO;
using GCodeArcAccuracyAuditor.Reporting.Svg;

namespace GCodeArcAccuracyAuditor.Tests.Reporting;

public sealed class SvgReportWriterTests
{
    [Fact]
    public void OverviewIsValidSelfContainedSvgWithRequiredPanels()
    {
        AuditReport report = CreateReport("sample & arcs.gcode");
        string svg = new SvgReportWriter().Generate(report, 0.05);

        XDocument document = XDocument.Parse(svg);
        Assert.Equal("svg", document.Root?.Name.LocalName);
        Assert.Equal("0 0 1200 900", document.Root?.Attribute("viewBox")?.Value);
        Assert.Contains("Radius distribution", svg, StringComparison.Ordinal);
        Assert.Contains("Chord-error distribution", svg, StringComparison.Ordinal);
        Assert.Contains("Source-line timeline", svg, StringComparison.Ordinal);
        Assert.Contains("sample &amp; arcs.gcode", svg, StringComparison.Ordinal);
        Assert.DoesNotContain("NaN", svg, StringComparison.Ordinal);
        Assert.DoesNotContain("Infinity", svg, StringComparison.Ordinal);
    }

    [Fact]
    public void WorstArcShowsGeometryMarkersChordsAndDeviation()
    {
        ArcAuditResult worst = Assert.IsType<ArcAuditResult>(CreateReport("sample.gcode").Summary.WorstArc);
        string svg = new SvgWorstArcWriter().Generate(worst);

        XDocument.Parse(svg);
        Assert.Contains("class=\"arc\"", svg, StringComparison.Ordinal);
        Assert.Contains("class=\"chord\"", svg, StringComparison.Ordinal);
        Assert.Contains("class=\"center\"", svg, StringComparison.Ordinal);
        Assert.Contains("class=\"start\"", svg, StringComparison.Ordinal);
        Assert.Contains("class=\"end\"", svg, StringComparison.Ordinal);
        Assert.Contains("class=\"deviation\"", svg, StringComparison.Ordinal);
        Assert.DoesNotContain("NaN", svg, StringComparison.Ordinal);
        Assert.DoesNotContain("Infinity", svg, StringComparison.Ordinal);
    }

    private static AuditReport CreateReport(string path)
    {
        AuditOptions options = new()
        {
            Approximation = ApproximationRequest.Segments(4),
            MaximumAllowedChordError = 1,
        };
        return new AuditRunner().Run(path,
            [new SourceLine(1, "G0 X10"), new SourceLine(2, "G3 X0 Y10 I-10 J0")], options);
    }
}
