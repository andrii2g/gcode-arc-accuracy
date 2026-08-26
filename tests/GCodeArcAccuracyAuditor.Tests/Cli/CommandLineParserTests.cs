using GCodeArcAccuracyAuditor.Cli;
using GCodeArcAccuracyAuditor.Geometry;

namespace GCodeArcAccuracyAuditor.Tests.Cli;

public sealed class CommandLineParserTests
{
    [Fact]
    public void HelpDoesNotRequireInput()
    {
        CommandLineParseResult result = new CommandLineParser().Parse(["--help"]);
        Assert.True(result.IsValid);
        Assert.True(result.ShowHelp);
    }

    [Fact]
    public void ApproximationModesAreMutuallyExclusive()
    {
        string input = typeof(CommandLineParserTests).Assembly.Location;
        CommandLineParseResult result = new CommandLineParser().Parse([input, "--segments", "4", "--segment-length", "0.5"]);
        Assert.False(result.IsValid);
        Assert.Contains("mutually exclusive", result.Error, StringComparison.Ordinal);
    }

    [Fact]
    public void ParsesInvariantNumericOptions()
    {
        string input = typeof(CommandLineParserTests).Assembly.Location;
        CommandLineParseResult result = new CommandLineParser().Parse(
            [input, "--max-chord-error", "0.02", "--radius-tolerance", "0.01", "--fail-on-warning"]);
        AuditCommandOptions options = Assert.IsType<AuditCommandOptions>(result.Options);
        Assert.Equal(ApproximationMode.MaximumChordError, options.Approximation.Mode);
        Assert.Equal(0.02, options.Approximation.Value);
        Assert.True(options.FailOnWarning);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("not-a-number")]
    public void RejectsInvalidSegmentCounts(string value)
    {
        string input = typeof(CommandLineParserTests).Assembly.Location;
        Assert.False(new CommandLineParser().Parse([input, "--segments", value]).IsValid);
    }
}
