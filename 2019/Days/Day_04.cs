namespace AoC_2019.Days;

public sealed class Day_04 : BaseDay
{
    private readonly string _start;
    private readonly string _end;

    public Day_04()
    {
        var input = File.ReadAllText(InputFilePath).Trim().Split('-');
        _start = input[0];
        _end = input[1];
    }

    public override async ValueTask<string> Solve_1()
    {
        return NonDecreasingSequences(_start, _end).Count(HasRunsOf2OrMore).ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        return NonDecreasingSequences(_start, _end).Count(HasRunsOf2).ToString();
    }

    private static bool HasRunsOf2OrMore(char[] code)
    {
        var last = 'x';
        foreach (var digit in code)
        {
            if (digit == last)
                return true;
            last = digit;
        }

        return false;
    }

    private static bool HasRunsOf2(char[] code)
    {
        var last = 'x';
        var run = 0;
        foreach (var digit in code)
        {
            if (digit != last && run == 2)
                return true;

            run = digit == last ? run + 1 : 1;
            last = digit;
        }

        return run == 2;
    }

    /// <summary>Yields the same array every time, so look at it before moving on.</summary>
    private static IEnumerable<char[]> NonDecreasingSequences(string start, string end)
    {
        var current = start.ToCharArray();

        // Ensure that the first number is already non-decreasing
        var last = '0';
        for (var i = 0; i < current.Length; i++)
        {
            if (current[i] < last)
                current[i] = last;
            last = current[i];
        }

        while (current.AsSpan().SequenceCompareTo(end) <= 0)
        {
            yield return current;

            // Find the last digit that is not 9, increase it and set all digits to its right to the same digit.
            // For example 345599 becomes 345666
            var idx = Array.FindLastIndex(current, c => c != '9');
            if (idx < 0)
                yield break;
            Array.Fill(current, (char)(current[idx] + 1), idx, current.Length - idx);
        }
    }
}
