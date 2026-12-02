using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Core.Test
{
    [TestClass]
    public class BinarySearchTests
    {
        [TestMethod]
        public void FindsFirstItemOpenInterval()
        {
            var result = new BinarySearch<long>(x => x > 22).FindFirst();
            Assert.AreEqual(23, result);
        }

        [TestMethod]
        public void FindsLastOpenInterval()
        {
            var result = new BinarySearch<long>(x => x < 27).FindLast();
            Assert.AreEqual(26, result);
        }

        [TestMethod]
        public void SearchesEfficiently()
        {
            var callCount = 0;
            bool predicate(long x)
            {
                callCount++;
                return x > 65465;
            }
            var result = new BinarySearch<long>(predicate).FindFirst();
            Assert.AreEqual(65466, result);
            Assert.AreEqual(32, callCount);
        }

        [TestMethod]
        public void FindsEveryPositionNearTheStart()
        {
            foreach (var start in new[] { -50, -3, 0, 7 })
            {
                for (var first = start + 1; first <= start + 100; first++)
                {
                    Assert.AreEqual(first, new BinarySearch<int>(x => x >= first).FindFirst(start));
                    Assert.AreEqual(first - 1, new BinarySearch<int>(x => x < first).FindLast(start));
                }
            }
        }

        [TestMethod]
        public void FindsEveryPositionInClosedInterval()
        {
            const int start = -20;
            const int end = 20;
            for (var first = start + 1; first <= end; first++)
            {
                Assert.AreEqual(first, new BinarySearch<int>(x => x >= first).FindFirst(start, end));
                Assert.AreEqual(first - 1, new BinarySearch<int>(x => x < first).FindLast(start, end));
            }
        }

        [TestMethod]
        [DataRow(1_000_000_000_000L)]
        [DataRow(long.MaxValue - 1)]
        [DataRow(long.MaxValue)]
        public void FindsLargeValues(long first)
        {
            Assert.AreEqual(first, new BinarySearch<long>(x => x >= first).FindFirst());
            Assert.AreEqual(first - 1, new BinarySearch<long>(x => x < first).FindLast());
        }

        [TestMethod]
        [DataRow(int.MinValue + 1)]
        [DataRow(-1)]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(int.MaxValue)]
        public void SearchesTheWholeIntRange(int first)
        {
            var search = new BinarySearch<int>(x => x >= first);
            Assert.AreEqual(first, search.FindFirst(int.MinValue));
            Assert.AreEqual(first, search.FindFirst(int.MinValue, int.MaxValue));
        }

        [TestMethod]
        public void WorksForOtherIntegerTypes()
        {
            for (var first = 1; first <= byte.MaxValue; first++)
                Assert.AreEqual((byte)first, new BinarySearch<byte>(x => x >= first).FindFirst());

            for (var first = sbyte.MinValue + 1; first <= sbyte.MaxValue; first++)
            {
                var search = new BinarySearch<sbyte>(x => x >= first);
                Assert.AreEqual((sbyte)first, search.FindFirst(sbyte.MinValue));
                Assert.AreEqual((sbyte)first, search.FindFirst(sbyte.MinValue, sbyte.MaxValue));
            }

            Assert.AreEqual(ulong.MaxValue, new BinarySearch<ulong>(x => x == ulong.MaxValue).FindFirst());
            Assert.AreEqual(Int128.MaxValue, new BinarySearch<Int128>(x => x == Int128.MaxValue).FindFirst());
        }

        [TestMethod]
        public void ThrowsIfStartIsOnTheWrongSide()
        {
            var isSmall = new BinarySearch<long>(x => x < 27);
            _ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => isSmall.FindFirst());
            _ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => isSmall.FindFirst(0, 100));
            _ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => isSmall.FindLast(27));
            _ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => isSmall.FindLast(27, 100));
        }

        [TestMethod]
        public void ThrowsIfEndIsOnTheWrongSide()
        {
            _ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BinarySearch<int>(x => x > 10).FindFirst(0, 10));
            _ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BinarySearch<int>(x => x < 10).FindLast(0, 9));
        }

        [TestMethod]
        public void ThrowsIfEndIsBeforeStart()
        {
            _ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BinarySearch<int>(x => x < 5).FindFirst(10, 0));
        }

        [TestMethod]
        [Timeout(5000)]
        public void ThrowsIfThePredicateNeverChanges()
        {
            _ = Assert.ThrowsExactly<InvalidOperationException>(() => new BinarySearch<int>(_ => false).FindFirst());
            _ = Assert.ThrowsExactly<InvalidOperationException>(() => new BinarySearch<long>(_ => true).FindLast());
            _ = Assert.ThrowsExactly<InvalidOperationException>(() => new BinarySearch<int>(_ => false).FindFirst(int.MaxValue));
        }
    }
}
