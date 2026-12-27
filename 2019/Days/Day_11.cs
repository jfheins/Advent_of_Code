using System.Drawing;
using Core;

namespace AoC_2019.Days;

public sealed class Day_11 : BaseDay
{
    private readonly long[] _program;

    public Day_11()
    {
        _program = File.ReadAllText(InputFilePath).ParseLongs();
    }

    public override async ValueTask<string> Solve_1()
    {
        return PaintHull(HullColor.Black).Count.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var panels = PaintHull(HullColor.White);
        var rows = panels.Keys.PointsInBoundingRect()
            .Select(row => string.Concat(row.Select(p => panels.GetValueOrDefault(p) == HullColor.White ? '█' : ' ')));
        return Environment.NewLine + string.Join(Environment.NewLine, rows);
    }

    private Dictionary<Point, HullColor> PaintHull(HullColor initial)
    {
        var panels = new Dictionary<Point, HullColor> { { Point.Empty, initial } };
        var computer = new LongCodeComputer(_program);
        var position = Point.Empty;
        var heading = Direction.Up;

        while (computer.RunWith((long)panels.GetValueOrDefault(position, HullColor.Black), 2))
        {
            panels[position] = (HullColor)computer.Outputs.Dequeue();
            heading = computer.Outputs.Dequeue() == 0
                ? heading.TurnCounterClockwise()
                : heading.TurnClockwise();
            position = position.MoveTo(heading);
        }

        return panels;
    }

    private enum HullColor { Black, White }
}
