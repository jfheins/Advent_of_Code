using System.Drawing;
using Core;

namespace AoC_2020.Days;

public sealed class Day_11 : BaseDay
{
    private FiniteGrid2D<char> _grid;

    public Day_11()
    {
        _grid = Grid2D.FromFile(InputFilePath);
    }

    public override async ValueTask<string> Solve_1()
    {
        bool hasChanged;
        do
        {
            hasChanged = false;
            var newGrid = new FiniteGrid2D<char>(_grid);
            foreach (var (pos, _) in _grid.Where(cell => cell.value != '.'))
            {
                var newValue = Life(pos);
                if (newValue != null)
                {
                    newGrid[pos] = newValue.Value;
                    hasChanged = true;
                }
            }
            _grid = newGrid;
        } while (hasChanged);

        return _grid.Count(cell => cell.value == '#').ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        _grid = Grid2D.FromFile(InputFilePath);
        bool hasChanged;
        do
        {
            hasChanged = false;
            var newGrid = new FiniteGrid2D<char>(_grid);
            foreach (var (pos, _) in _grid.Where(cell => cell.value != '.'))
            {
                var newValue = Life2(pos);
                if (newValue != null)
                {
                    newGrid[pos] = newValue.Value;
                    hasChanged = true;
                }
            }
            _grid = newGrid;
        } while (hasChanged);

        return _grid.Count(cell => cell.value == '#').ToString();
    }

    private char? Life(Point pos)
    {
        /*
        If a seat is empty (L) and there are no occupied seats adjacent to it, the seat becomes occupied.
        If a seat is occupied (#) and four or more seats adjacent to it are also occupied, the seat becomes empty.
        Otherwise, the seat's state does not change.
        */
        var occupiedN = _grid.Get8NeighborsOf(pos).Count(c => _grid[c] == '#');
        if (_grid[pos] == 'L' && occupiedN == 0)
        {
            return '#';
        }
        if (_grid[pos] == '#' && occupiedN >= 4)
        {
            return 'L';
        }
        return null;
    }

    private readonly Dictionary<Point, Point[]> _neighborCache = new();

    private Point[] GetLineOfSightNeighbors(Point p)
    {
        return Directions.All8.Select(dir =>
                _grid.LineP(p, dir.ToSize())
                    .Skip(1)
                    .FirstOrNull(seat => _grid[seat] != '.'))
            .WhereNotNull().ToArray();
    }

    private char? Life2(Point pos)
    {
        /*
        it now takes five or more visible occupied seats for an occupied seat to become empty
        (rather than four or more from the previous rules). The other rules still apply:
        empty seats that see no occupied seats become occupied, seats matching no rule don't change, and floor never changes.
        */
        var occupiedN = _neighborCache.GetOrAdd(pos, GetLineOfSightNeighbors).Count(p => _grid[p] == '#');

        if (_grid[pos] == 'L' && occupiedN == 0)
        {
            return '#';
        }
        if (_grid[pos] == '#' && occupiedN >= 5)
        {
            return 'L';
        }
        return null;
    }
}
