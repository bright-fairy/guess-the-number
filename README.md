## Guess The Number

### Overview

Guess The Number is a simple console game where the program picks a secret integer between 1 and 50 (inclusive). The player tries to discover the secret number by entering guesses; after each guess, the program indicates whether the guess is lower or higher than the secret number.

### How to Play

- The program prompts you to enter an integer between 1 and 50.
- Type your guess and press Enter.
- The game responds with one of the following messages:
  - "<your guess> is less than the secret number." — your guess is too low.
  - "<your guess> is greater than the secret number." — your guess is too high.
- Keep guessing until you find the secret number. When you succeed, the program reports how many moves (guesses) you used.

### Running Locally

**Prerequisites:**
- .NET 8 SDK

To run the game from the repository root, execute the following command:

```
dotnet run --project guessTheNumber
```

Alternatively, you can open the project in Visual Studio and run it from there.

### Example Session

```
Hello, Guess The Number (1-50): 25
25 is less than the secret number.
Try Guess The Number: 40
40 is greater than the secret number.
Try Guess The Number: 33
You guessed the right number in 3 moves.
```
