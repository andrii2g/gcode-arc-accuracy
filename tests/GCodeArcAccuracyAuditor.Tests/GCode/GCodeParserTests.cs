using GCodeArcAccuracyAuditor.GCode;
using GCodeArcAccuracyAuditor.Geometry;

namespace GCodeArcAccuracyAuditor.Tests.GCode;

public sealed class GCodeParserTests
{
    [Fact]
    public void ResolvesAbsoluteAndMissingCoordinates()
    {
        GCodeParser parser = new();

        MotionCommand first = Assert.IsType<MotionCommand>(parser.ParseLine(1, "G1 X10 Y20"));
        MotionCommand second = Assert.IsType<MotionCommand>(parser.ParseLine(2, "G1 X15"));

        Assert.Equal(new Point2(0, 0), first.Start);
        Assert.Equal(new Point2(10, 20), first.End);
        Assert.Equal(new Point2(15, 20), second.End);
    }

    [Fact]
    public void ResolvesRelativeMovesThenSwitchesBackToAbsolute()
    {
        GCodeParser parser = new();
        parser.ParseLine(1, "G91");
        parser.ParseLine(2, "G1 X10 Y20");
        MotionCommand relative = Assert.IsType<MotionCommand>(parser.ParseLine(3, "G1 X5 Y-5"));
        parser.ParseLine(4, "G90");
        MotionCommand absolute = Assert.IsType<MotionCommand>(parser.ParseLine(5, "G1 X2 Y3"));

        Assert.Equal(new Point2(15, 15), relative.End);
        Assert.Equal(new Point2(2, 3), absolute.End);
    }

    [Fact]
    public void ArcRetainsSourceAndOffsetsFromItsStart()
    {
        GCodeParser parser = new();
        parser.ParseLine(1, "G91");
        parser.ParseLine(2, "G1 X10 Y10");

        MotionCommand arc = Assert.IsType<MotionCommand>(parser.ParseLine(3, "G2 X10 I5 J0 F1200"));

        Assert.Equal(new Point2(10, 10), arc.Start);
        Assert.Equal(new Point2(20, 10), arc.End);
        Assert.Equal(5, arc.I);
        Assert.Equal(0, arc.J);
        Assert.Equal("G2 X10 I5 J0 F1200", arc.RawLine);
    }

    [Fact]
    public void UnsupportedPlaneIsTrackedUntilG17RestoresXy()
    {
        GCodeParser parser = new();
        parser.ParseLine(1, "G18");
        MotionCommand unsupported = Assert.IsType<MotionCommand>(parser.ParseLine(2, "G2 X10 Z5 I5"));
        parser.ParseLine(3, "G17");
        MotionCommand supported = Assert.IsType<MotionCommand>(parser.ParseLine(4, "G3 X20 Y0 I5"));

        Assert.False(unsupported.IsSupportedPlane);
        Assert.True(supported.IsSupportedPlane);
    }

    [Fact]
    public void ContradictoryMotionCommandsAreRejected()
    {
        Assert.Throws<GCodeParseException>(() => new GCodeParser().ParseLine(9, "G1 G2 X10 I5"));
    }
}
