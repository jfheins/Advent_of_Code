using System.Diagnostics;
using System.Drawing;
using System.Text.RegularExpressions;
using Core;

namespace AoC_2020.Days;

public sealed class Day_20 : BaseDay
{
    private readonly Dictionary<int, FiniteGrid2D<char>> _tiles = new();
    private readonly Dictionary<int, List<char[]>> _edges = new();
    private int _cornerId;

    public Day_20()
    {
        var input = File.ReadAllLines(InputFilePath);
        for (var i = 0; i < input.Length; i += 12)
        {
            var id = input[i].ParseInts(1)[0];
            _tiles.Add(id, Grid2D.FromArray(input, (i + 1)..(i + 11), ..10));
        }
    }

    public override async ValueTask<string> Solve_1()
    {
        foreach (var tile in _tiles)
        {
            _edges[tile.Key] = new List<char[]>();
            foreach (var dir in Directions.All4)
            {
                _edges[tile.Key].Add(tile.Value.GetEdge(dir).ToArray());
                _edges[tile.Key].Add(tile.Value.GetEdge(dir).Reverse().ToArray());
            }
        }

        var prod = 1L;
        foreach (var tile in _tiles)
        {
            var tilesEdges = _edges[tile.Key];
            var matchingEdges = _edges.Count(other => ShareEdge(tilesEdges, other.Value));
            if (matchingEdges == 3)
            {
                prod *= tile.Key;
                _cornerId = tile.Key;
            }

            Debug.Assert(matchingEdges <= 5);
        }

        return prod.ToString();
    }

    private static bool ShareEdge(List<char[]> a, List<char[]> b)
    {
        return a.CartesianProduct(b).Any(t => t.Item1.SequenceEqual(t.Item2));
    }

    private static List<(bool flipped, Direction dir, char[] edge)> GetEdgesWithFlips(FiniteGrid2D<char> grid,
        Direction[] dirs)
    {
        var edges = dirs.Select(d => (flipped: false, d, edge: grid.GetEdge(d).ToArray())).ToList();
        return edges.Concat(edges.Select(e => (flipped: true, e.d, e.edge.Reverse().ToArray()))).ToList();
    }

    private static IEnumerable<FiniteGrid2D<char>> GetMixed(FiniteGrid2D<char> grid)
    {
        // 4 rotations
        var dim = grid.Width - 1;
        yield return grid;
        yield return new FiniteGrid2D<char>(grid.Width, grid.Height, (x, y) => grid[dim - y, x]); // rotated
        yield return
            new FiniteGrid2D<char>(grid.Width, grid.Height, (x, y) => grid[dim - x, dim - y]); // rotated twice
        yield return
            new FiniteGrid2D<char>(grid.Width, grid.Height, (x, y) => grid[y, dim - x]); // rotated three times
        // 4 flipped rotations
        var flipped = new FiniteGrid2D<char>(grid.Width, grid.Height, (x, y) => grid[dim - x, y]);
        yield return flipped;
        yield return
            new FiniteGrid2D<char>(flipped.Width, flipped.Height, (x, y) => flipped[dim - y, x]); // rotated
        yield return
            new FiniteGrid2D<char>(flipped.Width, flipped.Height,
                (x, y) => flipped[dim - x, dim - y]); // rotated twice
        yield return
            new FiniteGrid2D<char>(flipped.Width, flipped.Height,
                (x, y) => flipped[y, dim - x]); // rotated three times
    }

    private KeyValuePair<int, List<char[]>> GetNeighbor(int exclude, List<char[]> boundary)
    {
        return _edges
            .Where(e => e.Key != exclude)
            .Where(e => !_placed.Contains(e.Key)).Single(e => ShareEdge(e.Value, boundary));
    }

    private KeyValuePair<int, List<char[]>> GetNeighbor(int exclude, List<char[]> boundary1, List<char[]> boundary2)
    {
        return _edges
            .Where(e => e.Key != exclude)
            .Where(e => !_placed.Contains(e.Key))
            .Single(e => ShareEdge(e.Value, boundary1) && ShareEdge(e.Value, boundary2));
    }

    private IList<KeyValuePair<int, List<char[]>>> GetNeighbors(int exclude, List<char[]> boundary)
    {
        return _edges
            .Where(e => e.Key != exclude)
            .Where(e => !_placed.Contains(e.Key))
            .Where(e => ShareEdge(e.Value, boundary)).ToList();
    }

    private readonly int[,] _field = new int[12, 12];
    private readonly HashSet<int> _placed = new();

    private readonly Dictionary<(int x, int y), FiniteGrid2D<char>> _orientedTiles = new();

