namespace AoC_2019.Days;

public sealed class Day_16 : BaseDay
{
    private const int PhaseCount = 100;
    private readonly int[] _input;

    public Day_16()
    {
        _input = File.ReadAllText(InputFilePath).Trim().Select(c => c - '0').ToArray();
    }

    public override async ValueTask<string> Solve_1()
    {
        return CalculateMessage(_input.ToArray(), 0);
    }

    public override async ValueTask<string> Solve_2()
    {
        var signal = Enumerable.Repeat(_input, 10000).SelectMany(x => x).ToArray();
        var messageOffset = int.Parse(string.Concat(_input.Take(7)));
        return CalculateMessage(signal, messageOffset);
    }

    private static string CalculateMessage(int[] signals, int offset)
    {
        for (var phase = 0; phase < PhaseCount; phase++)
            CalculateNextPhase(signals, offset);

        return string.Concat(signals.Skip(offset).Take(8));
    }

    private static void CalculateNextPhase(int[] signals, int start)
    {
        if (start < signals.Length / 2)
        {
            var oldSignals = signals.ToArray();
            for (var i = start; i < signals.Length / 2; i++)
                signals[i] = CalculateSignal(oldSignals, i);

            start = signals.Length / 2;
        }

        // Crucial optimization for high starting indices (makes the algorithm linear in input length)
        var value = 0L;
        for (var i = signals.Length - 1; i >= start; i--)
        {
            value += signals[i];
            signals[i] = Normalize(value);
        }
    }

    private static int CalculateSignal(int[] oldSignals, int index)
    {
        ReadOnlySpan<int> basePattern = [0, 1, 0, -1];
        var signal = 0;
        for (var j = index; j < oldSignals.Length; j++)
        {
            var patternIdx = (j + 1) / (index + 1) % 4;
            signal += basePattern[patternIdx] * oldSignals[j];
        }

        return Normalize(signal);
    }

    private static int Normalize(long v) => (int)(Math.Abs(v) % 10);
}
