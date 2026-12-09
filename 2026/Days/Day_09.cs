using System.Drawing;
using System.Numerics;
using Core;
using Spectre.Console;

namespace AoC_2026.Days;

public sealed class Day_09 : BaseDay
{
    private readonly FiniteGrid2D<char> _grid;

    public Day_09()
    {
        var input = File.ReadAllLines(InputFilePath);
        _grid = new FiniteGrid2D<char>(input);
    }
    public override ValueTask<string> Solve_1()
    {
        return ValueTask.FromResult(CalcTime(LoopSolver.Deduce(_grid)!).ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        return ValueTask.FromResult(CalcTime(LoopSolver.Solve(_grid)!).ToString());
    }

    public static long CalcTime(FiniteGrid2D<char> g)
    {
        return g.Sum(t => Cost(t.value) * (1L + t.pos.Y + 1000L * t.pos.X));

        static int Cost(char tile) => tile switch
        {
            '#' or '.' => 0,
            '|' => 2,
            '-' => 3,
            'F' => 5,
            '7' => 7,
            'L' => 11,
            'J' => 13,
            _ => throw new InvalidOperationException($"Unresolved tile '{tile}'")
        };
    }

    private sealed class LoopSolver
    {
        [Flags]
        private enum Sides
        {
            None = 0,
            Left = 1 << Direction.Left,
            Up = 1 << Direction.Up,
            Right = 1 << Direction.Right,
            Down = 1 << Direction.Down,
            Wall = 16
        }

        private static readonly Direction[] All4 = Directions.All4;

        private const Sides L = Sides.Left, U = Sides.Up, R = Sides.Right, D = Sides.Down;

        private static readonly (char Glyph, Sides Open)[] Traces =
            [('-', L | R), ('|', U | D), ('F', R | D), ('7', L | D), ('L', U | R), ('J', L | U)];

        private static readonly Sides[] Shapes = Traces.Select(t => t.Open).ToArray();

        private readonly record struct Checkpoint(int Placed, int Unions);

        private readonly int _w, _h, _n, _total;
        private readonly Sides[] _cell;
        private readonly int[] _parent, _size;
        private readonly int[][] _nb; // neighbor per direction (Left, Up, Right, Down), -1 = bound
        private readonly Stack<int> _placed = new(), _unions = new();
        private readonly bool _initialOk = true;

        /// Only the part 1 rule: fill in everything that is forced.
        public static FiniteGrid2D<char>? Deduce(FiniteGrid2D<char> input) => new LoopSolver(input).Run(search: false);

        /// Part 1 rule plus guessing: one closed loop through every non-'#' tile.
        public static FiniteGrid2D<char>? Solve(FiniteGrid2D<char> input) => new LoopSolver(input).Run(search: true);

        private LoopSolver(FiniteGrid2D<char> g)
        {
            (_w, _h) = (g.Width, g.Height);
            _n = _w * _h;
            _cell = new Sides[_n];
            _parent = Enumerable.Range(0, _n).ToArray();
            _size = Enumerable.Repeat(1, _n).ToArray();
            _nb = new int[_n][];

            for (int y = 0; y < _h; y++)
                for (int x = 0; x < _w; x++)
                {
                    int i = y * _w + x;
                    _cell[i] = ToSides(g[new Point(x, y)]);
                    _nb[i] = All4
                        .SelectArray(dir =>
                        {
                            var p = new Point(x, y) + dir.ToSize();
                            return g.Contains(p) ? p.Y * _w + p.X : -1;
                        });
                }

            _total = _cell.Count(c => c != Sides.Wall);

            // connect the traces already in place (right and down only, so each pair is seen once)
            for (int i = 0; i < _n; i++)
                foreach (var dir in Directions.Reading)
                {
                    int n = _nb[i][(int)dir];
                    if (IsTrace(_cell[i]) && _cell[i].HasFlag(Bit(dir)) && n >= 0
                        && IsTrace(_cell[n]) && _cell[n].HasFlag(Bit(dir.Opposite()))
                        && !Union(i, n))
                        _initialOk = false;
                }
        }

        private FiniteGrid2D<char>? Run(bool search)
        {
            var pending = new Stack<int>(Enumerable.Range(0, _n).Where(i => _cell[i] == Sides.None));
            bool ok = _initialOk && (search ? Search(pending) : Propagate(pending));
            return ok ? new FiniteGrid2D<char>(_w, _h, (x, y) => ToChar(_cell[y * _w + x])) : null;
        }

        private bool Search(Stack<int> pending)
        {
            var start = Mark();
            if (Propagate(pending) && TrySolve()) return true;

            Rollback(start); // dead end -> backtrack
            return false;
        }

        private bool TrySolve()
        {
            int pick = Array.IndexOf(_cell, Sides.None);
            if (pick < 0) return true; // no dots left -> solved

            var (sure, free) = Look(pick);
            return Shapes
                .Where(s => (s & sure) == sure && (s & free) == s)   // keeps every sure side, uses no blocked side
                .Any(s => TryPlace(pick, s));
        }

        private bool TryPlace(int pos, Sides shape)
        {
            var before = Mark();
            if (Place(pos, shape) && Search(new Stack<int>(DotNeighbors(pos))))
                return true;

            Rollback(before);
            return false;
        }

        /// The part 1 rule, only for the queued dots. False = contradiction.
        private bool Propagate(Stack<int> pending)
        {
            while (pending.TryPop(out int i))
            {
                if (_cell[i] != Sides.None) continue;

                var (sure, free) = Look(i);
                if (Count(sure) > 2 || Count(free) < 2) return false;

                var shape = Count(sure) == 2 ? sure : Count(free) == 2 ? free : Sides.None;
                if (shape == Sides.None) continue;

                if (!Place(i, shape)) return false;
                foreach (int n in DotNeighbors(i)) // their situation has changed
                    pending.Push(n);
            }
            return true;
        }

        /// Sure = sides whose neighbor is a trace opening toward i. Free = sure + sides with a damaged neighbor.
        private (Sides Sure, Sides Free) Look(int i)
        {
            Sides sure = Sides.None, free = Sides.None;
            foreach (var dir in All4)
            {
                int n = _nb[i][(int)dir];
                if (n < 0) continue; // bound = blocker

                var c = _cell[n];
                if (c == Sides.None)
                    free |= Bit(dir);
                else if (IsTrace(c) && c.HasFlag(Bit(dir.Opposite())))
                    sure |= Bit(dir);
                // '#' or a trace pointing elsewhere = blocker
            }
            return (sure, free | sure);
        }


        private bool Place(int i, Sides shape)
        {
            _cell[i] = shape;
            _placed.Push(i);

            foreach (var dir in All4)
            {
                int n = _nb[i][(int)dir];
                if (shape.HasFlag(Bit(dir)) && IsTrace(_cell[n]) && !Union(i, n))
                    return false; // closed a loop that doesn't cover everything
            }
            return true;
        }

        private IEnumerable<int> DotNeighbors(int i)
        {
            foreach (int n in _nb[i])
                if (n >= 0 && _cell[n] == Sides.None)
                    yield return n;
        }

        // --- union-find by size, no path compression, so unions can be rolled back ---

        private int Find(int a)
        {
            while (_parent[a] != a) a = _parent[a];
            return a;
        }

        private bool Union(int a, int b)
        {
            int ra = Find(a), rb = Find(b);
            if (ra == rb) return _size[ra] == _total; // a loop is fine only if it is the whole board

            if (_size[ra] < _size[rb]) (ra, rb) = (rb, ra);
            (_parent[rb], _size[ra]) = (ra, _size[ra] + _size[rb]);
            _unions.Push(rb);
            return true;
        }

        private Checkpoint Mark() => new(_placed.Count, _unions.Count);

        private void Rollback(Checkpoint cp)
        {
            while (_unions.Count > cp.Unions)
            {
                int child = _unions.Pop();
                _size[_parent[child]] -= _size[child];
                _parent[child] = child;
            }
            while (_placed.Count > cp.Placed)
                _cell[_placed.Pop()] = Sides.None;
        }

        // --- helpers ---

        private static Sides Bit(Direction dir) => (Sides)(1 << (int)dir);
        private static int Count(Sides s) => BitOperations.PopCount((uint)s);
        private static bool IsTrace(Sides s) => s is not (Sides.None or Sides.Wall);

        private static Sides ToSides(char c) => c switch
        {
            '.' => Sides.None,
            '#' => Sides.Wall,
            _ => Traces.Single(t => t.Glyph == c).Open
        };

        private static char ToChar(Sides s) => s switch
        {
            Sides.None => '.',
            Sides.Wall => '#',
            _ => Traces.Single(t => t.Open == s).Glyph
        };
    }
}
