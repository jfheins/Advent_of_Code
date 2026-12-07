using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using System.Numerics;

namespace Core.Test
{
    [TestClass]
    public class LinearSystemTests
    {
        [TestMethod]
        public void SolvesSimple2x2()
        {
            // 2x + y = 5, x - y = 1  →  x = 2, y = 1
            var result = LinearSystem.Solve(new long[,] { { 2, 1 }, { 1, -1 } }, [5, 1]);

            Assert.AreEqual(LinearSolutionStatus.Unique, result.Status);
            Assert.AreEqual(2, result.Rank);
            CollectionAssert.AreEqual(new BigInteger[] { 2, 1 }, result.Values);
        }

        [TestMethod]
        public void SwapsRowsWhenPivotIsZero()
        {
            // y + z = 5, x + z = 4, x + y = 3  →  x = 1, y = 2, z = 3
            var result = LinearSystem.Solve(new long[,] { { 0, 1, 1 }, { 1, 0, 1 }, { 1, 1, 0 } }, [5, 4, 3]);

            Assert.AreEqual(LinearSolutionStatus.Unique, result.Status);
            CollectionAssert.AreEqual(new BigInteger[] { 1, 2, 3 }, result.Values);
        }

        [TestMethod]
        public void ReportsFractionalSolutionExactly()
        {
            // 2x = 1, 3y = 2  →  x = 1/2, y = 2/3  →  3/6, 4/6
            var result = LinearSystem.Solve(new long[,] { { 2, 0 }, { 0, 3 } }, [1, 2]);

            Assert.AreEqual(LinearSolutionStatus.UniqueNonInteger, result.Status);
            Assert.AreEqual(new BigInteger(6), result.Denominator);
            CollectionAssert.AreEqual(new BigInteger[] { 3, 4 }, result.Numerators);
            _ = Assert.ThrowsExactly<InvalidOperationException>(() => result.Values);
        }

        [TestMethod]
        public void DetectsInconsistentSystem()
        {
            // Parallel planes: x + y + z = 1 and 2x + 2y + 2z = 3
            var result = LinearSystem.Solve(new long[,] { { 1, 1, 1 }, { 2, 2, 2 }, { 1, -1, 0 } }, [1, 3, 0]);

            Assert.AreEqual(LinearSolutionStatus.Inconsistent, result.Status);
        }

        [TestMethod]
        public void DetectsDuplicateEquationAsUnderdetermined()
        {
            var result = LinearSystem.Solve(new long[,] { { 1, 2 }, { 2, 4 } }, [3, 6]);

            Assert.AreEqual(LinearSolutionStatus.Underdetermined, result.Status);
            Assert.AreEqual(1, result.Rank);
        }

        [TestMethod]
        public void DetectsTooFewEquationsAsUnderdetermined()
        {
            var result = LinearSystem.Solve(new long[,] { { 1, 1, 1 }, { 1, -1, 2 } }, [6, 5]);

            Assert.AreEqual(LinearSolutionStatus.Underdetermined, result.Status);
            Assert.AreEqual(2, result.Rank);
        }

        [TestMethod]
        public void HandlesFreeColumnBeforePivotColumns()
        {
            // x does not appear at all, so it is a free column; later columns must still eliminate exactly.
            var result = LinearSystem.Solve(new long[,] { { 0, 2, 3 }, { 0, 4, -1 }, { 0, 1, 1 } }, [8, 2, 3]);

            Assert.AreEqual(LinearSolutionStatus.Underdetermined, result.Status);
            Assert.AreEqual(2, result.Rank);
        }

        [TestMethod]
        public void SolvesConsistentOverdeterminedSystem()
        {
            // x = 1, y = -2, z = 3 with one redundant equation
            var a = new long[,] { { 1, 1, 1 }, { 1, -1, 0 }, { 0, 1, 1 }, { 2, 0, 1 } };
            var result = LinearSystem.Solve(a, [2, 3, 1, 5]);

            Assert.AreEqual(LinearSolutionStatus.Unique, result.Status);
            Assert.AreEqual(3, result.Rank);
            CollectionAssert.AreEqual(new BigInteger[] { 1, -2, 3 }, result.Values);
        }

