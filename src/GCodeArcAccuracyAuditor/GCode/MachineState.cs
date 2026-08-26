using GCodeArcAccuracyAuditor.Geometry;

namespace GCodeArcAccuracyAuditor.GCode;

public sealed class MachineState
{
    public Point2 Position { get; internal set; } = new(0, 0);

    public double Z { get; internal set; }

    public PositioningMode PositioningMode { get; internal set; } = PositioningMode.Absolute;

    public ArcPlane ArcPlane { get; internal set; } = ArcPlane.XY;
}
