using GCodeArcAccuracyAuditor.GCode;
using GCodeArcAccuracyAuditor.IO;

namespace GCodeArcAccuracyAuditor.Analysis;

public sealed record AuditReport(
    string InputPath,
    IReadOnlyList<ArcAuditResult> ArcResults,
    AuditSummary Summary);

public sealed class AuditRunner
{
    private readonly ArcAnalyzer analyzer;

    public AuditRunner(ArcAnalyzer? analyzer = null)
    {
        this.analyzer = analyzer ?? new ArcAnalyzer();
    }

    public AuditReport RunFile(string path, AuditOptions options) =>
        Run(path, GCodeFileReader.ReadLines(path), options);

    public AuditReport Run(string inputPath, IEnumerable<SourceLine> lines, AuditOptions options)
    {
        ArgumentNullException.ThrowIfNull(inputPath);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(options);
        GCodeParser parser = new();
        List<MotionCommand> motions = [];
        List<ArcAuditResult> arcs = [];

        foreach (SourceLine line in lines)
        {
            MotionCommand? command = parser.ParseLine(line.LineNumber, line.Text);
            if (command is null)
            {
                continue;
            }

            motions.Add(command);
            if (command.MotionType is MotionType.ArcClockwise or MotionType.ArcCounterClockwise)
            {
                arcs.Add(analyzer.Analyze(command, options));
            }
        }

        return new AuditReport(inputPath, arcs, AuditSummary.Create(motions, arcs));
    }
}
