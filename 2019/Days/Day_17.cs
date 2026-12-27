using System.Drawing;
using System.Text.RegularExpressions;
using Core;

namespace AoC_2019.Days;

public sealed partial class Day_17 : BaseDay
{
    private const int MaxInputLength = 20;
    private readonly FiniteGrid2D<char> _map;

    public Day_17()
    {
        var computer = LongCodeComputer.FromFile(InputFilePath);
        computer.Run();
        var image = string.Concat(computer.Outputs.Select(o => (char)o));
        _map = new FiniteGrid2D<char>(image.Split('\n', StringSplitOptions.RemoveEmptyEntries));
    }

    public override async ValueTask<string> Solve_1()
    {
        return _map
            .Where(t => IsScaffold(t.pos) && t.pos.MoveLURD().All(IsScaffold))
            .Sum(t => t.pos.X * t.pos.Y)
            .ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var functions = new Stack<string>();
        if (!FindPathFunctions(TracePath(), functions, out var mainRoutine))
            throw new InvalidOperationException("The path cannot be split into three functions.");

        var computer = LongCodeComputer.FromFile(InputFilePath);
        computer.Store(0, 2);
        computer.QueueInput(string.Join(',', mainRoutine.Split(' ', StringSplitOptions.RemoveEmptyEntries)));
        foreach (var function in functions.Reverse())
            computer.QueueInput(string.Join(',', TokenRegex().Matches(function)));
        computer.QueueInput("n"); // no video feed

        computer.Run();
        return computer.Outputs.Last().ToString();
    }

    private bool IsScaffold(Point p) => _map.GetValueOrDefault(p, '.') != '.';

    /// <summary>Walks along the scaffold, going straight ahead at every intersection. For example R8L12R8</summary>
    private string TracePath()
    {
        var position = _map.FindFirst('^');
        var heading = Direction.Up;
        var path = "";
        while (true)
        {
            if (IsScaffold(position.MoveTo(heading.TurnClockwise())))
            {
                heading = heading.TurnClockwise();
                path += 'R';
            }
            else if (IsScaffold(position.MoveTo(heading.TurnCounterClockwise())))
            {
                heading = heading.TurnCounterClockwise();
                path += 'L';
            }
            else
                return path;

            var steps = 0;
            while (IsScaffold(position.MoveTo(heading)))
            {
                position = position.MoveTo(heading);
                steps++;
            }

            path += steps;
        }
    }

    private static bool FindPathFunctions(string path, Stack<string> functions, out string mainRoutine)
    {
        mainRoutine = path;
        if (functions.Count == 3)
        {
            // Only function calls may be left, and they have to fit into the main routine
            return path.All(c => c is 'A' or 'B' or 'C' or ' ')
                   && 2 * path.Count(char.IsLetter) - 1 <= MaxInputLength;
        }

        var functionName = (char)('A' + functions.Count);
        foreach (var prefix in GetPossiblePrefixSegments(path))
        {
            functions.Push(prefix);
            if (FindPathFunctions(path.Replace(prefix, functionName + " "), functions, out mainRoutine))
                return true;
            functions.Pop();
        }

        return false;
    }

    private static IEnumerable<string> GetPossiblePrefixSegments(string path)
    {
        var nextSegment = SegmentRegex().Match(path);
        var tokenLengths = TokenRegex().Matches(nextSegment.Value)
            .Select(token => token.Length)
            .CumulativeSum()
            .Where((length, commas) => length + commas <= MaxInputLength);

        return tokenLengths.Reverse().Select(length => path.Substring(nextSegment.Index, length));
    }

    [GeneratedRegex(@"\b[RL0-9]+")]
    private static partial Regex SegmentRegex();

    [GeneratedRegex(@"[RL]|\d{1,2}")]
    private static partial Regex TokenRegex();
}