        [TestMethod]
        public void DetectsInconsistentOverdeterminedSystem()
        {
            var a = new long[,] { { 1, 0 }, { 0, 1 }, { 1, 1 } };
            var result = LinearSystem.Solve(a, [1, 2, 4]);

            Assert.AreEqual(LinearSolutionStatus.Inconsistent, result.Status);
        }

        [TestMethod]
        public void NormalisesNegativeDenominator()
        {
            // -2x = 3  →  x = -3/2 (pivot is negative)
            var result = LinearSystem.Solve(new long[,] { { -2 } }, [3]);

            Assert.AreEqual(LinearSolutionStatus.UniqueNonInteger, result.Status);
            Assert.AreEqual(new BigInteger(2), result.Denominator);
            CollectionAssert.AreEqual(new BigInteger[] { -3 }, result.Numerators);
        }

        [TestMethod]
        public void SolvesWithHugeCoefficients()
        {
            // Coefficients near 1e18 and a solution near 1e15 force the BigInteger path.
            var rng = new Random(42);
            const int n = 6;
            var a = new BigInteger[n, n];
            var x = new BigInteger[n];
            for (var j = 0; j < n; j++)
                x[j] = rng.NextInt64(-1_000_000_000_000_000, 1_000_000_000_000_000);
            for (var i = 0; i < n; i++)
                for (var j = 0; j < n; j++)
                    a[i, j] = rng.NextInt64(-1_000_000_000_000_000_000, 1_000_000_000_000_000_000);
            var b = Enumerable.Range(0, n).Select(i => Enumerable.Range(0, n).Aggregate(BigInteger.Zero, (s, j) => s + a[i, j] * x[j])).ToArray();

            var result = LinearSystem.Solve(a, b);

            Assert.AreEqual(LinearSolutionStatus.Unique, result.Status);
            CollectionAssert.AreEqual(x, result.Values);
        }

        [TestMethod]
        public void SolvesMediumSystemOnInt128Path()
        {
            // Small enough for Int128 but too big for long.
            var a = new long[,] { { 1_000_000, 3, 7 }, { 2, 999_999, 5 }, { 11, 13, 1_000_003 } };
            long[] x = [123_456, -654_321, 42];
            var b = new long[3];
            for (var i = 0; i < 3; i++)
                for (var j = 0; j < 3; j++)
                    b[i] += a[i, j] * x[j];

            var result = LinearSystem.Solve(a, b);

            Assert.AreEqual(LinearSolutionStatus.Unique, result.Status);
            CollectionAssert.AreEqual(x.Select(v => new BigInteger(v)).ToArray(), result.Values);
        }

        [TestMethod]
        public void DoesNotMutateInputs()
        {
            var a = new long[,] { { 0, 1, 1 }, { 1, 0, 1 }, { 1, 1, 0 } };
            long[] b = [5, 4, 3];
            var aCopy = (long[,])a.Clone();
            var bCopy = (long[])b.Clone();

            _ = LinearSystem.Solve(a, b);

            CollectionAssert.AreEqual(aCopy, a);
            CollectionAssert.AreEqual(bCopy, b);
        }

        [TestMethod]
        public void RejectsMismatchedDimensions()
        {
            _ = Assert.ThrowsExactly<ArgumentException>(() => LinearSystem.Solve(new long[,] { { 1, 2 } }, [1, 2]));
            _ = Assert.ThrowsExactly<ArgumentException>(() => LinearSystem.Solve(new long[1, 0], [1]));
        }

        [TestMethod]
        public void SolveSparseSolvesUniqueSystem()
        {
            // 2a + b = 5, a - b = 1  →  a = 2, b = 1
            var result = LinearSystem.SolveSparse<string>(
            [
                ([("a", 2), ("b", 1)], 5),
                ([("a", 1), ("b", -1)], 1),
            ]);

            Assert.AreEqual(LinearSolutionStatus.Unique, result.Status);
            Assert.IsTrue(result.IsUniqueInteger);
            Assert.AreEqual(2, result.Rank);
            Assert.AreEqual(2, result.Determined["a"]);
            Assert.AreEqual(1, result.Determined["b"]);
        }

