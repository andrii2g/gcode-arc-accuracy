using GCodeArcAccuracyAuditor.Geometry;

namespace GCodeArcAccuracyAuditor.Tests.Geometry;

public sealed class ArcBuilderRadiusTests
{
    private readonly ArcBuilder builder = new();

    [Fact]
    public void PositiveRadiusSelectsMinorArc()
    {
        ArcGeometry arc = Assert.IsType<ArcGeometry>(builder.BuildFromRadius(
            new Point2(10, 0), new Point2(0, 10), 10, ArcDirection.CounterClockwise).Arc);

        Assert.Equal(0, arc.Center.X, 12);
        Assert.Equal(0, arc.Center.Y, 12);
        Assert.Equal(Math.PI / 2, arc.SweepRadians, 12);
    }

    [Fact]
    public void NegativeRadiusSelectsMajorArc()
    {
        ArcGeometry arc = Assert.IsType<ArcGeometry>(builder.BuildFromRadius(
            new Point2(10, 0), new Point2(0, 10), -10, ArcDirection.CounterClockwise).Arc);

        Assert.True(arc.SweepRadians > Math.PI);
        Assert.Equal(new Point2(10, 10), arc.Center);
    }

    [Fact]
    public void DiameterBuildsDeterministicSemicircle()
    {
        ArcGeometry arc = Assert.IsType<ArcGeometry>(builder.BuildFromRadius(
            new Point2(-10, 0), new Point2(10, 0), 10, ArcDirection.Clockwise).Arc);

        Assert.Equal(new Point2(0, 0), arc.Center);
        Assert.Equal(Math.PI, arc.SweepRadians, 12);
    }

    [Fact]
    public void RejectsImpossibleChord()
    {
        ArcBuildResult result = builder.BuildFromRadius(
            new Point2(0, 0), new Point2(30, 0), 10, ArcDirection.Clockwise);

        Assert.Contains(ArcBuildIssue.ImpossibleRadius, result.Issues);
    }

    [Fact]
    public void RejectsAmbiguousRadiusFullCircle()
    {
        ArcBuildResult result = builder.BuildFromRadius(
            new Point2(0, 0), new Point2(0, 0), 10, ArcDirection.Clockwise);

        Assert.Contains(ArcBuildIssue.InvalidFullCircle, result.Issues);
    }
}
