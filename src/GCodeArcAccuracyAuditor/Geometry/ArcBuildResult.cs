namespace GCodeArcAccuracyAuditor.Geometry;

public enum ArcBuildIssue
{
    MixedDefinition,
    MissingDefinition,
    ImpossibleRadius,
    ZeroRadius,
    InvalidFullCircle,
    AmbiguousRadius,
}

public sealed record ArcBuildResult(ArcGeometry? Arc, IReadOnlyList<ArcBuildIssue> Issues)
{
    public bool IsValid => Arc is not null;

    public static ArcBuildResult Success(ArcGeometry arc) => new(arc, []);

    public static ArcBuildResult Failure(params ArcBuildIssue[] issues) => new(null, issues);
}
