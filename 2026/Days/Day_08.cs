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
        var firstIndex = _passwordStart + Part2Shift - 1; // puzzle is 1-based, we are 0-based

        var password = new char[_passwordLength];
        for (var i = 0; i < password.Length; i++)
            password[i] = GetLetterAt(_seed, firstIndex + i);

        return ValueTask.FromResult(new string(password));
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

    /// <summary>
    /// Returns the letter at a 0-based index of the (conceptually infinite) extended string.
    /// Recurses back to the position the letter was copied from, until it lands in the seed.
    /// </summary>
    private static char GetLetterAt(string seed, long index)
    {
        if (index < seed.Length)
            return seed[(int)index];

        // Letters appended by steps 1, 2, 3, ... form blocks of length 1, 2, 3, ...
        // Use zero-based stepIndex = step - 1, so the block has stepIndex + 1 letters
        // and starts stepIndex * (stepIndex + 1) / 2 letters after the seed.
        var offset = index - seed.Length;
        var stepIndex = FindStepIndex(offset);
        var posInBlock = offset - stepIndex * (stepIndex + 1) / 2; // 0..stepIndex

        // The block is the reversed slice [stepIndex .. 2 * stepIndex] of the string,
        // so position j in the block was copied from 2 * stepIndex - j.
        return GetLetterAt(seed, 2 * stepIndex - posInBlock);
    }

    /// <summary>
    /// Largest k with k * (k + 1) / 2 &lt;= offset, i.e. the (zero-based) step whose block contains offset.
    /// </summary>
    private static long FindStepIndex(long offset)
    {
        var k = (long)((Math.Sqrt(8.0 * offset + 1) - 1) / 2);

        // Fix up any floating-point error from the sqrt estimate.
        while (k * (k + 1) / 2 > offset) k--;
        while ((k + 1) * (k + 2) / 2 <= offset) k++;

        return k;
    }
}