    public override async ValueTask<string> Solve_2()
    {
        const int dim = 12;

        var topLeft = _edges[_cornerId];
        var neighbors = _edges
            .Where(e => e.Key != _cornerId).Where(e => ShareEdge(e.Value, topLeft)).ToList();

        // First line
        _field[0, 0] = _cornerId;
        _placed.Add(_cornerId);

        var current = GetEdgesWithFlips(_tiles[_cornerId], Directions.Horizontal);
        for (var i = 1; i < dim; i++)
        {
            var rightN = neighbors.Where(n => n.Value.Any(ne => current.Any(te => te.edge.SequenceEqual(ne))))
                .MinBy(n => GetNeighbors(n.Key, n.Value).Count);

            if (!_placed.Add(rightN.Key))
                break;
            _field[i, 0] = rightN.Key;

            current = GetEdgesWithFlips(_tiles[rightN.Key], Directions.All4);
            neighbors = _edges
                .Where(e => !_placed.Contains(e.Key)).Where(e => ShareEdge(e.Value, rightN.Value)).ToList();
        }

        for (var y = 1; y < dim; y++)
        {
            // More lines
            var upperId = _field[0, y - 1];
            var current2 = GetNeighbor(upperId, _edges[upperId]);
            _field[0, y] = current2.Key;
            _placed.Add(current2.Key);

            for (var x = 1; x < dim; x++)
            {
                upperId = _field[x, y - 1];
                var rightN = GetNeighbor(-1, current2.Value, _edges[upperId]);

                _field[x, y] = rightN.Key;
                if (!_placed.Add(rightN.Key)) break;

                current2 = rightN;
            }
        }
        // ids passen, nur noch richtig flippen und drehen

        // orient first tile correctly
        var orientation = GetMixed(_tiles[_field[0, 0]]).Single(p =>
        {
            var right = p.GetEdge(Direction.Right).ToArray();
            var down = p.GetEdge(Direction.Down).ToArray();
            return _edges[_field[1, 0]].Any(e => e.SequenceEqual(right)) &&
                   _edges[_field[0, 1]].Any(e => e.SequenceEqual(down));
        });
        _orientedTiles[(0, 0)] = orientation;
        for (var x = 1; x < dim; x++)
        {
            var reference = _orientedTiles[(x - 1, 0)];
            _orientedTiles[(x, 0)] = GetMixed(_tiles[_field[x, 0]]).Single(t => MatchesLr(reference, t));
        }

        for (var y = 1; y < dim; y++)
        {
            for (var x = 0; x < dim; x++)
            {
                var reference = _orientedTiles[(x, y - 1)];
                _orientedTiles[(x, y)] = GetMixed(_tiles[_field[x, y]]).Single(t => MatchesTb(reference, t));
            }
        }

        var clipped = _orientedTiles.ToDictionary(kvp => kvp.Key, kvp => Clip(kvp.Value));

        var tileWidth = clipped.Values.First().Width;
        var bigDimension = tileWidth * dim;

        var merged = new FiniteGrid2D<char>(bigDimension, bigDimension, (x, y) =>
        {
            var tile = (x / tileWidth, y / tileWidth);
            var inner = new Point(x % tileWidth, y % tileWidth);
            return clipped[tile][inner];
        });

        var properImage = GetMixed(merged).MaxBy(CountMonstersInGrid)!;
        var water = properImage.Count(x => x.value == '#');
        var monsterCount = properImage.Count(x => IsMonsterAt(x.pos, properImage));

        return (water - 15 * monsterCount).ToString();
    }

    private bool MatchesLr(FiniteGrid2D<char> left, FiniteGrid2D<char> right)
        => left.GetEdge(Direction.Right).SequenceEqual(right.GetEdge(Direction.Left));

    private bool MatchesTb(FiniteGrid2D<char> top, FiniteGrid2D<char> bottom)
        => top.GetEdge(Direction.Down).SequenceEqual(bottom.GetEdge(Direction.Up));

    private static FiniteGrid2D<char> Clip(FiniteGrid2D<char> source)
        => new(source.Width - 2, source.Height - 2, (x, y) => source[x + 1, y + 1]);

    private int CountMonstersInGrid(FiniteGrid2D<char> grid)
        => grid.Count(x => IsMonsterAt(x.pos, grid));

    private static readonly Regex[] MonsterLines =
    {
        new("..................#."),
        new("#....##....##....###"),
        new(".#..#..#..#..#..#...")
    };

    private static bool IsMonsterAt(Point p, FiniteGrid2D<char> grid)
    {
        string GetLine(Point start) => string.Concat(Enumerable.Range(0, 20)
            .Select(dx => grid.GetValueOrDefault(start.MoveBy(dx, 0), 'x')));

        return MonsterLines[0].IsMatch(GetLine(p))
               && MonsterLines[1].IsMatch(GetLine(p.MoveTo(Direction.Down)))
               && MonsterLines[2].IsMatch(GetLine(p.MoveTo(Direction.Down, 2)));
    }
}
