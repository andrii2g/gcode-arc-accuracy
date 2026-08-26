namespace GCodeArcAccuracyAuditor.IO;

public readonly record struct SourceLine(int LineNumber, string Text);

public static class GCodeFileReader
{
    public static IEnumerable<SourceLine> ReadLines(string path)
    {
        int lineNumber = 0;
        foreach (string line in File.ReadLines(path))
        {
            yield return new SourceLine(++lineNumber, line);
        }
    }
}
