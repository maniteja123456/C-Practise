string input = Console.ReadLine() ?? string.Empty;

if (!int.TryParse(input, out int n))
{
    Console.WriteLine("Please enter a valid integer.");
    return;
}

Fizz_Buzz fizzBuzz = new();
fizzBuzz.Print(n);

Count_Digits countDigits = new();
Console.WriteLine(countDigits.Count(n));