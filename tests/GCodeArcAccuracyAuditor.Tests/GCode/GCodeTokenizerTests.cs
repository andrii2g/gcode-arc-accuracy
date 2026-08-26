using GCodeArcAccuracyAuditor.GCode;

namespace GCodeArcAccuracyAuditor.Tests.GCode;

public sealed class GCodeTokenizerTests
{
    private readonly GCodeTokenizer tokenizer = new();

    [Fact]
    public void TokenizesCompactWordsAndNumericVariants()
    {
        GCodeLine line = tokenizer.Tokenize(7, "G2X10.5Y-2.25I.5J-.5F1e+3");

        Assert.Equal(['G', 'X', 'Y', 'I', 'J', 'F'], line.Words.Select(word => word.Letter));
        Assert.Equal([2, 10.5, -2.25, 0.5, -0.5, 1000], line.Words.Select(word => word.Value));
        Assert.Equal(7, line.LineNumber);
    }

    [Fact]
    public void IgnoresSemicolonAndParenthesizedComments()
    {
        GCodeLine line = tokenizer.Tokenize(1, "G2 X10 (outer arc) Y10 I5 J0 ; finish");

        Assert.Equal(5, line.Words.Count);
        Assert.Equal("outer arc finish", line.Comment);
    }

    [Fact]
    public void MalformedNumberIncludesLineAndSource()
    {
        GCodeParseException exception = Assert.Throws<GCodeParseException>(() => tokenizer.Tokenize(12, "G2 X1e"));

        Assert.Equal(12, exception.LineNumber);
        Assert.Contains("G2 X1e", exception.Message, StringComparison.Ordinal);
    }
}
