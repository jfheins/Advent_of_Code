using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using Core.Combinatorics;

namespace Core.Test
{
    [TestClass]
    public class FastCombinationsTests
    {
        [TestMethod]
        public void ProducesLexicographicPairs()
        {
            var result = new FastCombinations<char>("ABCD", 2).Select(c => string.Concat(c)).ToList();

            CollectionAssert.AreEqual(new[] { "AB", "AC", "AD", "BC", "BD", "CD" }, result);
        }

        [TestMethod]
        public void ProducesLexicographicMultisetsWithRepetition()
        {
            var result = new FastCombinations<char>("ABC", 2, GenerateOption.WithRepetition).Select(c => string.Concat(c)).ToList();

            CollectionAssert.AreEqual(new[] { "AA", "AB", "AC", "BB", "BC", "CC" }, result);
        }

        [TestMethod]
        [DataRow(5, 1, GenerateOption.WithoutRepetition)]
        [DataRow(6, 3, GenerateOption.WithoutRepetition)]
        [DataRow(7, 7, GenerateOption.WithoutRepetition)]
        [DataRow(9, 4, GenerateOption.WithoutRepetition)]
        [DataRow(4, 3, GenerateOption.WithRepetition)]
        [DataRow(5, 2, GenerateOption.WithRepetition)]
        public void MatchesBruteForce(int n, int k, GenerateOption type)
        {
            var values = Enumerable.Range(10, n).ToArray();
            var fast = new FastCombinations<int>(values, k, type);

            var expected = BruteForce(values, k, type == GenerateOption.WithRepetition).Select(c => string.Join(",", c)).ToList();
            var actual = fast.Select(c => string.Join(",", c)).ToList();

            Assert.AreEqual(expected.Count, fast.Count);
            CollectionAssert.AreEqual(expected, actual);
        }

        /// <summary>Reference implementation: recursive choice of non-decreasing (or strictly increasing) indices.</summary>
        private static IEnumerable<int[]> BruteForce(int[] values, int k, bool withRepetition)
        {
            return Recurse(0, []);

            IEnumerable<int[]> Recurse(int start, int[] prefix)
            {
                if (prefix.Length == k)
                {
                    yield return prefix;
                    yield break;
                }
                for (var i = start; i < values.Length; i++)
                    foreach (var c in Recurse(withRepetition ? i : i + 1, [.. prefix, values[i]]))
                        yield return c;
            }
        }

        [TestMethod]
        public void ForeachMatchesLinqAndCount()
        {
            var combinations = new FastCombinations<int>(Enumerable.Range(0, 12), 4);
            var viaLinq = combinations.Select(c => string.Join(",", c)).ToList();

            var viaForeach = new List<string>();
            foreach (var c in combinations)
                viaForeach.Add(string.Join(",", c.ToArray()));

            Assert.AreEqual(495, combinations.Count);
            CollectionAssert.AreEqual(viaLinq, viaForeach);
            Assert.AreEqual(viaLinq.Count, viaLinq.Distinct().Count());
        }

        [TestMethod]
        public void LinqReusesBufferUnlessCopied()
        {
            var shared = new FastCombinations<int>([1, 2, 3], 2).ToList();
            Assert.AreEqual(1, shared.Distinct().Count()); // same buffer every time

            var copied = new FastCombinations<int>([1, 2, 3], 2).Select(c => c.ToArray()).ToList();
            CollectionAssert.AreEqual(new[] { 1, 2 }, copied[0]);
            CollectionAssert.AreEqual(new[] { 2, 3 }, copied[2]);
        }

        [TestMethod]
        public void HandlesEdgeCases()
        {
            Assert.AreEqual(1, new FastCombinations<int>([1, 2, 3], 0).Count());
            Assert.AreEqual(0, new FastCombinations<int>([1, 2], 3).Count());
            Assert.AreEqual(0, new FastCombinations<int>([], 1).Count());
            Assert.AreEqual(0, new FastCombinations<int>([], 2, GenerateOption.WithRepetition).Count());
            Assert.AreEqual(1, new FastCombinations<int>([1, 2, 3], 3).Count());
        }

        [TestMethod]
        public void StaysFinishedAfterEnd()
        {
            var e = new FastCombinations<int>([1, 2], 2).GetEnumerator();
            Assert.IsTrue(e.MoveNext());
            Assert.IsFalse(e.MoveNext());
            Assert.IsFalse(e.MoveNext());
        }

        [TestMethod]
        public void ComputesLargeCountsAndRejectsOverflow()
        {
            Assert.AreEqual(4_455_100, new FastCombinations<int>(Enumerable.Range(0, 300), 3).Count);
            _ = Assert.ThrowsExactly<OverflowException>(() => new FastCombinations<int>(Enumerable.Range(0, 200), 100));
        }
    }
}
