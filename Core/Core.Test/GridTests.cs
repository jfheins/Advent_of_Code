using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Drawing;

namespace Core.Test
{
    [TestClass]
    public class GridTests
    {
        [TestMethod]
        public void OriginZeroByDefault()
        {
            var grid = new Grid2<int>(x => 0);

            Assert.AreEqual(grid.Origin, Point.Empty);
        }

        [TestMethod]
        public void GridGetsPopulated()
        {
            var grid = new Grid2<int>(p => p.X + p.Y);

            Assert.AreEqual(2, grid[1, 1]);
        }
    }
}
