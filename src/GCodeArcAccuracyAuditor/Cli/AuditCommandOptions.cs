using GCodeArcAccuracyAuditor.Geometry;

namespace GCodeArcAccuracyAuditor.Cli;

public sealed record AuditCommandOptions(
    string InputPath,
    ApproximationRequest Approximation,
    double RadiusTolerance,
    double TinySweepDegrees,
    double HugeRadius,
    string? SvgPath,
    string? WorstArcSvgPath,
    bool FailOnWarning);

public sealed record CommandLineParseResult(
    AuditCommandOptions? Options,
    bool ShowHelp,
    string? Error)
{
    public bool IsValid => Error is null;
}
