using System.Diagnostics;
using System.Drawing;
using Core;

namespace AoC_2019.Days;

public sealed class Day_15 : BaseDay
{
    private readonly Labyrinth _labyrinth;
    private readonly BreadthFirstSearch<Point> _search;

    public Day_15()
    {
        _labyrinth = new Labyrinth(File.ReadAllText(InputFilePath).ParseLongs());
        _search = new BreadthFirstSearch<Point>(null, p => p.MoveLURD().Where(_labyrinth.IsOpen))
        {
            PerformParallelSearch = false
        };
    }

    public override async ValueTask<string> Solve_1()
    {
        return _search.FindFirst(_labyrinth.Origin, p => p == _labyrinth.OxygenPos)!.Length.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        return _search.FindLeafs(_labyrinth.OxygenPos).Max(path => path.Length).ToString();
    }

    /// <summary>
    /// The program contains the whole map, so read it from there instead of walking around with the droid.
    /// </summary>
    private sealed class Labyrinth
    {
        private static readonly Rectangle InnerBounds = new(1, 1, 39, 39);
        private readonly ArraySegment<long> _data;

        public Point Origin { get; }
        public Point OxygenPos { get; }

        public Labyrinth(long[] program)
        {
            var dataOffset = (int)program[207];
            Debug.Assert(dataOffset == 252);

            _data = new ArraySegment<long>(program, dataOffset, 780);
            Origin = new Point((int)program[1034], (int)program[1035]);
            OxygenPos = new Point((int)program[146], (int)program[153]);
        }

        public bool IsOpen(Point p)
        {
            if (!InnerBounds.Contains(p))
                return false;
            if (p == Origin || p == OxygenPos)
                return true;

            // Both even: always a wall, both odd: always empty
            if ((p.X + p.Y) % 2 == 0)
                return p.X % 2 != 0;

            return _data[(p.Y - 1) / 2 * 39 + p.X - 1] < 42;
        }
    }
}
