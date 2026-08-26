using System.Globalization;
using GCodeArcAccuracyAuditor.Geometry;

namespace GCodeArcAccuracyAuditor.Cli;

public sealed class CommandLineParser
{
    public const string HelpText = """
        G-code Arc Accuracy Auditor

        Usage:
          gcode-arc-audit <input.gcode> [options]

        Options:
          --segments <count>           Fixed number of chords per arc
          --segment-length <mm>        Maximum target segment length (default: 0.5)
          --max-chord-error <mm>       Maximum chordal deviation
          --radius-tolerance <mm>      Radius mismatch warning threshold (default: 0.01)
          --tiny-sweep-deg <degrees>   Tiny-sweep warning threshold (default: 0.05)
          --huge-radius <mm>           Huge-radius warning threshold (default: 10000)
          --svg <path>                 Write overview SVG report
          --worst-arc-svg <path>       Write worst valid arc SVG
          --fail-on-warning            Return exit code 1 when warnings occur
          --help                       Show this help
        """;

    public CommandLineParseResult Parse(IReadOnlyList<string> args)
    {
        if (args.Any(argument => argument is "--help" or "-h"))
        {
            return new CommandLineParseResult(null, true, null);
        }

        string? input = null;
        string? svg = null;
        string? worstSvg = null;
        bool failOnWarning = false;
        double radiusTolerance = 0.01;
        double tinySweep = 0.05;
        double hugeRadius = 10_000;
        ApproximationRequest? approximation = null;

        for (int index = 0; index < args.Count; index++)
        {
            string argument = args[index];
            if (!argument.StartsWith("--", StringComparison.Ordinal))
            {
                if (input is not null)
                {
                    return Error("Only one input path may be supplied.");
                }

                input = argument;
                continue;
            }

            switch (argument)
            {
                case "--fail-on-warning":
                    failOnWarning = true;
                    break;
                case "--segments":
                    if (approximation is not null)
                    {
                        return Error("Approximation options are mutually exclusive.");
                    }

                    if (!TryNext(args, ref index, out string? segmentText) ||
                        !int.TryParse(segmentText, NumberStyles.None, CultureInfo.InvariantCulture, out int segments) ||
                        segments <= 0)
                    {
                        return Error("--segments requires a positive integer.");
                    }

                    approximation = ApproximationRequest.Segments(segments);
                    break;
                case "--segment-length":
                    if (!TryApproximation(args, ref index, ref approximation, ApproximationMode.MaximumSegmentLength, out string? segmentError))
                    {
                        return Error(segmentError!);
                    }

                    break;
                case "--max-chord-error":
                    if (!TryApproximation(args, ref index, ref approximation, ApproximationMode.MaximumChordError, out string? chordError))
                    {
                        return Error(chordError!);
                    }

                    break;
                case "--radius-tolerance":
                    if (!TryPositiveDouble(args, ref index, argument, out radiusTolerance, out string? radiusError))
                    {
                        return Error(radiusError!);
                    }

                    break;
                case "--tiny-sweep-deg":
                    if (!TryPositiveDouble(args, ref index, argument, out tinySweep, out string? tinyError))
                    {
                        return Error(tinyError!);
                    }

                    break;
                case "--huge-radius":
                    if (!TryPositiveDouble(args, ref index, argument, out hugeRadius, out string? hugeError))
                    {
                        return Error(hugeError!);
                    }

                    break;
                case "--svg":
                    if (!TryNext(args, ref index, out svg))
                    {
                        return Error("--svg requires a path.");
                    }

                    break;
                case "--worst-arc-svg":
                    if (!TryNext(args, ref index, out worstSvg))
                    {
                        return Error("--worst-arc-svg requires a path.");
                    }

                    break;
                default:
                    return Error($"Unknown option '{argument}'.");
            }
        }

        if (string.IsNullOrWhiteSpace(input))
        {
            return Error("An input G-code path is required.");
        }

        if (!File.Exists(input))
        {
            return Error($"Input file does not exist: {input}");
        }

        try
        {
            string fullInput = Path.GetFullPath(input);
            if ((svg is not null && PathsEqual(fullInput, svg)) || (worstSvg is not null && PathsEqual(fullInput, worstSvg)))
            {
                return Error("An SVG output path must not overwrite the input file.");
            }
        }
        catch (ArgumentException exception)
        {
            return Error($"Invalid path: {exception.Message}");
        }
        catch (NotSupportedException exception)
        {
            return Error($"Invalid path: {exception.Message}");
        }

        return new CommandLineParseResult(new AuditCommandOptions(
            input,
            approximation ?? ApproximationRequest.SegmentLength(0.5),
            radiusTolerance,
            tinySweep,
            hugeRadius,
            svg,
            worstSvg,
            failOnWarning), false, null);
    }

    private static bool PathsEqual(string fullInput, string output) =>
        string.Equals(fullInput, Path.GetFullPath(output), StringComparison.OrdinalIgnoreCase);

    private static bool TryApproximation(
        IReadOnlyList<string> args,
        ref int index,
        ref ApproximationRequest? approximation,
        ApproximationMode mode,
        out string? error)
    {
        if (approximation is not null)
        {
            error = "Approximation options are mutually exclusive.";
            return false;
        }

        string option = args[index];
        if (!TryPositiveDouble(args, ref index, option, out double value, out error))
        {
            return false;
        }

        approximation = new ApproximationRequest(mode, value);
        return true;
    }

    private static bool TryPositiveDouble(
        IReadOnlyList<string> args,
        ref int index,
        string option,
        out double value,
        out string? error)
    {
        value = default;
        if (!TryNext(args, ref index, out string? text) ||
            !double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) ||
            !double.IsFinite(value) || value <= 0)
        {
            error = $"{option} requires a positive invariant-culture number.";
            return false;
        }

        error = null;
        return true;
    }

    private static bool TryNext(IReadOnlyList<string> args, ref int index, out string? value)
    {
        if (index + 1 >= args.Count || args[index + 1].StartsWith("--", StringComparison.Ordinal))
        {
            value = null;
            return false;
        }

        value = args[++index];
        return true;
    }

    private static CommandLineParseResult Error(string message) => new(null, false, message);
}
