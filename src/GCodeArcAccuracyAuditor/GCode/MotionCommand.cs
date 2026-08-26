using GCodeArcAccuracyAuditor.Geometry;

namespace GCodeArcAccuracyAuditor.GCode;

public sealed record MotionCommand(
    int LineNumber,
    string RawLine,
    MotionType MotionType,
    Point2 Start,
    Point2 End,
    double StartZ,
    double EndZ,
    double? I,
    double? J,
    double? R,
    double? FeedRate,
    bool IsSupportedPlane);
