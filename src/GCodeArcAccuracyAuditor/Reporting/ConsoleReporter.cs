using System.Globalization;
using GCodeArcAccuracyAuditor.Analysis;
using GCodeArcAccuracyAuditor.Geometry;
using GCodeArcAccuracyAuditor.Reporting.Formatting;

namespace GCodeArcAccuracyAuditor.Reporting;

public sealed class ConsoleReporter
{
    private const string Rule = "------------------------------------------------------------";

    public void Write(TextWriter writer, AuditReport report, AuditOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(options);
        AuditSummary summary = report.Summary;

        writer.WriteLine("G-code Arc Accuracy Auditor");
        writer.WriteLine(Rule);
        writer.WriteLine();
        writer.WriteLine($"File: {report.InputPath}");
        writer.WriteLine("Position mode handling: G90/G91");
        writer.WriteLine("Arc plane: XY / G17");
        writer.WriteLine($"Approximation: {ApproximationDescription(options.Approximation)}");
        writer.WriteLine();
        Section(writer, "Commands");
        Row(writer, "Motion commands", summary.MotionCommandCount);
        Row(writer, "G0 rapid moves", summary.RapidCount);
        Row(writer, "G1 linear moves", summary.LinearCount);
        Row(writer, "G2 clockwise arcs", summary.ClockwiseArcCount);
        Row(writer, "G3 counter-clockwise arcs", summary.CounterClockwiseArcCount);
        Row(writer, "Valid arcs", summary.ValidArcCount);
        Row(writer, "Invalid/unanalysed arcs", summary.InvalidArcCount);
        writer.WriteLine();
        Section(writer, "Geometry");
        Row(writer, "Total true arc length", summary.TotalTrueArcLength, "mm");
        OptionalRow(writer, "Minimum radius", summary.MinimumRadius, "mm");
        OptionalRow(writer, "Mean radius", summary.MeanRadius, "mm");
        OptionalRow(writer, "Maximum radius", summary.MaximumRadius, "mm");
        Row(writer, "Maximum radius mismatch", summary.MaximumRadiusMismatch, "mm");
        writer.WriteLine();
        Section(writer, "Approximation");
        Row(writer, "Generated segments", summary.GeneratedSegmentCount);
        Row(writer, "Maximum chord deviation", summary.MaximumChordDeviation, "mm");
        Row(writer, "Mean chord deviation", summary.MeanChordDeviation, "mm");
        Row(writer, "Polyline length", summary.TotalPolylineLength, "mm");
        Row(writer, "Total length loss", summary.TotalLengthLoss, "mm");
        writer.WriteLine();
        Section(writer, "Diagnostics");
        Row(writer, "Info", summary.InfoCount);
        Row(writer, "Warnings", summary.WarningCount);
        Row(writer, "Errors", summary.ErrorCount);

        foreach ((ArcAuditResult result, AuditDiagnostic diagnostic) in report.ArcResults
                     .SelectMany(result => result.Diagnostics.Select(diagnostic => (result, diagnostic)))
                     .OrderBy(item => item.diagnostic.LineNumber)
                     .ThenBy(item => item.diagnostic.Code.Identifier(), StringComparer.Ordinal))
        {
            writer.WriteLine();
            writer.WriteLine($"L{diagnostic.LineNumber} {diagnostic.Code.Identifier()} {diagnostic.Code}");
            writer.WriteLine($"    {diagnostic.Message}");
            writer.WriteLine($"    source: {result.Source.RawLine}");
            if (diagnostic.Details is not null)
            {
                foreach (KeyValuePair<string, double> detail in diagnostic.Details.OrderBy(detail => detail.Key, StringComparer.Ordinal))
                {
                    writer.WriteLine($"    {detail.Key}: {MetricFormatter.Number(detail.Value)}");
                }
            }
        }
    }

    private static string ApproximationDescription(ApproximationRequest request) => request.Mode switch
    {
        ApproximationMode.FixedSegmentCount => $"fixed {request.Value.ToString("0", CultureInfo.InvariantCulture)} segments per arc",
        ApproximationMode.MaximumSegmentLength => $"max segment length {MetricFormatter.Millimetres(request.Value)}",
        ApproximationMode.MaximumChordError => $"max chord error {MetricFormatter.Millimetres(request.Value)}",
        _ => throw new ArgumentOutOfRangeException(nameof(request)),
    };

    private static void Section(TextWriter writer, string title)
    {
        writer.WriteLine(title);
        writer.WriteLine(Rule);
    }

    private static void Row(TextWriter writer, string label, int value) =>
        writer.WriteLine($"{label + ":",-34}{value,12}");

    private static void Row(TextWriter writer, string label, double value, string unit) =>
        writer.WriteLine($"{label + ":",-34}{value.ToString("F3", CultureInfo.InvariantCulture),12} {unit}");

    private static void OptionalRow(TextWriter writer, string label, double? value, string unit)
    {
        if (value is null)
        {
            writer.WriteLine($"{label + ":",-34}{"n/a",12}");
        }
        else
        {
            Row(writer, label, value.Value, unit);
        }
    }
}
