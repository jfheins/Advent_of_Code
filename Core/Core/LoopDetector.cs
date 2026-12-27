using System;
using System.Diagnostics;

namespace Core;

public class LoopDetector(int windowSize = 100)
{
    /// <summary>
    /// Maximum loop length that can be found
    /// </summary>
    public int WindowSize { get; } = windowSize;

    public int LastIteration { get; private set; }
    public bool HasLoop { get; private set; }
    public int LoopSize { get; private set; }

    public int MinLoopCheckSize { get; init; } = 1;

    private readonly long[] _pastValues = new long[windowSize * 2];

    public void Feed(int iteration, long value)
    {
        Array.Copy(_pastValues, 0, _pastValues, 1, _pastValues.Length - 1);
        _pastValues[0] = value;
        LastIteration = iteration;
        if (iteration > WindowSize)
            DetectLoop();
    }

    public void DetectLoop()
    {
        for (var loopSize = MinLoopCheckSize; loopSize <= WindowSize; loopSize++)
        {
            var checkCount = (_pastValues.Length / loopSize) - 1;
            ReadOnlySpan<long> reference = _pastValues.AsSpan(0, loopSize);
            var allEqual = true;
            for (var i = 1; i <= checkCount; i++)
            {
                var checkSpan = _pastValues.AsSpan(i * loopSize, loopSize);
                allEqual = allEqual && reference.SequenceEqual(checkSpan);
                if (!allEqual)
                    break;
            }

            if (allEqual)
            {
                HasLoop = true;
                LoopSize = loopSize;
                break;
            }
        }
    }

    public long Extrapolate(int targetIter)
    {
        Debug.Assert(HasLoop);
        var remainder = (targetIter - LastIteration) % LoopSize;
        return _pastValues[LoopSize - remainder];
    }
}
