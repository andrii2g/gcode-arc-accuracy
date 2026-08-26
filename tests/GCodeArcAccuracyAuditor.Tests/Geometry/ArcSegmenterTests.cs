using GCodeArcAccuracyAuditor.Geometry;

namespace GCodeArcAccuracyAuditor.Tests.Geometry;

public sealed class ArcSegmenterTests
{
    private readonly ArcSegmenter segmenter = new();
    private readonly ArcGeometry quarterCircle = Assert.IsType<ArcGeometry>(new ArcBuilder().BuildFromCenterOffsets(
        new Point2(10, 0), new Point2(0, 10), -10, 0, ArcDirection.CounterClockwise).Arc);

    [Fact]
    public void FixedOneSegmentMatchesAnalyticalSagitta()
    {
        ArcApproximation result = segmenter.Approximate(quarterCircle, ApproximationRequest.Segments(1));

        Assert.Equal(2.9289321881345245, result.MaximumChordDeviation, 12);
        Assert.Equal(Math.Sqrt(200), result.PolylineLength, 12);
        Assert.True(result.PolylineLength < quarterCircle.ArcLength);
    }

    [Fact]
    public void ApproximationConvergesWithMoreSegments()
    {
        double error4 = segmenter.Approximate(quarterCircle, ApproximationRequest.Segments(4)).MaximumChordDeviation;
        double error8 = segmenter.Approximate(quarterCircle, ApproximationRequest.Segments(8)).MaximumChordDeviation;
        double error16 = segmenter.Approximate(quarterCircle, ApproximationRequest.Segments(16)).MaximumChordDeviation;

        Assert.True(error8 < error4);
        Assert.True(error16 < error8);
    }

    [Fact]
    public void ChordErrorModeMeetsRequestedTolerance()
    {
        const double tolerance = 0.01;
        ArcApproximation result = segmenter.Approximate(quarterCircle, ApproximationRequest.ChordError(tolerance));

        Assert.True(result.MaximumChordDeviation <= tolerance + GeometryMath.GeometryEpsilon);
        if (result.SegmentCount > 1)
        {
            double previousError = GeometryMath.Sagitta(quarterCircle.Radius, quarterCircle.SweepRadians / (result.SegmentCount - 1));
            Assert.True(previousError > tolerance);
        }
    }

    [Fact]
    public void SegmentLengthModeUsesCeilingOfArcLength()
    {
        ArcApproximation result = segmenter.Approximate(quarterCircle, ApproximationRequest.SegmentLength(2));

        Assert.Equal((int)Math.Ceiling(quarterCircle.ArcLength / 2), result.SegmentCount);
        Assert.True(result.MaximumSegmentLength <= 2 + GeometryMath.GeometryEpsilon);
    }

    [Fact]
    public void SamplesFollowClockwiseDirection()
    {
        ArcGeometry clockwise = Assert.IsType<ArcGeometry>(new ArcBuilder().BuildFromCenterOffsets(
            new Point2(0, 10), new Point2(10, 0), 0, -10, ArcDirection.Clockwise).Arc);
        ArcApproximation result = segmenter.Approximate(clockwise, ApproximationRequest.Segments(2));

        Assert.True(result.Points[1].X > 0);
        Assert.True(result.Points[1].Y > 0);
    }
}
