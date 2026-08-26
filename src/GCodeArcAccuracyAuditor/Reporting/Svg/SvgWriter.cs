using System.Globalization;
using System.Security;

namespace GCodeArcAccuracyAuditor.Reporting.Svg;

public static class SvgWriter
{
    public static string Escape(string value) => SecurityElement.Escape(value) ?? string.Empty;

    public static string Number(double value)
    {
        if (!double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(nameof(value), "SVG coordinates must be finite.");
        }

        return value.ToString("0.###", CultureInfo.InvariantCulture);
    }

    public static void WriteFile(string path, string content)
    {
        string? directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(path, content);
    }
}
