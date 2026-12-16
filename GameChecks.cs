using System;
using GuessNumber;

internal static class GameChecks
{
    private sealed class FixedRandom : Random
    {
        public override int Next(int minValue, int maxValue)
        {
            if (minValue != 1 || maxValue != 100) throw new Exception("Wrong secret range.");
            return 50;
        }
    }

    private static void Check(bool success, string message)
    {
        if (!success) throw new Exception(message);
    }

    private static void Main()
    {
        var game = new Game(100, new FixedRandom());
        Check(game.Lower == 1 && game.Upper == 100, "Initial range");
        Check(game.Check(25) == GuessResult.Higher && game.Lower == 25, "Low guess");
        Check(game.Check(80) == GuessResult.Lower && game.Upper == 80, "High guess");
        Check(game.LimitGuess(1) == 25 && game.LimitGuess(100) == 80, "Clamping");
        Check(game.Check(50) == GuessResult.Correct, "Correct guess");
        Check(new Game(10, new Random()).Upper == 10, "Minimum range");
        Check(new Game(10000, new Random()).Upper == 10000, "Maximum range");
        bool rejected = false;
        try { new Game(9, new Random()); }
        catch (ArgumentOutOfRangeException) { rejected = true; }
        Check(rejected, "Invalid limit");
        Console.WriteLine("8 gameplay checks passed.");
    }
}
