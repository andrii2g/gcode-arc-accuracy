using System.Globalization;

namespace GCodeArcAccuracyAuditor.Reporting.Formatting;

public static class MetricFormatter
{
    public static string Millimetres(double value) => $"{value.ToString("F3", CultureInfo.InvariantCulture)} mm";

    public static string Degrees(double value) => $"{value.ToString("F3", CultureInfo.InvariantCulture)} deg";

    public static string Percentage(double value) => $"{(value * 100).ToString("F3", CultureInfo.InvariantCulture)}%";

    public static string Number(double value) => value.ToString("0.############", CultureInfo.InvariantCulture);
}
