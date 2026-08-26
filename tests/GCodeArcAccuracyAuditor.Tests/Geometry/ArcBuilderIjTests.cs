using GCodeArcAccuracyAuditor.Geometry;

namespace GCodeArcAccuracyAuditor.Tests.Geometry;

public sealed class ArcBuilderIjTests
{
    private readonly ArcBuilder builder = new();

    [Fact]
    public void BuildsCounterClockwiseQuarterCircle()
    {
        ArcGeometry arc = Assert.IsType<ArcGeometry>(builder.BuildFromCenterOffsets(
            new Point2(10, 0), new Point2(0, 10), -10, 0, ArcDirection.CounterClockwise).Arc);

        Assert.Equal(new Point2(0, 0), arc.Center);
        Assert.Equal(10, arc.Radius, 12);
        Assert.Equal(Math.PI / 2, arc.SweepRadians, 12);
        Assert.Equal(5 * Math.PI, arc.ArcLength, 12);
    }

    [Fact]
    public void BuildsClockwiseQuarterCircle()
    {
        ArcGeometry arc = Assert.IsType<ArcGeometry>(builder.BuildFromCenterOffsets(
            new Point2(0, 10), new Point2(10, 0), 0, -10, ArcDirection.Clockwise).Arc);

        Assert.Equal(Math.PI / 2, arc.SweepRadians, 12);
    }

    [Fact]
    public void BuildsFullCircleBeforeNormalSweepNormalization()
    {
        ArcGeometry arc = Assert.IsType<ArcGeometry>(builder.BuildFromCenterOffsets(
            new Point2(10, 0), new Point2(10, 0), -10, 0, ArcDirection.Clockwise).Arc);

        Assert.True(arc.IsFullCircle);
        Assert.Equal(GeometryMath.TwoPi, arc.SweepRadians, 12);
        Assert.Equal(20 * Math.PI, arc.ArcLength, 12);
    }

    [Fact]
    public void RetainsRadiusMismatch()
    {
        ArcGeometry arc = Assert.IsType<ArcGeometry>(builder.BuildFromCenterOffsets(
            new Point2(10, 0), new Point2(0, 10.1), -10, 0, ArcDirection.CounterClockwise).Arc);

        Assert.Equal(10, arc.StartRadius, 12);
        Assert.Equal(10.1, arc.EndRadius, 12);
    }

    [Fact]
    public void RejectsZeroRadiusFullCircle()
    {
        ArcBuildResult result = builder.BuildFromCenterOffsets(
            new Point2(0, 0), new Point2(0, 0), 0, 0, ArcDirection.Clockwise);

        Assert.False(result.IsValid);
        Assert.Contains(ArcBuildIssue.ZeroRadius, result.Issues);
        Assert.Contains(ArcBuildIssue.InvalidFullCircle, result.Issues);
    }
}