        [TestMethod]
        public void SolveSparseExtractsDeterminedVariablesFromUnderdeterminedSystem()
        {
            // 2m - q - c = 0, 2m - q - f = 0, f = 10  →  c = 10 even though m and q are free
            var result = LinearSystem.SolveSparse<string>(
            [
                ([("m", 2), ("q", -1), ("c", -1)], 0),
                ([("m", 2), ("q", -1), ("f", -1)], 0),
                ([("f", 1)], 10),
            ]);

            Assert.AreEqual(LinearSolutionStatus.Underdetermined, result.Status);
            Assert.AreEqual(3, result.Rank);
            Assert.AreEqual(10, result.Determined["c"]);
            Assert.AreEqual(10, result.Determined["f"]);
            Assert.DoesNotContain("m", result.Determined.Keys);
            Assert.DoesNotContain("q", result.Determined.Keys);
        }

        [TestMethod]
        public void SolveSparseDetectsInconsistentSystem()
        {
            var result = LinearSystem.SolveSparse<string>(
            [
                ([("x", 1), ("y", 1)], 1),
                ([("x", 2), ("y", 2)], 3),
            ]);

            Assert.AreEqual(LinearSolutionStatus.Inconsistent, result.Status);
            Assert.IsEmpty(result.Determined);
        }

        [TestMethod]
        public void SolveSparseReportsFractionalSolution()
        {
            var result = LinearSystem.SolveSparse<string>(
            [
                ([("x", 2)], 1),
            ]);

            Assert.AreEqual(LinearSolutionStatus.UniqueNonInteger, result.Status);
            Assert.IsFalse(result.IsUniqueInteger);
            Assert.AreEqual(0.5, result.Determined["x"], 1e-9);
        }

        [TestMethod]
        public void SolveSparseRejectsEmptyUnknowns()
        {
            _ = Assert.ThrowsExactly<ArgumentException>(() => LinearSystem.SolveSparse<string>(
            [
                ([("x", 0)], 1),
            ]));
        }

        [TestMethod]
        public void SolveSparseSumsRepeatedVariables()
        {
            // a is between a and b  →  2a − a − b = 0, with b = 4
            var result = LinearSystem.SolveSparse<string>(
            [
                ([("a", 2), ("a", -1), ("b", -1)], 0),
                ([("b", 1)], 4),
            ]);

            Assert.AreEqual(LinearSolutionStatus.Unique, result.Status);
            Assert.AreEqual(4, result.Determined["a"]);
        }

        [TestMethod]
        public void SolveSparseSolvesEachRightHandSideIndependently()
        {
            // x + y = (3 | 1), x − y = (1 | 1), 2x + 2y = (6 | 5): the second column is inconsistent
            var results = LinearSystem.SolveSparse<string>(
            [
                ([("x", 1), ("y", 1)], [3, 1]),
                ([("x", 1), ("y", -1)], [1, 1]),
                ([("x", 2), ("y", 2)], [6, 5]),
            ]);

            Assert.HasCount(2, results);
            Assert.AreEqual(LinearSolutionStatus.Unique, results[0].Status);
            Assert.AreEqual(2, results[0].Determined["x"]);
            Assert.AreEqual(1, results[0].Determined["y"]);
            Assert.AreEqual(LinearSolutionStatus.Inconsistent, results[1].Status);
            Assert.AreEqual(2, results[1].Rank);
        }

        [TestMethod]
        public void SolveSparseRejectsMismatchedRightHandSides()
        {
            _ = Assert.ThrowsExactly<ArgumentException>(() => LinearSystem.SolveSparse<string>(
            [
                ([("x", 1)], [1, 2]),
                ([("y", 1)], [1]),
            ]));
        }
    }
}
