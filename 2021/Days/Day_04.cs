using System.Diagnostics;
using Core;

namespace AoC_2021.Days;

public sealed class Day_04 : BaseDay
{
    private readonly int[] _numbers;
    private readonly List<Board> _boards;

    public Day_04()
    {
        var input = File.ReadAllLines(InputFilePath);
        _numbers = input[0].ParseInts();
        _boards = input[2..].SplitBy("").Select(block => new Board(block)).ToList();
    }

    public override async ValueTask<string> Solve_1()
    {
        foreach (var drawn in _numbers)
        {
            foreach (var b in _boards)
            {
                b.Draw(drawn);
            }
            var winningScore = _boards
                .Where(b => b.HasBingo())
                .Select(b => b.Score())
                .FirstOrDefault();

            if (winningScore > 0)
                return winningScore.ToString();
        }
        return "";
    }

    public override async ValueTask<string> Solve_2()
    {
        var openBoards = new HashSet<Board>(_boards);

        foreach (var drawn in _numbers)
        {
            foreach (var b in _boards)
            {
                b.Draw(drawn);
            }
            var doneBoards = openBoards.Where(b => b.HasBingo()).ToList();
            openBoards.ExceptWith(doneBoards);

            if (openBoards.Count == 0)
            {
                // Last one was just removed
                return doneBoards[0].Score().ToString();
            }
        }
        return "";
    }
}

public class Board
{
    public (int num, bool wasDrawn)[][] Numbers { get; }
    private int _lastDrawn = -1;

    public Board(IEnumerable<string> lines)
    {
        var numbers = lines.Select(line => line.Split(" ", StringSplitOptions.RemoveEmptyEntries));
        Numbers = numbers.Select(s => s.Select(item => (int.Parse(item), false)).ToArray()).ToArray();
    }

    internal void Draw(int drawn)
    {
        _lastDrawn = drawn;

        foreach (var row in Numbers)
            for (var i = 0; i < row.Length; i++)
                if (row[i].num == drawn)
                    row[i].wasDrawn = true;
    }

    internal bool HasBingo()
    {
        var rows = Numbers.Any(row => row.All(x => x.wasDrawn));
        var cols = GetColumns().Any(col => col.All(x => x.wasDrawn));
        return rows || cols;
    }

    private IEnumerable<IEnumerable<(int num, bool wasDrawn)>> GetColumns()
    {
        for (var i = 0; i < Numbers[0].Length; i++)
            yield return GetColumn(i);

        IEnumerable<(int num, bool wasDrawn)> GetColumn(int idx)
            => Numbers.Select(row => row[idx]);
    }

    internal int Score()
    {
        Debug.Assert(HasBingo());
        return _lastDrawn * Numbers.Sum(row => row.Sum(x => x.wasDrawn ? 0 : x.num));
    }
}
