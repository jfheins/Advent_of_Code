using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Core.Test;

[ColumnList]
public readonly record struct Product(string Name, int Price, long Quantity)
{
    public long Total => Price * Quantity;
}

[TestClass]
public partial class ColumnListTests
{
    private static readonly Product Apple = new("Apple", 3, 10);
    private static readonly Product Bread = new("Bread", 5, 2);
    private static readonly Product Cheese = new("Cheese", 12, 1);

    private static ProductColumnList CreateList() => [Apple, Bread, Cheese];

    [TestMethod]
    public void ColumnsSupportLinq()
    {
        var list = CreateList();
        Assert.AreEqual(20, list.Prices.Sum());
        Assert.AreEqual(10, list.Quantities.Max());
        CollectionAssert.AreEqual(new[] { "Apple", "Bread", "Cheese" }, list.Names.ToArray());
    }

    [TestMethod]
    public void ColumnsAreGenuineLists()
    {
        // LINQ only takes its vectorized path for exactly this type (and arrays)
        Assert.AreEqual(typeof(List<int>), CreateList().Prices.GetType());
    }

    [TestMethod]
    public void IndexerRebuildsTheStruct()
    {
        var list = CreateList();
        Assert.AreEqual(Bread, list[1]);
        Assert.AreEqual(Cheese, list[^1]);
        Assert.AreEqual(30, list[0].Total);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => list[3]);
    }

    [TestMethod]
    public void IndexerWritesEveryColumn()
    {
        var list = CreateList();
        list[1] = new Product("Butter", 4, 7);
        Assert.AreEqual(new Product("Butter", 4, 7), list[1]);
        Assert.AreEqual(19, list.Prices.Sum());
    }

    [TestMethod]
    public void SpanWritesThrough()
    {
        var list = CreateList();
        foreach (ref var price in list.PriceSpan)
            price *= 2;
        Assert.AreEqual(Bread with { Price = 10 }, list[1]);
        Assert.AreEqual(3, list.PriceSpan.Length);
    }

    [TestMethod]
    public void BehavesLikeAList()
    {
        // Same operations on both, so the reference defines the expected outcome
        IList<Product> expected = new List<Product>();
        IList<Product> actual = new ProductColumnList();

        foreach (var list in new[] { expected, actual })
        {
            list.Add(Apple);
            list.Insert(0, Bread);
            list.Insert(1, Cheese);
            list.Add(Apple);
            list.RemoveAt(0);
            Assert.IsTrue(list.Remove(Apple));
            Assert.IsFalse(list.Remove(Bread));
            Assert.AreEqual(1, list.IndexOf(Apple));
            Assert.Contains(Cheese, list);
            Assert.IsFalse(list.IsReadOnly);
        }
        CollectionAssert.AreEqual(expected.ToArray(), actual.ToArray());

        actual.Clear();
        Assert.IsEmpty(actual);
    }

    [TestMethod]
    public void CopyToRespectsOffset()
    {
        var target = new Product[5];
        CreateList().CopyTo(target, 1);
        CollectionAssert.AreEqual(new[] { default, Apple, Bread, Cheese, default }, target);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CreateList().CopyTo(target, 3));
    }

    [TestMethod]
    public void CanBeCreatedFromSequence()
    {
        var list = new ProductColumnList(Enumerable.Range(1, 100).Select(i => new Product($"P{i}", i, 1)));
        Assert.HasCount(100, list);
        Assert.AreEqual(5050, list.Prices.Sum());
    }

    [TestMethod]
    public void ModifyingWhileEnumeratingThrows()
    {
        var list = CreateList();
        Assert.ThrowsExactly<InvalidOperationException>(() =>
        {
            foreach (var item in list)
                list.Remove(item);
        });
    }

    // Puzzle days keep their structs private, so nesting has to work
    [ColumnList]
    private record struct Settable(int X, int Y)
    {
        public string? Status { get; set; }
        public required List<int?> Keys { get; init; }
    }

    [TestMethod]
    public void SupportsInitAndRequiredMembers()
    {
        var item = new Settable(1, 2) { Status = null, Keys = [3, null] };
        SettableColumnList list = [item];
        Assert.AreEqual(item, list[0]);
        Assert.AreEqual(1, list.Xs.Single());
        Assert.AreEqual(2, list.Ys.Single());
        Assert.IsNull(list.Statuses.Single());
        Assert.AreSame(item.Keys, list.Keys.Single());
    }

    [ColumnList]
    private struct Fields
    {
        public int position;
        internal bool @class;
        public static int Ignored = 1;
    }

    [TestMethod]
    public void SupportsFields()
    {
        FieldsColumnList list = [new Fields { position = 4, @class = true }];
        Assert.AreEqual(4, list.Positions.Single());
        Assert.IsTrue(list[0].@class);
        Assert.IsTrue(list.Classes.Single());
    }

    [ColumnList]
    private readonly struct GetOnly
    {
        public int Low { get; }
        public int High { get; }

        public GetOnly(int high, int low) => (Low, High) = (low, high);

        // Not usable, "size" is no property
        public GetOnly(int size) : this(size, 0) { }
    }

    [TestMethod]
    public void MatchesConstructorParametersByName()
    {
        GetOnlyColumnList list = [new GetOnly(high: 9, low: 2)];
        Assert.AreEqual(2, list[0].Low);
        Assert.AreEqual(9, list[0].High);
    }

    [ColumnList]
    private record struct Doubling(int Value)
    {
        public int Value { get; set; } = Value * 2;
    }

    [TestMethod]
    public void ConstructorLogicIsNotAppliedTwice()
    {
        DoublingColumnList list = [new Doubling(5)];
        Assert.AreEqual(10, list[0].Value);
    }

    [ColumnList]
    private struct Mixed(int id, int score)
    {
        public int Id { get; } = id;
        public int Score { get; set; } = score * 2;
    }

    [TestMethod]
    public void SettableMembersOverrideTheConstructor()
    {
        MixedColumnList list = [new Mixed(7, 5)];
        Assert.AreEqual(7, list[0].Id);
        Assert.AreEqual(10, list[0].Score);
    }

    [ColumnList("Inventory")]
    private readonly record struct Slot(int Amount);

    [TestMethod]
    public void NameCanBeSpecified()
    {
        Inventory list = [new Slot(2), new Slot(3)];
        Assert.AreEqual(5, list.Amounts.Sum());
    }

    [ColumnList]
    private readonly record struct Pair<TKey, TValue>(TKey Key, TValue? Value)
        where TKey : struct, IComparable<TKey>
        where TValue : class;

    [TestMethod]
    public void SupportsGenerics()
    {
        PairColumnList<int, string> list = [new(1, "a"), new(2, null)];
        Assert.AreEqual(3, list.Keys.Sum());
        Assert.AreEqual("a", list[0].Value);
        Assert.IsNull(list.Values[1]);
    }
}
