using System.Text;

namespace FizzBuzz;

public class FizzBuzzDetector
{
    private const int MinLength = 7;
    private const int MaxLength = 100;

    public FizzBuzzResult GetOverlappings(string input)
    {
        ValidateInput(input);

        var output = new StringBuilder();
        var currentWord = new StringBuilder();
        int wordCount = 0;
        int coincidences = 0;

        for (int i = 0; i < input.Length; i++)
        {
            if (!IsWordCharacter(input, i))
            {
                output.Append(input[i]);
                continue;
            }

            currentWord.Append(input[i]);

            if (i + 1 < input.Length && IsWordCharacter(input, i + 1))
            {
                continue;
            }

            wordCount++;

            if (TryAppendFizzBuzz(output, wordCount))
            {
                coincidences++;
            }
            else
            {
                output.Append(currentWord);
            }

            currentWord.Clear();
        }

        return new FizzBuzzResult(output.ToString(), coincidences);
    }

    private static bool TryAppendFizzBuzz(StringBuilder output, int wordPosition)
    {
        if (wordPosition % 3 == 0 && wordPosition % 5 == 0)
        {
            output.Append("FizzBuzz");
            return true;
        }

        if (wordPosition % 3 == 0)
        {
            output.Append("Fizz");
            return true;
        }

        if (wordPosition % 5 == 0)
        {
            output.Append("Buzz");
            return true;
        }

        return false;
    }

    private static void ValidateInput(string input)
    {
        if (input == null)
        {
            throw new ArgumentNullException(nameof(input), "Input string cannot be null.");
        }

        if (input.Length < MinLength || input.Length > MaxLength)
        {
            throw new ArgumentOutOfRangeException(
                nameof(input),
                $"Input length must be between {MinLength} and {MaxLength} characters.");
        }
    }

    private static bool IsWordCharacter(string text, int index)
    {
        char current = text[index];

        if (IsAlphanumeric(current))
        {
            return true;
        }

        if (current != '\'')
        {
            return false;
        }

        if (index == 0 || index == text.Length - 1)
        {
            return false;
        }

        return IsAlphanumeric(text[index - 1]) && IsAlphanumeric(text[index + 1]);
    }

    private static bool IsAlphanumeric(char c)
    {
        if (c >= 'a' && c <= 'z')
        {
            return true;
        }

        if (c >= 'A' && c <= 'Z')
        {
            return true;
        }

        if (c >= '0' && c <= '9')
        {
            return true;
        }

        return false;
    }
}
