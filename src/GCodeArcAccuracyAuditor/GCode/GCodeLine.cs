namespace GCodeArcAccuracyAuditor.GCode;

public sealed record GCodeLine(
    int LineNumber,
    string RawText,
    IReadOnlyList<GCodeWord> Words,
    string? Comment);
