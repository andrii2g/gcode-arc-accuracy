namespace GCodeArcAccuracyAuditor.Geometry;

public sealed class ArcSegmenter
{
    public ArcApproximation Approximate(ArcGeometry arc, ApproximationRequest request)
    {
        ArgumentNullException.ThrowIfNull(arc);
        int segmentCount = GetSegmentCount(arc, request);
        double segmentAngle = arc.SweepRadians / segmentCount;
        List<Point2> points = new(segmentCount + 1);

        for (int index = 0; index <= segmentCount; index++)
        {
            double fraction = (double)index / segmentCount;
            double angle = arc.Direction == ArcDirection.CounterClockwise
                ? arc.StartAngleRadians + (fraction * arc.SweepRadians)
                : arc.StartAngleRadians - (fraction * arc.SweepRadians);
            points.Add(GeometryMath.PointOnCircle(arc.Center, arc.Radius, angle));
        }

        points[0] = arc.Start;
        points[^1] = arc.IsFullCircle ? arc.Start : arc.End;

        ArcSegment[] segments = Enumerable.Range(0, segmentCount)
            .Select(index => new ArcSegment(points[index], points[index + 1]))
            .ToArray();
        double polylineLength = segments.Sum(segment => segment.Length);
        double maximumSegmentLength = segments.Max(segment => segment.Length);
        double maximumChordDeviation = GeometryMath.Sagitta(arc.Radius, segmentAngle);
        Point2 chordMidpoint = GeometryMath.Midpoint(points[0], points[1]);
        double firstMidAngle = arc.Direction == ArcDirection.CounterClockwise
            ? arc.StartAngleRadians + (segmentAngle / 2)
            : arc.StartAngleRadians - (segmentAngle / 2);
        Point2 arcMidpoint = GeometryMath.PointOnCircle(arc.Center, arc.Radius, firstMidAngle);


        return new ArcApproximation(
            points,
            segments,
            request,
            segmentCount,
            polylineLength,
            maximumSegmentLength,
            maximumChordDeviation,
            new ChordDeviationMarker(chordMidpoint, arcMidpoint));
    }

    private static int GetSegmentCount(ArcGeometry arc, ApproximationRequest request)
    {
        if (!double.IsFinite(request.Value) || request.Value <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(request), "Approximation value must be finite and positive.");
        }

        return request.Mode switch
        {
            ApproximationMode.FixedSegmentCount when request.Value == Math.Truncate(request.Value) => checked((int)request.Value),
            ApproximationMode.FixedSegmentCount => throw new ArgumentOutOfRangeException(nameof(request), "Segment count must be an integer."),
            ApproximationMode.MaximumSegmentLength => Math.Max(1, checked((int)Math.Ceiling(arc.ArcLength / request.Value))),
            ApproximationMode.MaximumChordError => SegmentCountForChordError(arc, request.Value),
            _ => throw new ArgumentOutOfRangeException(nameof(request)),
        };
    }

    private static int SegmentCountForChordError(ArcGeometry arc, double maximumError)
    {
        double acosArgument = 1 - (maximumError / arc.Radius);
        if (acosArgument < -1)
        {
            acosArgument = -1;
        }
        else if (acosArgument > 1 && acosArgument <= 1 + GeometryMath.GeometryEpsilon)
        {
            // Only epsilon-scale overshoot from floating-point arithmetic is clamped.
            acosArgument = 1;
        }
        else if (acosArgument > 1)
        {
            throw new InvalidOperationException("Chord-error calculation produced invalid geometry.");
        }

        double maximumAngle = 2 * Math.Acos(acosArgument);
        if (maximumAngle <= GeometryMath.AngleEpsilon)
        {
            throw new ArgumentOutOfRangeException(nameof(maximumError), "Chord error is too small to resolve with double precision.");
        }

        return Math.Max(1, checked((int)Math.Ceiling(arc.SweepRadians / maximumAngle)));
    }
}
