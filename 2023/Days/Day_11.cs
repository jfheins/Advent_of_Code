using System.Drawing;
using Core;
using Core.Combinatorics;

namespace AoC_2023.Days;

public sealed class Day_11 : BaseDay
{
    private readonly string[] _input;

    public Day_11()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    public override async ValueTask<string> Solve_1()
    {
        return SumOfDistances(1).ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        return SumOfDistances(999_999).ToString();
    }

    private long SumOfDistances(int additionalSpace)
    {
        var grid = new FiniteGrid2D<char>(_input);
        grid.RemoveAll('.');
        var erows = grid.FilledRows().Where(t => t.cells.AllEqual('.')).OrderByDescending(t => t.y).SelectList(it => it.y);
        foreach (var row in erows)
        {
            grid.InsertEmptyRows(row, additionalSpace);
        }

        var ecols = grid.FilledCols().Where(t => t.cells.AllEqual('.')).OrderByDescending(t => t.x).SelectList(it => it.x);
        foreach (var col in ecols)
        {
            grid.InsertEmptyCols(col, additionalSpace);
        }

        var galaxies = grid.Where(t => t.value == '#').SelectList(it => it.pos);
        var allDistances = new TupleCombinations2<Point>(galaxies).Select(t => t.Item1.ManhattanDistTo(t.Item2));
        return allDistances.Sum(it => (long)it);
    }
}
