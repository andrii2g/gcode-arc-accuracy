namespace GCodeArcAccuracyAuditor.Cli;

public static class ExitCodes
{
    public const int Success = 0;
    public const int AuditViolations = 1;
    public const int InvalidArguments = 2;
    public const int InputOrParseFailure = 3;
}
