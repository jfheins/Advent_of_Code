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

    private static readonly Dictionary<char, Direction[]> Connects = new()
    {
        ['-'] = [Direction.Left, Direction.Right],
        ['|'] = [Direction.Up, Direction.Down],
        ['F'] = [Direction.Right, Direction.Down],
        ['7'] = [Direction.Left, Direction.Down],
        ['L'] = [Direction.Up, Direction.Right],
        ['J'] = [Direction.Left, Direction.Up],
    };

    public override async ValueTask<string> Solve_1()
    {
        var placements = new List<(Point pos, char ch)>();
        do
        {
            placements.Clear();

            foreach (var (pos, _) in _grid.Where(n => n.value == '.').ToList())
            {
                var sure = new List<Direction>();   // neighbor is a trace opening toward us
                var free = new List<Direction>();   // neighbor is not a blocker (sure or '.')

                foreach (var dir in Directions.All4)
                {
                    var n = pos + dir.ToSize();
                    if (!_grid.Contains(n))
                        continue;                   // bound = blocker

                    var c = _grid[n];
                    if (c == '.')
                        free.Add(dir);              // unknown: could be anything
                    else if (Connects.TryGetValue(c, out var opens) && opens.Contains(dir.Opposite()))
                    {
                        sure.Add(dir);
                        free.Add(dir);
                    }
                    // '#' or a trace pointing elsewhere = blocker
                }

                List<Direction> open;
                if (sure.Count == 2) open = sure;   // 2 connections
                else if (free.Count == 2) open = free;   // 2 blockers -> the rest must connect
                else continue;                            // ambiguous or contradictory

                var shape = Connects.First(kv => open.All(d => kv.Value.Contains(d))).Key;
                placements.Add((pos, shape));
            }

            foreach (var (pos, ch) in placements)
                _grid[pos] = ch;

        } while (placements.Count > 0);

        return CalcTime(_grid).ToString();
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
    public override async ValueTask<string> Solve_2()
    {
        var solved = LoopSolver.Solve(_grid) ?? throw new InvalidOperationException("no solution");
        return CalcTime(solved).ToString();
    }

    private sealed class LoopSolver
    {
        private const int Wall = 16;
        // bit 0 = left, 1 = up, 2 = right, 3 = down (same order as Direction)
        private static readonly int[] Shapes = [3, 5, 6, 9, 10, 12];   // J - L 7 | F
        private static readonly int[] Opp = [2, 3, 0, 1];
        private static readonly int[] Dx = [-1, 0, 1, 0];
        private static readonly int[] Dy = [0, -1, 0, 1];

        private readonly int _w, _h, _n, _total;
        private readonly int[] _cell, _parent, _size;
        private readonly int[][] _nb;                       // neighbor index per direction, -1 = bound
        private readonly List<int> _trail = [], _ufStack = [];
        private readonly bool _initialOk = true;

        public static FiniteGrid2D<char>? Solve(FiniteGrid2D<char> input) => new LoopSolver(input).Run();

        private LoopSolver(FiniteGrid2D<char> g)
        {
            _w = g.Width;
            _h = g.Height;
            _n = _w * _h;
            _cell = new int[_n];
            _parent = new int[_n];
            _size = new int[_n];
            _nb = new int[_n][];

            for (int y = 0; y < _h; y++)
                for (int x = 0; x < _w; x++)
                {
                    int i = y * _w + x;
                    _cell[i] = ToCode(g[new Point(x, y)]);
                    _parent[i] = i;
                    _size[i] = 1;
                    _nb[i] = new int[4];
                    for (int d = 0; d < 4; d++)
                    {
                        int nx = x + Dx[d], ny = y + Dy[d];
                        _nb[i][d] = nx >= 0 && nx < _w && ny >= 0 && ny < _h ? ny * _w + nx : -1;
                    }
                }

            _total = _cell.Count(c => c != Wall);

            // connect the traces that are already in place (right and down only, so each pair is seen once)
            for (int i = 0; i < _n; i++)
            {
                if (!IsTrace(_cell[i])) continue;
                for (int d = 2; d <= 3; d++)
                {
                    int n = _nb[i][d];
                    if ((_cell[i] >> d & 1) != 0 && n >= 0 && IsTrace(_cell[n]) && (_cell[n] >> Opp[d] & 1) != 0
                        && !Union(i, n))
                        _initialOk = false;
                }
            }
        }

        private FiniteGrid2D<char>? Run()
        {
            if (!_initialOk) return null;
            var dots = Enumerable.Range(0, _n).Where(i => _cell[i] == 0).ToList();
            return Search(dots) ? new FiniteGrid2D<char>(_w, _h, (x, y) => ToChar(_cell[y * _w + x])) : null;
        }

        private bool Search(List<int> queue)
        {
            int trailMark = _trail.Count, ufMark = _ufStack.Count;
            if (!Propagate(queue))
            {
                Undo(trailMark, ufMark);
                return false;
            }

            int pick = Array.IndexOf(_cell, 0);
            if (pick < 0) return true;                      // no dots left -> solved

            Look(pick, out int sure, out int free);
            foreach (var shape in Shapes)
            {
                // must include every sure side and use only non-blocked sides
                if ((shape & sure) != sure || (shape & free) != shape) continue;

                int tm = _trail.Count, um = _ufStack.Count;
                if (Place(pick, shape) && Search(DotNeighbors(pick)))
                    return true;
                Undo(tm, um);
            }

            Undo(trailMark, ufMark);                        // dead end -> backtrack
            return false;
        }

        /// Part 1 rule, but only for the queued dots. False = contradiction.
        private bool Propagate(List<int> queue)
        {
            while (queue.Count > 0)
            {
                int i = queue[^1];
                queue.RemoveAt(queue.Count - 1);
                if (_cell[i] != 0) continue;

                Look(i, out int sure, out int free);
                int sureCount = BitOperations.PopCount((uint)sure);
                int freeCount = BitOperations.PopCount((uint)free);
                if (sureCount > 2 || freeCount < 2) return false;

                int shape = sureCount == 2 ? sure : freeCount == 2 ? free : 0;
                if (shape == 0) continue;

                if (!Place(i, shape)) return false;
                queue.AddRange(DotNeighbors(i));            // their situation has changed
            }
            return true;
        }

        /// sure = sides whose neighbor is a trace opening toward i; free = sure + sides with a damaged neighbor.
        private void Look(int i, out int sure, out int free)
        {
            sure = free = 0;
            for (int d = 0; d < 4; d++)
            {
                int n = _nb[i][d];
                if (n < 0) continue;                        // bound = blocker

                int c = _cell[n];
                if (c == 0)
                    free |= 1 << d;
                else if (c != Wall && (c >> Opp[d] & 1) != 0)
                    sure |= 1 << d;
                // '#' or a trace pointing elsewhere = blocker
            }
            free |= sure;
        }

        private bool Place(int i, int shape)
        {
            _cell[i] = shape;
            _trail.Add(i);

            for (int d = 0; d < 4; d++)
            {
                if ((shape >> d & 1) == 0) continue;
                int n = _nb[i][d];
                if (IsTrace(_cell[n]) && !Union(i, n))
                    return false;                           // closed a loop that doesn't cover everything
            }
            return true;
        }

        private List<int> DotNeighbors(int i)
        {
            var result = new List<int>(4);
            foreach (int n in _nb[i])
                if (n >= 0 && _cell[n] == 0) result.Add(n);
            return result;
        }

        // union-find by size, no path compression, so unions can be rolled back
        private int Find(int a)
        {
            while (_parent[a] != a) a = _parent[a];
            return a;
        }

        private bool Union(int a, int b)
        {
            int ra = Find(a), rb = Find(b);
            if (ra == rb) return _size[ra] == _total;       // a loop is fine only if it is the whole board

            if (_size[ra] < _size[rb]) (ra, rb) = (rb, ra);
            _parent[rb] = ra;
            _size[ra] += _size[rb];
            _ufStack.Add(rb);
            return true;
        }

        private void Undo(int trailMark, int ufMark)
        {
            while (_ufStack.Count > ufMark)
            {
                int child = _ufStack[^1];
                _ufStack.RemoveAt(_ufStack.Count - 1);
                int parent = _parent[child];
                _size[parent] -= _size[child];
                _parent[child] = child;
            }
            while (_trail.Count > trailMark)
            {
                _cell[_trail[^1]] = 0;
                _trail.RemoveAt(_trail.Count - 1);
            }
        }

        private static bool IsTrace(int code) => code != 0 && code != Wall;

        private static int ToCode(char c) => c switch
        {
            '.' => 0,
            '#' => Wall,
            '-' => 5,
            '|' => 10,
            'F' => 12,
            '7' => 9,
            'L' => 6,
            'J' => 3,
            _ => throw new InvalidOperationException($"Unknown tile '{c}'")
        };

        private static char ToChar(int code) => code switch
        {
            0 => '.',
            Wall => '#',
            5 => '-',
            10 => '|',
            12 => 'F',
            9 => '7',
            6 => 'L',
            3 => 'J',
            _ => throw new InvalidOperationException($"Bad tile code {code}")
        };
    }
}
