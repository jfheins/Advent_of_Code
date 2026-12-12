using System.Diagnostics;
using System.Drawing;
using System.Text.RegularExpressions;
using Core;

namespace AoC_2026.Days;

public sealed class Day_12 : BaseDay
{
    private const char RootRoom = 'T';
    private const int Expansions = 8;

    /// Nested layers: T deployed recursively (1) + the expansions (8) + the final mundane layer (1).
    /// Layer 1 = mundane rooms (made of tiles), layer 2 = rooms made of mundane rooms, ..., layer Depth = the whole map.
    private const int Depth = Expansions + 2;

    /// "No way". Far below long.MaxValue so that adding two of them cannot overflow.
    private const long Unreachable = long.MaxValue / 4;

    /// Children = the recursive layout (a letter per cell), Maze = the mundane layout ('#' wall, '.' empty).
    private sealed record Room(char Name, FiniteGrid2D<char> Children, FiniteGrid2D<char> Maze);

    /// Everything the rest of the map needs to know about one room of one layer (steps, without the grid around it):
    ///   Edge[from, to]  from the opening on side 'from' to the opening on side 'to'
    ///   FromLeft[to]    from ANY empty tile of the room's left column to the opening on side 'to'
    ///   ToRight[from]   from the opening on side 'from' to ANY empty tile of the room's right column
    ///   LeftToRight     from any empty tile of the left column to any of the right column
    private sealed record Profile(long[,] Edge, long[] FromLeft, long[] ToRight, long LeftToRight);

    /// A single tile has no inside, so everything is free.
    private static readonly Profile Tile = new(new long[4, 4], new long[4], new long[4], 0);

    // Search node: standing on a cell of a room, either just entered through Side, or about to leave through Side.
    private readonly record struct Node(int X, int Y, Direction Side, bool Exit);

    private readonly string[] _lines;

    public Day_12()
    {
        _lines = File.ReadAllLines(InputFilePath);
    }

    public override async ValueTask<string> Solve_1()
    {
        var rooms = ParseRooms(_lines);
        var root = Profiles(rooms, Depth)[RootRoom];
        return root.LeftToRight.ToString();

    }

    public override ValueTask<string> Solve_2()
    {
        return ValueTask.FromResult("-");
    }

    // ---------------------------------------------------------------- parsing

    private static Dictionary<char, Room> ParseRooms(string[] lines)
    {
        // three blocks per room: [header] [letters] [maze]. Empty blocks (two blank lines in a row) are dropped.
        var rooms = new Dictionary<char, Room>();
        foreach (var chunk in lines.SplitBy("").Where(b => b.Count > 0).Chunk(3))
        {
            var (header, letters, maze) = (chunk[0], chunk[1], chunk[2]);

            var match = Regex.Match(header[0], "^Room \"(.)\":$");
            Debug.Assert(header.Count == 1 && match.Success, $"expected a single header line like Room \"X\":, got {header.Count} line(s)");
            Debug.Assert(letters.Count == maze.Count
                         && letters.All(l => l.Length == letters.Count)
                         && maze.All(l => l.Length == maze.Count && l.All(c => c is '#' or '.')),
                         "expected a square letter grid followed by a square maze of '#' and '.' of the same size");

            char name = match.Groups[1].Value[0];
            var room = new Room(name, new FiniteGrid2D<char>(letters), new FiniteGrid2D<char>(maze));
            int size = room.Maze.Width;
            if (size % 2 == 0)
                throw new InvalidDataException($"Room '{name}': expected an odd size, got {size}");

            // the model below relies on: the border is closed except for the four middle openings
            var openings = Directions.All4.Select(d => Opening(d, size)).ToHashSet();
            foreach (var cell in room.Maze)
            {
                var p = cell.pos;
                bool border = p.X == 0 || p.Y == 0 || p.X == size - 1 || p.Y == size - 1;
                if (border && cell.value == '.' != openings.Contains(p))
                    throw new InvalidDataException($"Room '{name}': the border must be closed except for the four middle openings");
            }

            rooms.Add(name, room);
        }
        return rooms;
    }

    /// Profiles of every room at the given layer. Only the previous layer is kept while building the next one.
    private static Dictionary<char, Profile> Profiles(Dictionary<char, Room> rooms, int depth)
    {
        Dictionary<char, Profile>? previous = null;
        for (int layer = 1; layer <= depth; layer++)
        {
            var below = previous;
            previous = rooms.ToDictionary(r => r.Key, r => Build(r.Value, layer == 1, below));
        }
        return previous!;
    }

