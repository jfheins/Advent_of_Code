using Core;

namespace AoC_2023.Days;

public sealed class Day_13 : BaseDay
{
    private readonly List<FiniteGrid2D<char>> _grids;

    public Day_13()
    {
        _grids = File.ReadAllLines(InputFilePath).SplitBy("").SelectList(block => new FiniteGrid2D<char>(block));
    }

    public override async ValueTask<string> Solve_1()
    {
        var res = 0L;
        foreach (var grid in _grids)
        {
            res += TestVert(grid) + 100 * TestHorz(grid);
        }
        return res.ToString();
    }

    private int TestVert(FiniteGrid2D<char> grid)
    {
        var candidates = grid.AllCols('.').PairwiseWithOverlap()
            .Where(t => t.Item1.cells.Count(x => x == '#') == t.Item2.cells.Count(x => x == '#'))
            .Select(t => (t.Item1.x, t.Item2.x)).ToList();

        return candidates.Count != 0 ? candidates.Max(TestCand) : 0;

        int TestCand((int, int) c)
        {
            var isMatch = true;
            var (l, r) = c;
            while (l >= grid.Bounds.Left && r < grid.Bounds.Right)
            {
                isMatch = isMatch && grid.GetCol(l, '.').SequenceEqual(grid.GetCol(r, '.'));
                l--;
                r++;
            }
            return isMatch ? c.Item1 + 1 : 0;
        }
    }

    private int TestHorz(FiniteGrid2D<char> grid)
    {
        var counts = grid.AllRows('.').SelectList(x => (x.y, count: x.cells.Count(y => y == '#')));
        var candidates = counts.PairwiseWithOverlap().Where(x => x.Item1.count == x.Item2.count).SelectList(it => (it.Item1.y, it.Item2.y));

        return candidates.Count != 0 ? candidates.Max(TestCand) : 0;

        int TestCand((int, int) c)
        {
            var isMatch = true;
            var (t, b) = c;
            while (t >= grid.Bounds.Top && b < grid.Bounds.Bottom)
            {
                isMatch = isMatch && grid.GetRow(t, '.').SequenceEqual(grid.GetRow(b, '.'));
                t--;
                b++;
            }
            return isMatch ? c.Item1 + 1 : 0;
        }
    }

    public override async ValueTask<string> Solve_2()
    {
        var res = 0L;
        foreach (var grid in _grids)
        {
            res += TestVert2(grid) + 100 * TestHorz2(grid);
        }
        return res.ToString();
    }

    private int TestVert2(FiniteGrid2D<char> grid)
    {
        var candidates = grid.AllCols('.').PairwiseWithOverlap()
            .Where(t => Math.Abs(t.Item1.cells.Count(x => x == '#') - t.Item2.cells.Count(x => x == '#')) < 2)
            .Select(t => (t.Item1.x, t.Item2.x)).ToList();

        return candidates.Count != 0 ? candidates.Max(TestCand) : 0;

        int TestCand((int, int) c)
        {
            var diff = 0;
            var (l, r) = c;
            while (l >= grid.Bounds.Left && r < grid.Bounds.Right)
            {
                diff += CountDiff(grid.GetCol(l, '.'), grid.GetCol(r, '.'));
                l--;
                r++;
            }
            return diff == 1 ? c.Item1 + 1 : 0;
        }
    }

    private int CountDiff(IEnumerable<char> a, IEnumerable<char> b)
    {
        return a.Zip(b).Count(t => t.First != t.Second);
    }

    private int TestHorz2(FiniteGrid2D<char> grid)
    {
        var counts = grid.AllRows('.').SelectList(x => (x.y, count: x.cells.Count(y => y == '#')));
        var candidates = counts.PairwiseWithOverlap()
            .Where(t => Math.Abs(t.Item1.count - t.Item2.count) < 2)
            .SelectList(it => (it.Item1.y, it.Item2.y));

        return candidates.Count != 0 ? candidates.Max(TestCand) : 0;

        int TestCand((int, int) c)
        {
            var diff = 0;
            var (t, b) = c;
            while (t >= grid.Bounds.Top && b < grid.Bounds.Bottom)
            {
                diff += CountDiff(grid.GetRow(t, '.'), grid.GetRow(b, '.'));
                t--;
                b++;
            }
            return diff == 1 ? c.Item1 + 1 : 0;
        }
    }
}
