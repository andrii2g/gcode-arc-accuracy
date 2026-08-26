using GCodeArcAccuracyAuditor.Analysis;
using GCodeArcAccuracyAuditor.Cli;
using GCodeArcAccuracyAuditor.GCode;
using GCodeArcAccuracyAuditor.Geometry;
using GCodeArcAccuracyAuditor.Reporting;
using GCodeArcAccuracyAuditor.Reporting.Svg;

namespace GCodeArcAccuracyAuditor;

internal static class Program
{
    public static int Main(string[] args)
    {
        CommandLineParseResult parsed = new CommandLineParser().Parse(args);
        if (parsed.ShowHelp)
        {
            Console.Out.WriteLine(CommandLineParser.HelpText);
            return ExitCodes.Success;
        }

        if (!parsed.IsValid)
        {
            Console.Error.WriteLine($"Error: {parsed.Error}");
            Console.Error.WriteLine();
            Console.Error.WriteLine(CommandLineParser.HelpText);
            return ExitCodes.InvalidArguments;
        }

        AuditCommandOptions command = parsed.Options!;
        double chordPolicy = command.Approximation.Mode == ApproximationMode.MaximumChordError
            ? command.Approximation.Value
            : 0.05;
        AuditOptions options = new()
        {
            Approximation = command.Approximation,
            RadiusTolerance = command.RadiusTolerance,
            TinySweepDegrees = command.TinySweepDegrees,
            HugeRadius = command.HugeRadius,
            MaximumAllowedChordError = chordPolicy,
        };

        try
        {
            AuditReport report = new AuditRunner().RunFile(command.InputPath, options);
            new ConsoleReporter().Write(Console.Out, report, options);
            if (command.SvgPath is not null)
            {
                new SvgReportWriter().Write(command.SvgPath, report, chordPolicy);
            }

            if (command.WorstArcSvgPath is not null && report.Summary.WorstArc is not null)
            {
                new SvgWorstArcWriter().Write(command.WorstArcSvgPath, report.Summary.WorstArc);
            }

            bool violation = report.Summary.ErrorCount > 0 ||
                report.Summary.InvalidArcCount > 0 ||
                (command.FailOnWarning && report.Summary.WarningCount > 0);
            return violation ? ExitCodes.AuditViolations : ExitCodes.Success;
        }
        catch (GCodeParseException exception)
        {
            Console.Error.WriteLine(exception.Message);
            return ExitCodes.InputOrParseFailure;
        }
        catch (IOException exception)
        {
            Console.Error.WriteLine($"I/O failure: {exception.Message}");
            return ExitCodes.InputOrParseFailure;
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.Error.WriteLine($"Access failure: {exception.Message}");
            return ExitCodes.InputOrParseFailure;
        }
    }
}
