using GCodeArcAccuracyAuditor.GCode;
using GCodeArcAccuracyAuditor.Geometry;

namespace GCodeArcAccuracyAuditor.Tests.GCode;

public sealed class MachineStateTests
{
    [Fact]
    public void DefaultsToAbsoluteOriginAndXyPlane()
    {
        MachineState state = new();

        Assert.Equal(new Point2(0, 0), state.Position);
        Assert.Equal(PositioningMode.Absolute, state.PositioningMode);
        Assert.Equal(ArcPlane.XY, state.ArcPlane);
    }
}
