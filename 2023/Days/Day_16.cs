using System.Drawing;
using Core;

namespace AoC_2023.Days;

public sealed class Day_16 : BaseDay
{
    private readonly FiniteGrid2D<char> _grid;

    public Day_16()
    {
        _grid = Grid2D.FromFile(InputFilePath);
    }

    public override async ValueTask<string> Solve_1()
    {
        var beam = (new Point(-1, 0), Direction.Right);

        var beams = new HashSet<(Point pos, Direction dir)>();
        Trace(beams, beam);
        beams.Remove(beam);

        var tiles = beams.Select(it => it.pos).ToHashSet();

        return tiles.Count.ToString();
    }

    private void Trace(
        HashSet<(Point pos, Direction dir)> seen,
        (Point pos, Direction dir) beam)
    {
        while (seen.Add(beam))
        {
            var nextPos = beam.pos.MoveTo(beam.dir);

            if (!_grid.Contains(nextPos))
                return;

            var cell = _grid.GetValueOrDefault(nextPos, '.');
            if (cell == '/')
            {
                var newDir = beam.dir.TurnCounterClockwise();
                if (Directions.Vertical.Contains(beam.dir))
                    newDir = beam.dir.TurnClockwise();
                beam = (nextPos, newDir);
            }
            else if (cell == '\\')
            {
                var newDir = beam.dir.TurnClockwise();
                if (Directions.Vertical.Contains(beam.dir))
                    newDir = beam.dir.TurnCounterClockwise();
                beam = (nextPos, newDir);
            }
            else if (cell == '|' && Directions.Horizontal.Contains(beam.dir))
            {
                Trace(seen, (nextPos, Direction.Up));
                Trace(seen, (nextPos, Direction.Down));
            }
            else if (cell == '-' && Directions.Vertical.Contains(beam.dir))
            {
                Trace(seen, (nextPos, Direction.Left));
                Trace(seen, (nextPos, Direction.Right));
            }
            else
            {
                beam = (nextPos, beam.dir);
            }
        }
    }

    public override async ValueTask<string> Solve_2()
    {
        var startBeams = _grid.GetRowTuple(0)
            .Select(r => (r.pos, Direction.Down))
            .Concat(_grid.GetRowTuple(_grid.Bounds.Bottom - 1).Select(r => (r.pos, Direction.Up)))
            .Concat(_grid.GetColTuple(0).Select(r => (r.pos, Direction.Right)))
            .Concat(_grid.GetColTuple(_grid.Bounds.Right - 1).Select(r => (r.pos, Direction.Left)));

        return startBeams.Max(b => TraceOne(b.pos, b.Item2)).ToString();

        int TraceOne(Point p, Direction d)
        {
            var beams = new HashSet<(Point pos, Direction dir)>();
            var beam = (p.MoveTo(d.Opposite()), d);
            Trace(beams, beam);
            beams.Remove(beam);
            return beams.Select(it => it.pos).ToHashSet().Count;
        }
    }
}
