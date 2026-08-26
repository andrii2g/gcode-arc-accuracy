using GCodeArcAccuracyAuditor.Geometry;

namespace GCodeArcAccuracyAuditor.Tests.Geometry;

public sealed class GeometryMathTests
{
    [Fact]
    public void DistanceAndMidpointReturnAnalyticalValues()
    {
        Point2 first = new(0, 0);
        Point2 second = new(6, 8);

        Assert.Equal(10, GeometryMath.Distance(first, second), 12);
        Assert.Equal(new Point2(3, 4), GeometryMath.Midpoint(first, second));
    }

    [Theory]
    [InlineData(-1.5707963267948966, 4.71238898038469)]
    [InlineData(7.853981633974483, 1.5707963267948966)]
    public void NormalizeAngleReturnsZeroToTwoPi(double input, double expected)
    {
        Assert.Equal(expected, GeometryMath.NormalizeAngle(input), 12);
    }

    [Fact]
    public void SweepRespectsDirection()
    {
        Assert.Equal(Math.PI / 2, GeometryMath.Sweep(0, Math.PI / 2, ArcDirection.CounterClockwise), 12);
        Assert.Equal(3 * Math.PI / 2, GeometryMath.Sweep(0, Math.PI / 2, ArcDirection.Clockwise), 12);
    }

    [Fact]
    public void PointAndSagittaMatchQuarterCircle()
    {
        Point2 point = GeometryMath.PointOnCircle(new Point2(0, 0), 10, Math.PI / 2);

        Assert.Equal(0, point.X, 12);
        Assert.Equal(10, point.Y, 12);
        Assert.Equal(2.9289321881345245, GeometryMath.Sagitta(10, Math.PI / 2), 12);
    }
}