    private static Profile Build(Room room, bool mundane, Dictionary<char, Profile>? below)
    {
        int size = room.Maze.Width;

        // mundane: the maze decides, the cells are tiles. Recursive: every cell is a room named by the letter.
        bool Passable(Point p) => !mundane || room.Maze[p] == '.';
        Profile ChildAt(Point p)
        {
            if (mundane) return Tile;
            var childName = room.Children[p];
            return below!.TryGetValue(childName, out var profile)
                ? profile
                : throw new InvalidDataException($"Room '{room.Name}' uses unknown room '{childName}'");
        }

        var edge = new long[4, 4];
        var toRight = new long[4];
        var fromLeft = new long[4];

        // start at the opening of each side in turn
        foreach (var from in Directions.All4)
        {
            var open = Opening(from, size);
            var dist = Search([(new Node(open.X, open.Y, from, false), 0L)]);
            foreach (var to in Directions.All4)
                edge[(int)from, (int)to] = ExitAt(dist, to);
            toRight[(int)from] = ReachRight(dist);
        }

        // start anywhere in the left column: standing in the child, on the way out through any of its sides
        var sources = new List<(Node node, long cost)>();
        for (int y = 0; y < size; y++)
        {
            var p = new Point(0, y);
            if (!Passable(p)) continue;
            foreach (var to in Directions.All4)
            {
                long cost = ChildAt(p).FromLeft[(int)to];
                if (cost < Unreachable)
                    sources.Add((new Node(0, y, to, true), cost));
            }
        }
        var all = Search(sources);
        foreach (var to in Directions.All4)
            fromLeft[(int)to] = ExitAt(all, to);

        return new Profile(edge, fromLeft, toRight, ReachRight(all));

        // Dijkstra over (cell, side, entered/leaving), several starts allowed
        Dictionary<Node, long> Search(IEnumerable<(Node node, long cost)> starts)
        {
            var best = new Dictionary<Node, long>();
            var queue = new PriorityQueue<Node, long>();
            foreach (var (node, cost) in starts)
                Relax(node, cost);

            while (queue.TryDequeue(out var current, out var distance))
            {
                if (distance > best[current]) continue; // outdated queue entry

                var pos = new Point(current.X, current.Y);
                if (!current.Exit)
                {
                    // walk through the room on this cell, from the side we came in to any side
                    var through = ChildAt(pos).Edge;
                    foreach (var to in Directions.All4)
                    {
                        long inside = through[(int)current.Side, (int)to];
                        if (inside < Unreachable)
                            Relax(current with { Side = to, Exit = true }, distance + inside);
                    }
                }
                else
                {
                    // leave through Side: one step into the neighbouring cell, entering it from the opposite side
                    var target = pos + current.Side.ToSize();
                    if (target.X >= 0 && target.Y >= 0 && target.X < size && target.Y < size && Passable(target))
                        Relax(new Node(target.X, target.Y, current.Side.Opposite(), false), distance + 1);
                }
            }
            return best;

            void Relax(Node node, long cost)
            {
                if (!best.TryGetValue(node, out var known) || cost < known)
                {
                    best[node] = cost;
                    queue.Enqueue(node, cost);
                }
            }
        }

        // cheapest way to have left the room through the opening on this side
        long ExitAt(Dictionary<Node, long> dist, Direction side)
        {
            var open = Opening(side, size);
            return dist.GetValueOrDefault(new Node(open.X, open.Y, side, true), Unreachable);
        }

        // cheapest way to end on an empty tile of the right column: enter a cell there, then use its ToRight
        long ReachRight(Dictionary<Node, long> dist)
        {
            long best = Unreachable;
            foreach (var (node, cost) in dist)
            {
                if (node.Exit || node.X != size - 1) continue;
                long rest = ChildAt(new Point(node.X, node.Y)).ToRight[(int)node.Side];
                if (rest < Unreachable)
                    best = Math.Min(best, cost + rest);
            }
            return best;
        }
    }

    /// The cell of a room's border that is open on the given side (middle of that border).
    private static Point Opening(Direction side, int size) => side switch {
        Direction.Left => new Point(0, size / 2),
        Direction.Up => new Point(size / 2, 0),
        Direction.Right => new Point(size - 1, size / 2),
        Direction.Down => new Point(size / 2, size - 1),
        _ => throw new ArgumentOutOfRangeException(nameof(side))
    };
}
