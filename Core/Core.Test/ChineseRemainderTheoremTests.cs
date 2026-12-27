using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Core.Test;

[TestClass]
public class ChineseRemainderTheoremTests
{
    [TestMethod]
    [DataRow(new long[] { 3, 5, 7 }, new long[] { 2, 3, 2 }, 23)]
    [DataRow(new long[] { 17, 13, 19 }, new long[] { 0, -2, -3 }, 3417)]
    [DataRow(new long[] { 7 }, new long[] { 10 }, 3)]
    public void SolvesCongruences(long[] moduli, long[] remainders, long expected)
        => Assert.AreEqual(expected, ChineseRemainderTheorem.Solve(moduli, remainders));

    [TestMethod]
    public void DoesNotOverflowForLargeModuli()
    {
        const long a = 2_147_483_647;
        const long b = 4_294_967_291;
        const long x = a * b - 1;

        Assert.AreEqual(x, ChineseRemainderTheorem.Solve([a, b], [x % a, x % b]));
    }

    [TestMethod]
    public void RejectsModuliThatShareAFactor()
        => Assert.ThrowsExactly<ArgumentException>(() => ChineseRemainderTheorem.Solve([4, 6], [1, 3]));

    [TestMethod]
    public void RejectsInvalidArguments()
    {
        Assert.ThrowsExactly<ArgumentException>(() => ChineseRemainderTheorem.Solve([3, 5], [1]));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ChineseRemainderTheorem.ModInverse(0, 5));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ChineseRemainderTheorem.ModInverse(3, 1));
    }

    [TestMethod]
    public void ModInverseMultipliesToOne()
    {
        for (var number = 1; number < 200; number++)
        {
            if (number % 101 != 0)
                Assert.AreEqual(1, number * ChineseRemainderTheorem.ModInverse(number, 101) % 101);
        }
    }
}
