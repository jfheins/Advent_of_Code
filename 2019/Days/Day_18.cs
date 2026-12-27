using System.Diagnostics;
using System.Drawing;
using Core;
using Core.Combinatorics;

namespace AoC_2019.Days;

public sealed class Day_18 : BaseDay
{
    private readonly FiniteGrid2D<char> _map;

    public Day_18()
    {
        _map = Grid2D.FromFile(InputFilePath);
    }

    public override async ValueTask<string> Solve_1()
    {
        return new Vault(_map).FindShortestPath().ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        // Split the map into four separate vaults with one robot each
        var map = new FiniteGrid2D<char>(_map);
        var center = map.FindFirst('@');
        map[center] = '#';
        foreach (var p in center.MoveLURD())
            map[p] = '#';
        foreach (var dir in Directions.Diagonal)
            map[center.MoveTo(dir)] = '@';

        return new Vault(map).FindShortestPath().ToString();
    }

    private sealed class Vault
    {
        /// <summary>All keys, plus one digit per robot for its starting position.</summary>
        private readonly HashSet<char> _allKeys;

        private readonly string[] _robots;
        private readonly Dictionary<(char, char), (int length, HashSet<char> necessaryKeys)> _keyPaths = new();

        public Vault(FiniteGrid2D<char> source)
        {
            var map = new FiniteGrid2D<char>(source);
            var starts = map.Where(t => t.value == '@').Select(t => t.pos).ToList();
            _robots = Enumerable.Range(1, starts.Count).Select(id => id.ToString()).ToArray();
            foreach (var (pos, robot) in starts.Zip(_robots))
                map[pos] = robot[0];

            var keyPositions = map.Where(t => char.IsLower(t.value) || char.IsDigit(t.value))
                .ToDictionary(t => t.value, t => t.pos);
            _allKeys = keyPositions.Keys.ToHashSet();

            // Populate key path cache
            var keyPoints = keyPositions.Values.ToHashSet();
            var search = new BreadthFirstSearch<Point>(null, p => p.MoveLURD().Where(x => map[x] != '#'))
            {
                PerformParallelSearch = false
            };
            foreach (var (key, position) in keyPositions)
            {
                foreach (var path in search.FindAll(position, p => p != position && keyPoints.Contains(p)))
                {
                    var neededKeys = path.Steps.Select(p => map[p]).Where(char.IsUpper).Select(char.ToLower).ToHashSet();
                    _keyPaths.Add((key, map[path.Target]), (path.Length, neededKeys));
                }
            }
        }

        /// <summary>
        /// A state contains one string per robot: all keys it has collected, with the last one at the end.
        /// The order of the others does not matter, so they are sorted.
        /// </summary>
        public int FindShortestPath()
        {
            var search = new AStarSearch<string[]>(new StateComparer(), Expander);
            return (int)search.FindFirst(_robots, IsFinished, EstimateRemainder)!.Cost;
        }

        private bool IsFinished(string[] state) => state.Sum(keys => keys.Length) == _allKeys.Count;

        private float EstimateRemainder(string[] state) => state.Sum(EstimateRemainder);

        private float EstimateRemainder(string keys)
        {
            var thisKey = keys[^1];
            var neededKeys = _allKeys.Except(keys).Where(k => _keyPaths.ContainsKey((thisKey, k))).ToList();

            if (neededKeys.Count == 0)
                return 0;

            var minFirst = neededKeys.Min(k => _keyPaths[(thisKey, k)].length);
            if (neededKeys.Count == 1)
                return minFirst;

            var minBetween = new TupleCombinations2<char>(neededKeys)
                .Select(pair => _keyPaths[pair].length)
                .Order()
                .Take(neededKeys.Count - 1)
                .Sum();

            return minFirst + minBetween;
        }

        private IEnumerable<(string[] node, float cost)> Expander(string[] state)
        {
            var ownedKeys = state.SelectMany(x => x).ToHashSet();
            for (var i = 0; i < state.Length; i++)
            {
                foreach (var (keys, cost) in Expander(state[i], ownedKeys))
                {
                    var newState = state.ToArray();
                    newState[i] = keys;
                    yield return (newState, cost);
                }
            }
        }

        private IEnumerable<(string keys, float cost)> Expander(string keys, HashSet<char> ownedKeys)
        {
            var thisKey = keys[^1];
            var sortedKeys = string.Concat(keys.Order());

            foreach (var otherKey in _allKeys.Except(ownedKeys))
            {
                if (_keyPaths.TryGetValue((thisKey, otherKey), out var path) && path.necessaryKeys.IsSubsetOf(ownedKeys))
                    yield return (sortedKeys + otherKey, path.length);
            }
        }
    }

    private sealed class StateComparer : IEqualityComparer<string[]>
    {
        public bool Equals(string[]? left, string[]? right)
        {
            Debug.Assert(left?.Length == right?.Length);
            return left.AsSpan().SequenceEqual(right);
        }

        public int GetHashCode(string[] obj)
            => obj.Length > 2 ? HashCode.Combine(obj[0], obj[1], obj[2]) : obj[0].GetHashCode();
    }
}
