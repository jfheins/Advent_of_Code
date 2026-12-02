using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Drawing;

namespace Core.Test
{
    [TestClass]
    public class FiniteGrid2DTests
    {
        [TestMethod]
        [DataRow(0, 0, 0, 0)]
        [DataRow(2, 1, 2, 1)]
        [DataRow(3, 2, 0, 0)]
        [DataRow(-1, -1, 2, 1)]
        [DataRow(-3, -2, 0, 0)]
        [DataRow(-2_000_000_000, 7, 1, 1)]
        public void WrapAtOrigin(int x, int y, int expectedX, int expectedY)
        {
            var grid = new FiniteGrid2D<char>(3, 2);

            Assert.AreEqual(new Point(expectedX, expectedY), grid.Wrap(new Point(x, y)));
        }

        [TestMethod]
        [DataRow(10, -5, 10, -5)]
        [DataRow(12, -4, 12, -4)]
        [DataRow(13, -3, 10, -5)]
        [DataRow(9, -6, 12, -4)]
        [DataRow(0, 0, 12, -4)]
        public void WrapWithOffsetBounds(int x, int y, int expectedX, int expectedY)
        {
            var grid = new FiniteGrid2D<char>(new Rectangle(10, -5, 3, 2));

            Assert.AreEqual(new Point(expectedX, expectedY), grid.Wrap(new Point(x, y)));
        }
    }
}
