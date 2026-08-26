namespace GCodeArcAccuracyAuditor.GCode;

public readonly record struct GCodeWord(char Letter, double Value, string OriginalText);
