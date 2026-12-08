using Core;

namespace AoC_2026.Days;

public sealed class Day_08 : BaseDay
{
    private const long Part2Shift = 100_000_000_000_000L;

    private readonly string _seed;
    private readonly long _passwordStart;   // 1-based, as given in the puzzle
    private readonly int _passwordLength;

    public Day_08()
    {
        var lines = File.ReadAllLines(InputFilePath);
        _seed = LastToken(lines[0]);
        _passwordStart = long.Parse(LastToken(lines[1]));
        _passwordLength = int.Parse(LastToken(lines[2]));
    }

    private static string LastToken(string line) => line.Split(' ')[^1];

    public override ValueTask<string> Solve_1()
        => ValueTask.FromResult(ExtendAndRead(_seed, (int)_passwordStart, _passwordLength));

    public override ValueTask<string> Solve_2()
    {
        var firstPosition = _passwordStart + Part2Shift; // 1-based

        var password = new char[_passwordLength];
        for (var i = 0; i < password.Length; i++)
            password[i] = GetLetterAt(_seed, firstPosition + i);

        return new(new string(password));
    }

    /// <summary>
    /// Runs the string extension algorithm until the password is covered.
    /// Step N copies the N letters starting at the Nth letter (1-based),
    /// reversed, to the end of the string.
    /// </summary>
    private static string ExtendAndRead(string seed, int passwordStart, int passwordLength)
    {
        var firstIndex = passwordStart - 1;
        var endIndex = firstIndex + passwordLength; // exclusive

        // Step n appends n letters, so find how many steps are needed and the length.
        var steps = 0;
        var totalLength = seed.Length;
        while (totalLength < endIndex)
            totalLength += ++steps;

        Span<char> text = new char[totalLength];
        seed.CopyTo(text);

        var length = seed.Length;
        for (var step = 1; step <= steps; step++)
        {
            var dest = text.Slice(length, step);
            text.Slice(step - 1, step).CopyTo(dest);
            dest.Reverse();
            length += step;
        }

        return text.Slice(firstIndex, passwordLength).ToString();
    }

    /// <summary>Returns the letter at a 1-based position of the extended string.</summary>
    private static char GetLetterAt(string seed, long position)
    {
        if (position <= seed.Length)
            return seed[(int)position - 1]; // 0-based indexing

        // Step n appends n letters, so steps 1..n-1 contribute n(n-1)/2 letters.
        var offset = position - seed.Length;                  // 1-based within the appended text
        var step = FindStep(offset);
        var posInBlock = offset - step * (step - 1) / 2;      // 1..step

        // Step n copies positions n .. 2n-1, reversed, so block position q came from 2n - q.
        return GetLetterAt(seed, 2 * step - posInBlock);
    }

    /// <summary>Smallest n with n(n+1)/2 >= offset, i.e. the step that appended this letter.</summary>
    private static long FindStep(long offset)
    {
        var n = (long)Math.Ceiling((Math.Sqrt(8.0 * offset + 1) - 1) / 2);

        while (n * (n - 1) / 2 >= offset) n--;
        while (n * (n + 1) / 2 < offset) n++;

        return n;
    }
}