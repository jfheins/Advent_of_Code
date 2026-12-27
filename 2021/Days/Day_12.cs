using Core;

namespace AoC_2021.Days;

public sealed class Day_12 : BaseDay
{
    private readonly Dictionary<int, List<int>> _edges = new();
    private readonly List<string> _nodeNames;
    private readonly int _start;
    private readonly int _end;

    public Day_12()
    {
        var input = File.ReadAllLines(InputFilePath).Select(ParseLine).ToList();
        var stringEdges = new Dictionary<string, List<string>>();

        foreach (var (left, right) in input)
        {
            AddEdge(left, right);
            AddEdge(right, left);
        }
        _nodeNames = stringEdges.Keys.ToList();
        _start = _nodeNames.IndexOf("start");
        _end = _nodeNames.IndexOf("end");

        foreach (var smallCave in _nodeNames.Where(IsSmallCave))
        {
            var srcIndex = _nodeNames.IndexOf(smallCave);
            _edges[srcIndex] = stringEdges[smallCave].SelectMany(ResolveNode).ToList();
        }

        (string src, string dest) ParseLine(string line) => line.Split("-").ToTuple2();

        void AddEdge(string from, string to)
        {
            if (to != "start")
                stringEdges.AddToList(from, to);
        }

        IEnumerable<int> ResolveNode(string caveName)
        {
            return IsSmallCave(caveName)
                ? _nodeNames.IndexOf(caveName).ToEnumerable()
                : stringEdges[caveName].Select(it => _nodeNames.IndexOf(it));
        }
    }

    private static bool IsSmallCave(string s) => char.IsLower(s[0]);

    public override async ValueTask<string> Solve_1()
    {
        return Explore(false).ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        return Explore(true).ToString();
    }

    private int Explore(bool allowOneDuplicate)
    {
        var pathCount = 0;
        var visitedCaves = new HashSet<int>();
        ExploreCave(_start, allowOneDuplicate);
        return pathCount;

        void ExploreCave(int node, bool allowSecondVisit)
        {
            if (node == _end)
            {
                pathCount++;
                return;
            }

            foreach (var neighbor in _edges[node])
            {
                var isNewCave = WalkIntoCave(neighbor);

                if (isNewCave || allowSecondVisit)
                {
                    var allowSecondVisitInFuture = allowSecondVisit && isNewCave;
                    ExploreCave(neighbor, allowSecondVisitInFuture);
                }

                if (isNewCave)
                    visitedCaves.Remove(neighbor);
            }
        }

        bool WalkIntoCave(int cave) => visitedCaves.Add(cave);
    }
}
