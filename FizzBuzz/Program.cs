string? input = @"Mary had a little lamb
Little lamb, little lamb
Mary had a little lamb
It's fleece was white as snow";

string output = (input == null) ? "Input string cannot be null" :
(input.Length >= 7 && input.Length <= 100) ? "Length of the input string must be between 7 and 100 characters" :
FizzBuzz.FizzBuzzDetector.GetOverlappings(input);

Console.WriteLine(output);

