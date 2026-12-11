using FizzBuzz;

var input =
    "Mary had a little lamb\n" +
    "Little lamb, little lamb\n" +
    "Mary had a little lamb\n" +
    "It's fleece was white as snow";

var detector = new FizzBuzzDetector();
var result = detector.GetOverlappings(input);

Console.WriteLine("output string:");
Console.WriteLine(result.OutputString);
Console.WriteLine();
Console.WriteLine($"count: {result.Count}");
