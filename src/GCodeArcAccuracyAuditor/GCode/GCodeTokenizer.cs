using System.Globalization;

namespace GCodeArcAccuracyAuditor.GCode;

public sealed class GCodeTokenizer
{
    public GCodeLine Tokenize(int lineNumber, string rawText)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(lineNumber);
        ArgumentNullException.ThrowIfNull(rawText);

        List<GCodeWord> words = [];
        List<string> comments = [];
        int index = 0;

        while (index < rawText.Length)
        {
            char current = rawText[index];
            if (current == ';')
            {
                comments.Add(rawText[(index + 1)..].Trim());
                break;
            }

            if (current == '(')
            {
                int close = rawText.IndexOf(')', index + 1);
                if (close < 0)
                {
                    throw new GCodeParseException(lineNumber, rawText, "Unterminated parenthesized comment.");
                }

                comments.Add(rawText[(index + 1)..close].Trim());
                index = close + 1;
                continue;
            }

            if (char.IsWhiteSpace(current))
            {
                index++;
                continue;
            }

            if (!char.IsLetter(current))
            {
                throw new GCodeParseException(lineNumber, rawText, $"Unexpected character '{current}'.");
            }

            int tokenStart = index++;
            int numberStart = index;
            if (index < rawText.Length && (rawText[index] == '+' || rawText[index] == '-'))
            {
                index++;
            }

            bool hasDigits = false;
            while (index < rawText.Length && char.IsDigit(rawText[index]))
            {
                hasDigits = true;
                index++;
            }

            if (index < rawText.Length && rawText[index] == '.')
            {
                index++;
                while (index < rawText.Length && char.IsDigit(rawText[index]))
                {
                    hasDigits = true;
                    index++;
                }
            }

            if (!hasDigits)
            {
                throw new GCodeParseException(lineNumber, rawText, $"Word '{current}' has no numeric value.");
            }

            if (index < rawText.Length && (rawText[index] == 'e' || rawText[index] == 'E'))
            {
                int exponentStart = index++;
                if (index < rawText.Length && (rawText[index] == '+' || rawText[index] == '-'))
                {
                    index++;
                }

                int exponentDigits = index;
                while (index < rawText.Length && char.IsDigit(rawText[index]))
                {
                    index++;
                }

                if (exponentDigits == index)
                {
                    throw new GCodeParseException(lineNumber, rawText, $"Invalid exponent at column {exponentStart + 1}.");
                }
            }

            string token = rawText[tokenStart..index];
            string number = rawText[numberStart..index];
            if (!double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) || !double.IsFinite(value))
            {
                throw new GCodeParseException(lineNumber, rawText, $"Invalid numeric word '{token}'.");
            }

            words.Add(new GCodeWord(char.ToUpperInvariant(current), value, token));
        }

        string? comment = comments.Count == 0 ? null : string.Join(" ", comments.Where(value => value.Length > 0));
        return new GCodeLine(lineNumber, rawText, words, comment);
    }
}
