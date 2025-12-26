// See https://aka./new-console-template for more information
using System.Security.Cryptography;

var sceretNumber = RandomNumberGenerator.GetInt32(1, 51);
var moves = 1;
Console.Write("Hello, Guess The Number (1-50): ");
var guessedNumber = int.Parse(Console.ReadLine());
while (!sceretNumber.Equals(guessedNumber))
{
    if (guessedNumber < sceretNumber)
    {
        Console.WriteLine($"{guessedNumber} is the less than the sceret number.");
    }
    else
    {
        Console.WriteLine($"{guessedNumber} is the greater than the sceret number.");
    }

    Console.Write("Try Guess The Number: ");
    guessedNumber = int.Parse(Console.ReadLine());
    moves++;
}

Console.WriteLine($"you guessed the right number in {moves} moves.");
