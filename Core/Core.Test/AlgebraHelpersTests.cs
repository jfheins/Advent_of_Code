using System.Drawing;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Core.Test;

[TestClass]
public class AlgebraHelpersTests
{
    // Example of AoC 2025 Day 9: concave and axis-aligned
    private static readonly Point[] Polygon =
        [new(7, 1), new(11, 1), new(11, 7), new(9, 7), new(9, 5), new(2, 5), new(2, 3), new(7, 3)];

    private static readonly string[] ExpectedTiles =
    [
        "..............",
        ".......XXXXX..",
        ".......XXXXX..",
        "..XXXXXXXXXX..",
        "..XXXXXXXXXX..",
        "..XXXXXXXXXX..",
        ".........XXX..",
        ".........XXX..",
        ".............."
    ];

    [TestMethod]
    public void PointInPolygonIncludesBorder() => AssertMatchesExpectedTiles(Polygon);

    [TestMethod]
    public void PointInPolygonIgnoresOrientation() => AssertMatchesExpectedTiles(Enumerable.Reverse(Polygon).ToArray());

    [TestMethod]
    public void PointInPolygonAcceptsRepeatedFirstPoint() => AssertMatchesExpectedTiles([.. Polygon, Polygon[0]]);

    [TestMethod]
    [DataRow(2, 2, true, DisplayName = "On the diagonal edge")]
    [DataRow(1, 1, true, DisplayName = "Inside")]
    [DataRow(3, 2, false, DisplayName = "Just beyond the diagonal edge")]
    [DataRow(5, 0, false, DisplayName = "Collinear with an edge but outside")]
    public void PointInPolygonHandlesDiagonalEdges(int x, int y, bool expected)
    {
        Point[] triangle = [new(0, 0), new(4, 0), new(0, 4)];

        Assert.AreEqual(expected, AlgebraHelpers.IsPointInPolygon(new Point(x, y), triangle));
    }

    [TestMethod]
    [DataRow(0, 0, true, DisplayName = "Start point")]
    [DataRow(4, 2, true, DisplayName = "End point")]
    [DataRow(2, 1, true, DisplayName = "Between")]
    [DataRow(2, 2, false, DisplayName = "Within the bounding box only")]
    [DataRow(6, 3, false, DisplayName = "Collinear but beyond the end")]
    public void PointOnSegment(int x, int y, bool expected)
        => Assert.AreEqual(expected, AlgebraHelpers.IsPointOnSegment(new Point(x, y), new Point(0, 0), new Point(4, 2)));

    private static void AssertMatchesExpectedTiles(Point[] polygon)
    {
        for (var y = 0; y < ExpectedTiles.Length; y++)
            for (var x = 0; x < ExpectedTiles[y].Length; x++)
                Assert.AreEqual(ExpectedTiles[y][x] == 'X', AlgebraHelpers.IsPointInPolygon(new Point(x, y), polygon), $"at {x},{y}");
    }
}
