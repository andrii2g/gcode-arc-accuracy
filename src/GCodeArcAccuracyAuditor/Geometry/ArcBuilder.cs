using GCodeArcAccuracyAuditor.GCode;

namespace GCodeArcAccuracyAuditor.Geometry;

public sealed class ArcBuilder
{
    public ArcBuildResult Build(MotionCommand command)
    {
        bool hasOffsets = command.I is not null || command.J is not null;
        bool hasRadius = command.R is not null;
        if (hasOffsets && hasRadius)
        {
            return ArcBuildResult.Failure(ArcBuildIssue.MixedDefinition);
        }

        ArcDirection direction = command.MotionType switch
        {
            MotionType.ArcClockwise => ArcDirection.Clockwise,
            MotionType.ArcCounterClockwise => ArcDirection.CounterClockwise,
            _ => throw new ArgumentException("Only G2/G3 motion commands can define arcs.", nameof(command)),
        };

        if (hasOffsets)
        {
            return BuildFromCenterOffsets(command.Start, command.End, command.I ?? 0, command.J ?? 0, direction);
        }

        return hasRadius
            ? BuildFromRadius(command.Start, command.End, command.R!.Value, direction)
            : ArcBuildResult.Failure(ArcBuildIssue.MissingDefinition);
    }

    public ArcBuildResult BuildFromCenterOffsets(
        Point2 start,
        Point2 end,
        double i,
        double j,
        ArcDirection direction)
    {
        Point2 center = start + new Vector2(i, j);
        double startRadius = GeometryMath.Distance(start, center);
        bool isFullCircle = GeometryMath.NearlyEqual(start, end);
        if (startRadius <= GeometryMath.GeometryEpsilon)
        {
            return isFullCircle
                ? ArcBuildResult.Failure(ArcBuildIssue.ZeroRadius, ArcBuildIssue.InvalidFullCircle)
                : ArcBuildResult.Failure(ArcBuildIssue.ZeroRadius);
        }

        double endRadius = GeometryMath.Distance(end, center);
        double radius = (startRadius + endRadius) / 2;
        if (radius <= GeometryMath.GeometryEpsilon)
        {
            return ArcBuildResult.Failure(ArcBuildIssue.ZeroRadius);
        }

        double startAngle = Math.Atan2(start.Y - center.Y, start.X - center.X);
        double endAngle = Math.Atan2(end.Y - center.Y, end.X - center.X);
        double sweep = isFullCircle ? GeometryMath.TwoPi : GeometryMath.Sweep(startAngle, endAngle, direction);

        return ArcBuildResult.Success(new ArcGeometry(
            start,
            end,
            center,
            startRadius,
            endRadius,
            radius,
            startAngle,
            endAngle,
            sweep,
            direction,
            ArcDefinitionKind.CenterOffsets,
            isFullCircle));
    }

    public ArcBuildResult BuildFromRadius(
        Point2 start,
        Point2 end,
        double signedRadius,
        ArcDirection direction)
    {
        double radius = Math.Abs(signedRadius);
        if (radius <= GeometryMath.GeometryEpsilon)
        {
            return ArcBuildResult.Failure(ArcBuildIssue.ZeroRadius);
        }

        if (GeometryMath.NearlyEqual(start, end))
        {
            return ArcBuildResult.Failure(ArcBuildIssue.InvalidFullCircle);
        }

        Vector2 chord = end - start;
        double chordLength = chord.Length;
        if (chordLength > (2 * radius) + GeometryMath.GeometryEpsilon)
        {
            return ArcBuildResult.Failure(ArcBuildIssue.ImpossibleRadius);
        }

        double radicand = (radius * radius) - ((chordLength * chordLength) / 4);
        if (radicand < -GeometryMath.GeometryEpsilon)
        {
            return ArcBuildResult.Failure(ArcBuildIssue.ImpossibleRadius);
        }

        // A tiny negative value can occur for an analytically exact semicircle.
        double centerOffset = Math.Sqrt(radicand < 0 ? 0 : radicand);
        Point2 midpoint = GeometryMath.Midpoint(start, end);
        Vector2 perpendicular = chord.Normalize().PerpendicularLeft();
        Point2[] candidates = [midpoint + (perpendicular * centerOffset), midpoint - (perpendicular * centerOffset)];

        List<ArcGeometry> matching = [];
        foreach (Point2 center in candidates)
        {
            double startAngle = Math.Atan2(start.Y - center.Y, start.X - center.X);
            double endAngle = Math.Atan2(end.Y - center.Y, end.X - center.X);
            double sweep = GeometryMath.Sweep(startAngle, endAngle, direction);
            bool isSemicircle = Math.Abs(sweep - Math.PI) <= GeometryMath.GeometryEpsilon;
            bool requestedSweep = signedRadius > 0
                ? sweep < Math.PI || isSemicircle
                : sweep > Math.PI || isSemicircle;
            if (requestedSweep)
            {
                matching.Add(new ArcGeometry(
                    start,
                    end,
                    center,
                    radius,
                    radius,
                    radius,
                    startAngle,
                    endAngle,
                    sweep,
                    direction,
                    ArcDefinitionKind.Radius,
                    false));
            }
        }

        ArcGeometry[] distinct = matching
            .DistinctBy(arc => (Math.Round(arc.Center.X, 12), Math.Round(arc.Center.Y, 12)))
            .ToArray();
        return distinct.Length == 1
            ? ArcBuildResult.Success(distinct[0])
            : ArcBuildResult.Failure(ArcBuildIssue.AmbiguousRadius);
    }
}
