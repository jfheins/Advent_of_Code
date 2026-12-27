using System.Numerics;

namespace AoC_2020.Days;

public sealed class Day_25 : BaseDay
{
    private readonly int[] _numbers;

    public Day_25()
    {
        var input = File.ReadAllLines(InputFilePath);
        _numbers = input.Select(int.Parse).ToArray();
    }

    public override async ValueTask<string> Solve_1()
    {
        const int mod = 20201227;

        static BigInteger Transform(long value, int loops)
            => BigInteger.ModPow(value, loops, mod);

        //var cardLoops = GetLoops(_numbers[0], mod);
        var doorLoops = GetLoops(_numbers[1], mod);

        var key = Transform(_numbers[0], doorLoops);
        return key.ToString();
    }

    private int GetLoops(int v, int mod)
    {
        const long subject = 7L;
        var val = 1L;
        var loops = 0;
        while (val != v)
        {
            loops++;
            val = checked(val * subject) % mod;
        }
        return loops;
    }

    public override async ValueTask<string> Solve_2() => "-";
}
