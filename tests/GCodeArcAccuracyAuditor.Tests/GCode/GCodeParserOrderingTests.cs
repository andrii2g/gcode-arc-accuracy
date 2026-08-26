using GCodeArcAccuracyAuditor.GCode;
using GCodeArcAccuracyAuditor.Geometry;

namespace GCodeArcAccuracyAuditor.Tests.GCode;

public sealed class GCodeParserOrderingTests
{
    [Fact]
    public void ModeWordAfterMotionAppliesToFollowingMotion()
    {
        GCodeParser parser = new();
        parser.ParseLine(1, "G1 X100");

        MotionCommand current = Assert.IsType<MotionCommand>(parser.ParseLine(2, "G1 X10 G91"));
        MotionCommand following = Assert.IsType<MotionCommand>(parser.ParseLine(3, "G1 X5"));

        Assert.Equal(new Point2(10, 0), current.End);
        Assert.Equal(new Point2(15, 0), following.End);
    }

    [Fact]
    public void PlaneWordAfterArcAppliesToFollowingArc()
    {
        GCodeParser parser = new();

        MotionCommand current = Assert.IsType<MotionCommand>(parser.ParseLine(1, "G2 X10 I5 G18"));
        MotionCommand following = Assert.IsType<MotionCommand>(parser.ParseLine(2, "G2 X20 I5"));

        Assert.True(current.IsSupportedPlane);
        Assert.False(following.IsSupportedPlane);
    }
}
