using System.Text;
using GCodeArcAccuracyAuditor.Analysis;

namespace GCodeArcAccuracyAuditor.Reporting.Svg;

public sealed class SvgReportWriter
{
    private const int HistogramBins = 20;

    public void Write(string path, AuditReport report, double chordErrorThreshold) =>
        SvgWriter.WriteFile(path, Generate(report, chordErrorThreshold));

    public string Generate(AuditReport report, double chordErrorThreshold)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArcAuditResult[] valid = report.ArcResults.Where(result => result.IsValid).ToArray();
        StringBuilder svg = StartSvg("G-code arc audit overview");
        svg.Append("<text class=\"title\" x=\"50\" y=\"52\">G-code Arc Accuracy Auditor</text>");
        svg.Append("<text class=\"subtitle\" x=\"50\" y=\"78\">File: ")
            .Append(SvgWriter.Escape(report.InputPath)).Append("</text>");

        DrawHistogram(svg, "Radius distribution", valid.Select(result => result.Metrics!.Radius).ToArray(), 50, 110, 1100, 210, "radius (mm)");
        DrawHistogram(svg, "Chord-error distribution", valid.Select(result => result.Metrics!.MaximumChordDeviation).ToArray(), 50, 350, 1100, 210, "maximum deviation (mm)");
        DrawTimeline(svg, report.ArcResults, chordErrorThreshold, 50, 590, 1100, 250);
        svg.Append("</svg>");
        return svg.ToString();
    }

    private static StringBuilder StartSvg(string title)
    {
        StringBuilder svg = new();
        svg.Append("<?xml version=\"1.0\" encoding=\"UTF-8\"?>")
            .Append("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"1200\" height=\"900\" viewBox=\"0 0 1200 900\" role=\"img\" aria-label=\"")
            .Append(SvgWriter.Escape(title)).Append("\">")
            .Append("<style>")
            .Append("svg{background:#f8fafc;font-family:system-ui,sans-serif;color:#172033}.panel{fill:#fff;stroke:#cbd5e1}.axis{stroke:#64748b;stroke-width:1}.bar{fill:#2563eb}.point{fill:#2563eb}.warn{fill:#fff;stroke:#b45309;stroke-width:2}.threshold{stroke:#dc2626;stroke-dasharray:6 4}.title{font-size:28px;font-weight:700}.subtitle{font-size:14px;fill:#475569}.panel-title{font-size:18px;font-weight:600}.label{font-size:12px;fill:#475569}</style>");
        return svg;
    }

    private static void DrawHistogram(
        StringBuilder svg,
        string title,
        IReadOnlyList<double> values,
        double x,
        double y,
        double width,
        double height,
        string xLabel)
    {
        Panel(svg, title, x, y, width, height);
        double plotX = x + 55;
        double plotY = y + 42;
        double plotWidth = width - 80;
        double plotHeight = height - 78;
        svg.Append("<line class=\"axis\" x1=\"").Append(N(plotX)).Append("\" y1=\"").Append(N(plotY + plotHeight))
            .Append("\" x2=\"").Append(N(plotX + plotWidth)).Append("\" y2=\"").Append(N(plotY + plotHeight)).Append("\"/>");

        if (values.Count > 0)
        {
            double minimum = values.Min();
            double maximum = values.Max();
            int[] bins = new int[HistogramBins];
            foreach (double value in values)
            {
                int bin = maximum <= minimum
                    ? 0
                    : Math.Min(HistogramBins - 1, (int)(((value - minimum) / (maximum - minimum)) * HistogramBins));
                bins[bin]++;
            }

            int maxCount = bins.Max();
            double barWidth = plotWidth / HistogramBins;
            for (int index = 0; index < bins.Length; index++)
            {
                double barHeight = maxCount == 0 ? 0 : plotHeight * bins[index] / maxCount;
                svg.Append("<rect class=\"bar\" x=\"").Append(N(plotX + (index * barWidth) + 1))
                    .Append("\" y=\"").Append(N(plotY + plotHeight - barHeight)).Append("\" width=\"")
                    .Append(N(Math.Max(0, barWidth - 2))).Append("\" height=\"").Append(N(barHeight)).Append("\"/>");
            }

            svg.Append("<text class=\"label\" x=\"").Append(N(plotX)).Append("\" y=\"").Append(N(plotY + plotHeight + 18)).Append("\">")
                .Append(N(minimum)).Append("</text>")
                .Append("<text class=\"label\" text-anchor=\"end\" x=\"").Append(N(plotX + plotWidth)).Append("\" y=\"").Append(N(plotY + plotHeight + 18)).Append("\">")
                .Append(N(maximum)).Append("</text>");
        }

        svg.Append("<text class=\"label\" text-anchor=\"middle\" x=\"").Append(N(x + (width / 2))).Append("\" y=\"").Append(N(y + height - 8)).Append("\">")
            .Append(SvgWriter.Escape(xLabel)).Append("</text>");
    }

    private static void DrawTimeline(
        StringBuilder svg,
        IReadOnlyList<ArcAuditResult> results,
        double threshold,
        double x,
        double y,
        double width,
        double height)
    {
        Panel(svg, "Source-line timeline", x, y, width, height);
        double plotX = x + 55;
        double plotY = y + 42;
        double plotWidth = width - 80;
        double plotHeight = height - 82;
        int minLine = results.Count == 0 ? 0 : results.Min(result => result.Source.LineNumber);
        int maxLine = results.Count == 0 ? 1 : results.Max(result => result.Source.LineNumber);
        double maxError = Math.Max(threshold, results.Where(result => result.IsValid).Select(result => result.Metrics!.MaximumChordDeviation).DefaultIfEmpty(0).Max());
        if (maxError <= 0)
        {
            maxError = 1;
        }

        SvgScale xScale = new(minLine, maxLine, plotX, plotX + plotWidth);
        SvgScale yScale = new(0, maxError, plotY + plotHeight, plotY);
        svg.Append("<line class=\"axis\" x1=\"").Append(N(plotX)).Append("\" y1=\"").Append(N(plotY + plotHeight))
            .Append("\" x2=\"").Append(N(plotX + plotWidth)).Append("\" y2=\"").Append(N(plotY + plotHeight)).Append("\"/>");
        if (threshold > 0)
        {
            double thresholdY = yScale.Map(threshold);
            svg.Append("<line class=\"threshold\" x1=\"").Append(N(plotX)).Append("\" y1=\"").Append(N(thresholdY))
                .Append("\" x2=\"").Append(N(plotX + plotWidth)).Append("\" y2=\"").Append(N(thresholdY)).Append("\"/>");
        }

        foreach (ArcAuditResult result in results)
        {
            double pointX = xScale.Map(result.Source.LineNumber);
            if (result.IsValid)
            {
                double pointY = yScale.Map(result.Metrics!.MaximumChordDeviation);
                bool warning = result.Diagnostics.Any(diagnostic => diagnostic.Severity >= DiagnosticSeverity.Warning);
                svg.Append("<circle class=\"").Append(warning ? "warn" : "point").Append("\" cx=\"").Append(N(pointX))
                    .Append("\" cy=\"").Append(N(pointY)).Append("\" r=\"5\"><title>Line ").Append(result.Source.LineNumber)
                    .Append(": ").Append(N(result.Metrics.MaximumChordDeviation)).Append(" mm</title></circle>");
            }
            else
            {
                double baseY = plotY + plotHeight;
                svg.Append("<path class=\"warn\" d=\"M ").Append(N(pointX - 5)).Append(' ').Append(N(baseY - 5))
                    .Append(" L ").Append(N(pointX + 5)).Append(' ').Append(N(baseY + 5)).Append(" M ").Append(N(pointX + 5)).Append(' ')
                    .Append(N(baseY - 5)).Append(" L ").Append(N(pointX - 5)).Append(' ').Append(N(baseY + 5)).Append("\"/>");
            }
        }

        svg.Append("<text class=\"label\" text-anchor=\"middle\" x=\"").Append(N(x + (width / 2))).Append("\" y=\"").Append(N(y + height - 8)).Append("\">G-code source line</text>");
    }

    private static void Panel(StringBuilder svg, string title, double x, double y, double width, double height)
    {
        svg.Append("<rect class=\"panel\" x=\"").Append(N(x)).Append("\" y=\"").Append(N(y)).Append("\" width=\"").Append(N(width)).Append("\" height=\"").Append(N(height)).Append("\" rx=\"8\"/>")
            .Append("<text class=\"panel-title\" x=\"").Append(N(x + 18)).Append("\" y=\"").Append(N(y + 28)).Append("\">").Append(SvgWriter.Escape(title)).Append("</text>");
    }

    private static string N(double value) => SvgWriter.Number(value);
}
