using System.Numerics;
using Core;

namespace AoC_2019.Days;

public sealed class Day_22 : BaseDay
{
    private readonly string[] _input;

    public Day_22()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    public override async ValueTask<string> Solve_1()
    {
        const long deckSize = 10007;
        var (factor, offset) = SimplifySteps(deckSize);
        return (2019 * factor + offset).Modulo(deckSize).ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        const long deckSize = 119315717514047;
        const long repetitions = 101741582076661;
        var (factor, offset) = SimplifySteps(deckSize);

        // Applying x => m * x + b repeatedly yields m^reps * x + b * (1 - m^reps) / (1 - m)
        var finalFactor = BigInteger.ModPow(factor, repetitions, deckSize);
        var finalOffset = offset * Divide(1 - finalFactor, 1 - factor, deckSize);

        // mx + b = 2020
        // => x = (2020 - b) / m
        return Divide(2020 - finalOffset, finalFactor, deckSize).ToString();
    }

    private static BigInteger Divide(BigInteger numerator, BigInteger denominator, long ringSize)
    {
        // Multiplicative inverse element
        var inverse = ChineseRemainderTheorem.ModInverse((long)Mod(denominator, ringSize), ringSize);
        return Mod(numerator * inverse, ringSize);
    }

    private static BigInteger Mod(BigInteger value, long ringSize)
    {
        var r = value % ringSize;
        return r < 0 ? r + ringSize : r;
    }

    /// <summary>The whole shuffle moves the card at position x to factor * x + offset.</summary>
    private (long factor, long offset) SimplifySteps(long deckSize)
    {
        var factor = 1L;
        var offset = 0L;
        foreach (var command in _input)
        {
            checked
            {
                if (command == "deal into new stack")
                {
                    factor = -factor;
                    offset = -offset - 1;
                }
                else if (command.StartsWith("deal with increment"))
                {
                    var increment = command.ParseInts(1)[0];
                    factor *= increment;
                    offset *= increment;
                }
                else if (command.StartsWith("cut"))
                {
                    offset -= command.ParseInts(1)[0];
                }
                else
                    throw new FormatException($"Unknown command: {command}");
            }

            factor = factor.Modulo(deckSize);
            offset = offset.Modulo(deckSize);
        }

        return (factor, offset);
    }
}
