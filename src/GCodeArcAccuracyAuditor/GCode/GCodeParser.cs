using GCodeArcAccuracyAuditor.Geometry;

namespace GCodeArcAccuracyAuditor.GCode;

public sealed class GCodeParser
{
    private readonly GCodeTokenizer tokenizer;

    public GCodeParser(GCodeTokenizer? tokenizer = null)
    {
        this.tokenizer = tokenizer ?? new GCodeTokenizer();
    }

    public MachineState State { get; } = new();

    public MotionCommand? ParseLine(int lineNumber, string rawLine)
    {
        GCodeLine line = tokenizer.Tokenize(lineNumber, rawLine);
        MotionType? motion = null;
        PositioningMode? motionPositioningMode = null;
        ArcPlane? motionPlane = null;

        foreach (GCodeWord word in line.Words.Where(word => word.Letter == 'G'))
        {
            int code = RequireIntegerGCode(word, line);
            switch (code)
            {
                case 90:
                    State.PositioningMode = PositioningMode.Absolute;
                    break;
                case 91:
                    State.PositioningMode = PositioningMode.Relative;
                    break;
                case 17:
                    State.ArcPlane = ArcPlane.XY;
                    break;
                case 18:
                    State.ArcPlane = ArcPlane.XZ;
                    break;
                case 19:
                    State.ArcPlane = ArcPlane.YZ;
                    break;
                case 0:
                case 1:
                case 2:
                case 3:
                    MotionType candidate = code switch
                    {
                        0 => MotionType.Rapid,
                        1 => MotionType.Linear,
                        2 => MotionType.ArcClockwise,
                        _ => MotionType.ArcCounterClockwise,
                    };
                    if (motion is not null)
                    {
                        throw new GCodeParseException(line.LineNumber, line.RawText, "Multiple supported motion commands occur on one line.");
                    }

                    motion = candidate;
                    motionPositioningMode = State.PositioningMode;
                    motionPlane = State.ArcPlane;
                    break;
            }
        }

        if (motion is null)
        {
            return null;
        }

        Point2 start = State.Position;
        double startZ = State.Z;
        double? x = LastValue(line, 'X');
        double? y = LastValue(line, 'Y');
        double? z = LastValue(line, 'Z');
        Point2 end = motionPositioningMode == PositioningMode.Absolute
            ? new Point2(x ?? start.X, y ?? start.Y)
            : new Point2(start.X + (x ?? 0), start.Y + (y ?? 0));
        double endZ = motionPositioningMode == PositioningMode.Absolute ? z ?? startZ : startZ + (z ?? 0);

        MotionCommand command = new(
            line.LineNumber,
            line.RawText,
            motion.Value,
            start,
            end,
            startZ,
            endZ,
            LastValue(line, 'I'),
            LastValue(line, 'J'),
            LastValue(line, 'R'),
            LastValue(line, 'F'),
            motionPlane == ArcPlane.XY);

        State.Position = end;
        State.Z = endZ;
        return command;
    }

    private static int RequireIntegerGCode(GCodeWord word, GCodeLine line)
    {
        int code = (int)word.Value;
        if (!GeometryMath.NearlyEqual(code, word.Value, GeometryMath.AngleEpsilon))
        {
            throw new GCodeParseException(line.LineNumber, line.RawText, $"Unsupported fractional G-code '{word.OriginalText}'.");
        }

        return code;
    }

    private static double? LastValue(GCodeLine line, char letter)
    {
        GCodeWord[] matches = line.Words.Where(word => word.Letter == letter).ToArray();
        if (matches.Length > 1)
        {
            throw new GCodeParseException(line.LineNumber, line.RawText, $"Word '{letter}' occurs more than once.");
        }

        return matches.Length == 0 ? null : matches[0].Value;
    }
}
