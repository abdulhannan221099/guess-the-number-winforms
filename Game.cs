using System;

namespace GuessNumber
{
    internal enum GuessResult { Higher, Lower, Correct }

    internal sealed class Game
    {
        private readonly int secret;
        public int Lower { get; private set; }
        public int Upper { get; private set; }

        public Game(int limit, Random random)
        {
            if (limit < 10 || limit > 10000)
                throw new ArgumentOutOfRangeException(nameof(limit));

            Lower = 1;
            Upper = limit;
            secret = random.Next(1, limit);
        }

        public int LimitGuess(int guess)
        {
            return Math.Min(Upper, Math.Max(Lower, guess));
        }

        public GuessResult Check(int guess)
        {
            guess = LimitGuess(guess);
            if (guess < secret)
            {
                Lower = guess;
                return GuessResult.Higher;
            }

            if (guess > secret)
            {
                Upper = guess;
                return GuessResult.Lower;
            }

            return GuessResult.Correct;
        }
    }
}
