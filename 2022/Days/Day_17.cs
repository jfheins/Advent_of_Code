using System.Diagnostics;
using System.Drawing;
using Core;

namespace AoC_2022.Days;

public sealed class Day_17 : BaseDay
{
    private readonly string _input;

    private readonly List<string> _rocks = new List<string>
    {
        """
          ####
        """,
        """
           # 
          ###
           # 
        """,
        """
            #
            #
          ###
        """,
        """
          #
          #
          #
          #
        """,
        """
          ##
          ##
        """
    };

    private readonly State _initialState;

    public Day_17()
    {
        _input = File.ReadAllText(InputFilePath);
        var floor = Enumerable.Range(0, 7).Select(x => new Point(x, 0));
        _initialState = new State(0, 0, floor.ToArray(), 0);
    }

    public override async ValueTask<string> Solve_1()
    {
        return CalculateMany(2022, _initialState).ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var comparer = new SamePatternComparer();
        var seenStates = new Dictionary<State, int>(comparer);
        var blocks = 0;
        var state = _initialState;

        long heightPerPeriod;
        int period;
        while (true)
        {
            state = CalcOneBlock(state);
            blocks++;
            if (!seenStates.TryAdd(state, blocks))
            {
                var prevStep = seenStates[state];
                period = blocks - prevStep;
                var prevState = seenStates.Keys.First(it => comparer.Equals(it, state));
                heightPerPeriod = state.Height - prevState.Height;
                break;
            }
        }
        // State = prelude + one period
        var remBlocks = 1000000000000L - blocks;

        var (remPeriods, epilog) = Math.DivRem(remBlocks, period);

        for (var i = 0; i < epilog; i++)
            state = CalcOneBlock(state);

        var totalHeight = heightPerPeriod * remPeriods + state.Height;
        return totalHeight.ToString();
    }

    private record State(int RockIdx, int ShiftIdx, Point[] Tower, long Height);

    private class SamePatternComparer : IEqualityComparer<State>
    {
        public bool Equals(State? x, State? y) => ReferenceEquals(x, y) || x is not null && y is not null
                                                                                         && x.RockIdx == y.RockIdx
                                                                                         && x.ShiftIdx == y.ShiftIdx
                                                                                         && x.Tower.SequenceEqual(y.Tower);

        public int GetHashCode(State obj)
            => HashCode.Combine(obj.RockIdx, obj.ShiftIdx);
    }

    private long CalculateMany(int blocks, State state)
    {
        for (var i = 0; i < blocks; i++)
            state = CalcOneBlock(state);

        return state.Height;
    }

    private State CalcOneBlock(State s)
    {
        var rock = _rocks[s.RockIdx].Replace('#', '@').ReplaceLineEndings("\n").Split('\n');
        var shiftIdx = s.ShiftIdx;
        var grid = new FiniteGrid2D<char>(7, 0, ' ');
        Debug.Assert(s.Tower.Max(p => p.Y) == 0);
        foreach (var p in s.Tower)
        {
            grid[p] = '#';
        }
        grid.SizeToFit();
        var oldHeight = -grid.Min(x => x.pos.Y);
        grid.EnlargeTop(rock.Length + 3);

        var y = grid.Bounds.Top;
        foreach (var line in rock)
        {
            foreach (var item in line.Index())
            {
                if (item.Item != ' ')
                    grid[item.Index, y] = item.Item;
            }
            y++;
        }

        var shift = GetShift();
        while (Step(grid, shift))
        {
            shift = GetShift();
        }

        var newRockIdx = (s.RockIdx + 1) % 5;
        var newShiftIdx = shiftIdx % _input.Length;
        var newHeight = -grid.Min(x => x.pos.Y);
        var addedHeight = newHeight - oldHeight;

        // cull bottom
        var lowestFullRow = grid.GetRowIndices()
            .PairwiseWithOverlap()
            .First(rows => AllColsFilled(rows.Item1, rows.Item2)).Item2;
        grid.RemoveWhere(p => p.Y > lowestFullRow);
        var newTower = grid.Keys.Select(p => p.MoveBy(0, -lowestFullRow))
            .OrderBy(p => p.X).ThenBy(p => p.Y).ToArray();

        return new State(newRockIdx, newShiftIdx, newTower, s.Height + addedHeight);

        char GetShift()
        {
            var result = _input[shiftIdx];
            shiftIdx = (shiftIdx + 1) % _input.Length;
            return result;
        }

        bool AllColsFilled(int y1, int y2)
            => grid.GetRow(y1, ' ').Zip(grid.GetRow(y2, ' ')).All(col => col.First == '#' || col.Second == '#');
    }

    private bool Step(FiniteGrid2D<char> grid, char shift)
    {
        var points = grid.Where(kvp => kvp.value == '@').Select(kvp => kvp.pos).ToList();
        var direction = shift.Parse();
        var shifted = points.SelectList(it => it.MoveTo(direction));

        var newPoints = points;
        if (shifted.All(FreeSpace))
        {
            newPoints = shifted;
        }
        var sunk = newPoints.SelectList(it => it.MoveTo(Direction.Down));
        var filler = '@';
        if (sunk.All(FreeSpace))
        {
            newPoints = sunk;
        }
        else
        {
            // arrest
            filler = '#';
        }
        foreach (var oldPoint in points)
        {
            grid.RemoveAt(oldPoint);
        }
        foreach (var p in newPoints)
        {
            grid[p] = filler;
        }
        return filler == '@';

        bool FreeSpace(Point p) => grid.Bounds.Contains(p) && grid.GetValueOrDefault(p, ' ') != '#';
    }
}
