namespace GCodeArcAccuracyAuditor.GCode;

public sealed class GCodeParseException : Exception
{
    public GCodeParseException(int lineNumber, string sourceLine, string message)
        : base($"Line {lineNumber}: {message} Source: {sourceLine}")
    {
        LineNumber = lineNumber;
        SourceLine = sourceLine;
    }

    public int LineNumber { get; }

    public string SourceLine { get; }
}
