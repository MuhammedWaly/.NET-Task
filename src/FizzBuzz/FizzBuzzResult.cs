namespace FizzBuzz;

public class FizzBuzzResult
{
    public string OutputString { get; }
    public int Count { get; }

    public FizzBuzzResult(string outputString, int count)
    {
        OutputString = outputString;
        Count = count;
    }
}
