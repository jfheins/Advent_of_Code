using System.Drawing;
using Core;

namespace AoC_2019.Days;

public sealed class Day_19 : BaseDay
{
    private readonly long[] _program;
    private readonly Dictionary<Point, bool> _pointCache = new();

    public Day_19()
    {
        _program = File.ReadAllText(InputFilePath).ParseLongs();
    }

    public override async ValueTask<string> Solve_1()
    {
        var sum = 0;
        for (var y = 0; y < 50; y++)
        {
            for (var x = 0; x < 50; x++)
            {
                if (IsInBeam(new Point(x, y)))
                    sum++;
            }
        }

        return sum.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        // The probe follows the lower left edge of the beam
        var probe = new Point(0, 10);
        var diagonalMove = new Size(1, -1);

        while (true)
        {
            while (!IsInBeam(probe))
                probe = probe.MoveTo(Direction.Right);

            var start = probe;
            var diagonal = new BinarySearch<int>(d => IsInBeam(start + diagonalMove * d)).FindLast();
            if (diagonal >= 98)
            {
                var ship = new Rectangle(probe.X, probe.Y - 99, 100, 100);
                if (IsInBeam(ship))
                    return (ship.X * 10000 + ship.Y).ToString();
            }

            probe = probe.MoveTo(Direction.Down);
        }
    }

    private bool IsInBeam(Rectangle rect)
    {
        return IsInBeam(new Point(rect.Right - 1, rect.Top))
               && IsInBeam(new Point(rect.Left, rect.Bottom - 1))
               && IsInBeam(new Point(rect.Right - 1, rect.Bottom - 1))
               && IsInBeam(rect.Location);
    }

    private bool IsInBeam(Point p)
    {
        return _pointCache.GetOrAdd(p, pos =>
        {
            var computer = new LongCodeComputer(_program);
            computer.Inputs.Enqueue(pos.X);
            computer.Inputs.Enqueue(pos.Y);
            computer.RunForOutputs(1);
            return computer.Outputs.Dequeue() == 1;
        });
    }
}
