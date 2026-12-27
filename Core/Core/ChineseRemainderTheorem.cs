using System;
using System.Collections.Generic;
using System.Linq;

namespace Core;

/// <summary>Solves systems of simultaneous congruences <c>x ≡ remainder (mod modulus)</c>.</summary>
public static class ChineseRemainderTheorem
{
    /// <summary>
    /// Smallest non-negative x with <c>x ≡ remainders[i] (mod moduli[i])</c> for every i.
    /// </summary>
    /// <param name="moduli">Pairwise coprime moduli, each at least 2. Their product has to fit into a <c>long</c>.</param>
    /// <param name="remainders">One remainder per modulus; may be negative or larger than the modulus.</param>
    public static long Solve(IReadOnlyList<long> moduli, IReadOnlyList<long> remainders)
    {
        if (moduli.Count != remainders.Count)
            throw new ArgumentException("Need exactly one remainder per modulus.", nameof(remainders));

        var product = moduli.Aggregate(1L, (a, b) => checked(a * b));
        var sum = Int128.Zero;
        for (var i = 0; i < moduli.Count; i++)
        {
            var others = product / moduli[i];
            var term = (Int128)remainders[i].Modulo(moduli[i]) * ModInverse(others, moduli[i]) % moduli[i];
            sum += term * others;
        }

        return (long)(sum % product);
    }

    /// <summary>
    /// The x in <c>[1, modulo)</c> with <c>number * x ≡ 1 (mod modulo)</c>. Both numbers must be coprime.
    /// </summary>
    public static long ModInverse(long number, long modulo)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(number, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(modulo, 2);

        // Extended Euclidean algorithm, tracking only the coefficient of number.
        var (oldRemainder, remainder) = (modulo, number % modulo);
        var (oldCoefficient, coefficient) = (0L, 1L);
        while (remainder > 0)
        {
            var quotient = oldRemainder / remainder;
            (oldRemainder, remainder) = (remainder, oldRemainder - quotient * remainder);
            (oldCoefficient, coefficient) = (coefficient, oldCoefficient - quotient * coefficient);
        }

        if (oldRemainder != 1)
            throw new ArgumentException($"{number} has no inverse modulo {modulo}: they are not coprime.");

        return oldCoefficient.Modulo(modulo);
    }
}
