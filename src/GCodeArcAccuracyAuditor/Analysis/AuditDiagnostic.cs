namespace GCodeArcAccuracyAuditor.Analysis;

public sealed record AuditDiagnostic(
    DiagnosticCode Code,
    DiagnosticSeverity Severity,
    int LineNumber,
    string Message,
    IReadOnlyDictionary<string, double>? Details = null);
