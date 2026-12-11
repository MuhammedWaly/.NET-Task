namespace FizzBuzz.Tests;

public class FizzBuzzDetectorTests
{
    private readonly FizzBuzzDetector _detector = new();

    [Fact]
    public void SampleText_ReturnsExpectedResult()
    {
        var input =
            "Mary had a little lamb\n" +
            "Little lamb, little lamb\n" +
            "Mary had a little lamb\n" +
            "It's fleece was white as snow";

        var expected =
            "Mary had Fizz little Buzz\n" +
            "Fizz lamb, little Fizz\n" +
            "Buzz had Fizz little lamb\n" +
            "FizzBuzz fleece was Fizz as Buzz";

        var result = _detector.GetOverlappings(input);

        Assert.Equal(expected, result.OutputString);
        Assert.Equal(9, result.Count);
    }

    [Fact]
    public void NullInput_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(() => _detector.GetOverlappings(null!));
    }

    [Fact]
    public void TooShortInput_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _detector.GetOverlappings("short"));
    }

    [Fact]
    public void TooLongInput_ThrowsException()
    {
        var input = new string('a', 101);

        Assert.Throws<ArgumentOutOfRangeException>(() => _detector.GetOverlappings(input));
    }

    [Fact]
    public void SymbolsAndPunctuation_AreSkipped()
    {
        var input = "first, second! third - fourth, fifth.";

        var result = _detector.GetOverlappings(input);

        Assert.Equal("first, second! Fizz - fourth, Buzz.", result.OutputString);
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void TwoWords_ReturnsZeroCount()
    {
        var input = "Hello world";

        var result = _detector.GetOverlappings(input);

        Assert.Equal("Hello world", result.OutputString);
        Assert.Equal(0, result.Count);
    }
}
