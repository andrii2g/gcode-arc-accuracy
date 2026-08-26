namespace GCodeArcAccuracyAuditor.Analysis;

public enum DiagnosticCode
{
    RadiusMismatch,
    ImpossibleRadiusArc,
    ZeroRadius,
    TinySweep,
    HugeRadiusTinyArc,
    RadiusToleranceExceeded,
    ChordErrorExceeded,
    InvalidFullCircle,
    UnsupportedPlane,
    MixedArcDefinition,
}

public static class DiagnosticCodeExtensions
{
    public static string Identifier(this DiagnosticCode code) => code switch
    {
        DiagnosticCode.RadiusMismatch => "ARC001",
        DiagnosticCode.ImpossibleRadiusArc => "ARC002",
        DiagnosticCode.ZeroRadius => "ARC003",
        DiagnosticCode.TinySweep => "ARC004",
        DiagnosticCode.HugeRadiusTinyArc => "ARC005",
        DiagnosticCode.RadiusToleranceExceeded => "ARC006",
        DiagnosticCode.ChordErrorExceeded => "ARC007",
        DiagnosticCode.InvalidFullCircle => "ARC008",
        DiagnosticCode.UnsupportedPlane => "ARC009",
        DiagnosticCode.MixedArcDefinition => "ARC010",
        _ => throw new ArgumentOutOfRangeException(nameof(code)),
    };
}
