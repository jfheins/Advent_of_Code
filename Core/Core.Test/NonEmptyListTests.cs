using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Test
{
    [TestClass]
    public class NonEmptyListTests
    {
        private static IEnumerable<int> Lazy(int count)
        {
            for (var i = 1; i <= count; i++)
                yield return i;
        }

        [TestMethod]
        public void CanBeCreated()
        {
            var list = new NonEmptyList<int>(1);
            Assert.AreEqual(1, list.Head);
            Assert.AreEqual(1, list.Count);
            Assert.IsTrue(list.Tail.IsEmpty);
        }

        [TestMethod]
        public void CanBeCreatedFromCollection()
        {
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, NonEmptyList.Create(new[] { 1, 2, 3 }).ToArray());
        }

        [TestMethod]
        public void CanBeCreatedFromLazySequence()
        {
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, NonEmptyList.Create(Lazy(3)).ToArray());
        }

        [TestMethod]
        public void ThrowsWhenCreatedFromEmptySource()
        {
            _ = Assert.ThrowsExactly<ArgumentException>(() => new NonEmptyList<int>(new List<int>()));
            _ = Assert.ThrowsExactly<ArgumentException>(() => new NonEmptyList<int>(Array.Empty<int>()));
            _ = Assert.ThrowsExactly<ArgumentException>(() => NonEmptyList.Create(Lazy(0)));
        }

        [TestMethod]
        public void ThrowsWhenCreatedFromNull()
        {
            _ = Assert.ThrowsExactly<ArgumentNullException>(() => new NonEmptyList<int>(null!));
        }

        [TestMethod]
        public void IsIndependentOfSource()
        {
            var source = new List<int> { 1, 2 };
            var list = new NonEmptyList<int>(source);
            source.Clear();
            CollectionAssert.AreEqual(new[] { 1, 2 }, list.ToArray());
        }

        [TestMethod]
        public void ThrowsWhenRemovingLastElement()
        {
            var list = new NonEmptyList<int>(1) { 2, 3, 4 };
            Assert.AreEqual(4, list.Count);
            Assert.IsTrue(list.Remove(2));
            Assert.IsFalse(list.Contains(2));
            list.RemoveAt(0);
            Assert.AreEqual(3, list.Head);
            list.RemoveAt(1);
            Assert.AreEqual(0, list.IndexOf(3));

            _ = Assert.ThrowsExactly<NotSupportedException>(() => list.Clear());
            _ = Assert.ThrowsExactly<NotSupportedException>(() => list.RemoveAt(0));
            _ = Assert.ThrowsExactly<NotSupportedException>(() => list.Remove(3));
            CollectionAssert.AreEqual(new[] { 3 }, list.ToArray());
        }

        [TestMethod]
        public void RemovingMissingItemChangesNothing()
        {
            var list = new NonEmptyList<int>(1) { 2, 3 };
            Assert.IsFalse(list.Remove(99));
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, list.ToArray());

            var single = new NonEmptyList<int>(1);
            Assert.IsFalse(single.Remove(99));
            Assert.AreEqual(1, single.Head);
        }

        [TestMethod]
        public void IndexOfFindsItems()
        {
            var list = new NonEmptyList<int>(1) { 2, 3 };
            Assert.AreEqual(0, list.IndexOf(1));
            Assert.AreEqual(2, list.IndexOf(3));
            Assert.AreEqual(-1, list.IndexOf(99));
        }

        [TestMethod]
        public void ThrowsOnInvalidIndex()
        {
            var list = new NonEmptyList<int>(1);
            _ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => list[1]);
            _ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => list[-1]);
            _ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => list.RemoveAt(1));
            _ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => list.RemoveAt(-1));
        }

        [TestMethod]
        public void InsertAndSetUpdateHeadAndTail()
        {
            var list = new NonEmptyList<int>(2);
            list.Insert(0, 1);
            list.Insert(2, 3);
            Assert.AreEqual(1, list.Head);
            CollectionAssert.AreEqual(new[] { 2, 3 }, list.Tail.ToArray());

            list[0] = 10;
            list[2] = 30;
            Assert.AreEqual(10, list.Head);
            CollectionAssert.AreEqual(new[] { 2, 30 }, list.Tail.ToArray());
        }

        [TestMethod]
        public void CopyToCopiesAllItems()
        {
            var target = new int[4];
            new NonEmptyList<int>(1) { 2, 3 }.CopyTo(target, 1);
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3 }, target);
        }

        [TestMethod]
        public void CanBeEnumerated()
        {
            var list = new NonEmptyList<int>(1) { 2, 3 };

            var direct = new List<int>();
            foreach (var item in list)
                direct.Add(item);
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, direct);

            var viaInterface = new List<int>();
            foreach (var item in (IEnumerable<int>)list)
                viaInterface.Add(item);
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, viaInterface);

            var nonGeneric = ((System.Collections.IEnumerable)list).Cast<int>().ToArray();
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, nonGeneric);
        }
    }
}
