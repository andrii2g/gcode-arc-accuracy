using System.Text;
using GCodeArcAccuracyAuditor.Analysis;
using GCodeArcAccuracyAuditor.Geometry;
using GCodeArcAccuracyAuditor.Reporting.Formatting;

namespace GCodeArcAccuracyAuditor.Reporting.Svg;

public sealed class SvgWorstArcWriter
{
    public void Write(string path, ArcAuditResult result) => SvgWriter.WriteFile(path, Generate(result));

    public string Generate(ArcAuditResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        if (!result.IsValid)
        {
            throw new ArgumentException("Worst-arc SVG requires a valid analyzed arc.", nameof(result));
        }

        ArcGeometry arc = result.Geometry!;
        ArcApproximation approximation = result.Approximation!;
        ArcMetrics metrics = result.Metrics!;
        double marginRadius = arc.Radius * 1.15;
        SvgScale xScale = new(arc.Center.X - marginRadius, arc.Center.X + marginRadius, 60, 680);
        SvgScale yScale = new(arc.Center.Y - marginRadius, arc.Center.Y + marginRadius, 680, 60);
        double centerX = xScale.Map(arc.Center.X);
        double centerY = yScale.Map(arc.Center.Y);
        double radiusPixels = Math.Abs(xScale.Map(arc.Center.X + arc.Radius) - centerX);

        StringBuilder svg = new();
        svg.Append("<?xml version=\"1.0\" encoding=\"UTF-8\"?>")
            .Append("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"1000\" height=\"760\" viewBox=\"0 0 1000 760\" role=\"img\" aria-label=\"Worst analyzed arc\">")
            .Append("<style>svg{background:#f8fafc;font-family:system-ui,sans-serif}.support{fill:none;stroke:#94a3b8;stroke-dasharray:5 5}.arc{fill:none;stroke:#2563eb;stroke-width:4}.chord{stroke:#f97316;stroke-width:1.5}.guide{stroke:#64748b;stroke-width:1}.deviation{stroke:#dc2626;stroke-width:3}.start{fill:#16a34a}.end{fill:#dc2626}.center{fill:#111827}.title{font-size:26px;font-weight:700}.label{font-size:15px;fill:#334155}</style>")
            .Append("<text class=\"title\" x=\"40\" y=\"40\">Worst valid arc - source line ").Append(result.Source.LineNumber).Append("</text>")
            .Append("<circle class=\"support\" cx=\"").Append(N(centerX)).Append("\" cy=\"").Append(N(centerY)).Append("\" r=\"").Append(N(radiusPixels)).Append("\"/>");

        AppendIntendedArc(svg, arc, xScale, yScale, radiusPixels);
        foreach (ArcSegment segment in approximation.Segments)
        {
            svg.Append("<line class=\"chord\" x1=\"").Append(N(xScale.Map(segment.Start.X))).Append("\" y1=\"").Append(N(yScale.Map(segment.Start.Y)))
                .Append("\" x2=\"").Append(N(xScale.Map(segment.End.X))).Append("\" y2=\"").Append(N(yScale.Map(segment.End.Y))).Append("\"/>");
        }

        svg.Append("<line class=\"guide\" x1=\"").Append(N(centerX)).Append("\" y1=\"").Append(N(centerY)).Append("\" x2=\"")
            .Append(N(xScale.Map(arc.Start.X))).Append("\" y2=\"").Append(N(yScale.Map(arc.Start.Y))).Append("\"/>");
        ChordDeviationMarker marker = approximation.MaximumDeviationMarker;
        svg.Append("<line class=\"deviation\" x1=\"").Append(N(xScale.Map(marker.ChordMidpoint.X))).Append("\" y1=\"").Append(N(yScale.Map(marker.ChordMidpoint.Y)))
            .Append("\" x2=\"").Append(N(xScale.Map(marker.ArcMidpoint.X))).Append("\" y2=\"").Append(N(yScale.Map(marker.ArcMidpoint.Y))).Append("\"/>");
        Marker(svg, "start", xScale.Map(arc.Start.X), yScale.Map(arc.Start.Y), "Start");
        Marker(svg, "end", xScale.Map(arc.End.X), yScale.Map(arc.End.Y), "End");
        Marker(svg, "center", centerX, centerY, "Center");

        svg.Append("<g class=\"label\" transform=\"translate(730 110)\">")
            .Append("<text y=\"0\">Line: ").Append(result.Source.LineNumber).Append("</text>")
            .Append("<text y=\"30\">Radius: ").Append(SvgWriter.Escape(MetricFormatter.Millimetres(metrics.Radius))).Append("</text>")
            .Append("<text y=\"60\">Sweep: ").Append(SvgWriter.Escape(MetricFormatter.Degrees(metrics.SweepDegrees))).Append("</text>")
            .Append("<text y=\"90\">Segments: ").Append(metrics.SegmentCount).Append("</text>")
            .Append("<text y=\"120\">Max deviation: ").Append(SvgWriter.Escape(MetricFormatter.Millimetres(metrics.MaximumChordDeviation))).Append("</text>")
            .Append("<text y=\"160\">Blue: intended arc</text><text y=\"190\">Orange: approximation chords</text><text y=\"220\">Red line: max deviation</text></g>")
            .Append("</svg>");
        return svg.ToString();
    }

    private static void AppendIntendedArc(StringBuilder svg, ArcGeometry arc, SvgScale xScale, SvgScale yScale, double radiusPixels)
    {
        if (arc.IsFullCircle)
        {
            svg.Append("<circle class=\"arc\" cx=\"").Append(N(xScale.Map(arc.Center.X))).Append("\" cy=\"").Append(N(yScale.Map(arc.Center.Y)))
                .Append("\" r=\"").Append(N(radiusPixels)).Append("\"/>");
            return;
        }

        int largeArc = arc.SweepRadians > Math.PI ? 1 : 0;
        int sweep = arc.Direction == ArcDirection.Clockwise ? 1 : 0;
        svg.Append("<path class=\"arc\" d=\"M ").Append(N(xScale.Map(arc.Start.X))).Append(' ').Append(N(yScale.Map(arc.Start.Y)))
            .Append(" A ").Append(N(radiusPixels)).Append(' ').Append(N(radiusPixels)).Append(" 0 ").Append(largeArc).Append(' ').Append(sweep).Append(' ')
            .Append(N(xScale.Map(arc.End.X))).Append(' ').Append(N(yScale.Map(arc.End.Y))).Append("\"/>");
    }

    private static void Marker(StringBuilder svg, string cssClass, double x, double y, string label)
    {
        svg.Append("<circle class=\"").Append(cssClass).Append("\" cx=\"").Append(N(x)).Append("\" cy=\"").Append(N(y)).Append("\" r=\"6\"><title>")
            .Append(label).Append("</title></circle>");
    }

    private static string N(double value) => SvgWriter.Number(value);
}
