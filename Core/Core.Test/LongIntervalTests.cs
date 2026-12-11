using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Core.Test;

[TestClass]
public class LongIntervalTests
{
    [TestMethod]
    public void Merge_OverlappingIntervals_ReturnsCombined()
    {
        var a = new LongInterval(0, 5);
        var b = new LongInterval(3, 8);

        Assert.AreEqual(new LongInterval(0, 8), a.Merge(b));
        Assert.AreEqual(new LongInterval(0, 8), b.Merge(a));
    }

    [TestMethod]
    public void Merge_NestedInterval_ReturnsOuter()
    {
        var outer = new LongInterval(0, 10);
        var inner = new LongInterval(2, 5);

        Assert.AreEqual(outer, outer.Merge(inner));
        Assert.AreEqual(outer, inner.Merge(outer));
    }

    [TestMethod]
    public void Merge_AdjacentIntervals_ReturnsCombined()
    {
        var a = new LongInterval(-10, -5);
        var b = new LongInterval(-5, 0);

        Assert.AreEqual(new LongInterval(-10, 0), a.Merge(b));
        Assert.AreEqual(new LongInterval(-10, 0), b.Merge(a));
    }

    [TestMethod]
    public void Merge_DisjointIntervals_ReturnsNull()
    {
        var a = new LongInterval(0, 5);
        var b = new LongInterval(6, 10);

        Assert.IsNull(a.Merge(b));
        Assert.IsNull(b.Merge(a));
    }
}
