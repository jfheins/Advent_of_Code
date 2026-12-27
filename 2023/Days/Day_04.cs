using Core;

namespace AoC_2023.Days;

public sealed class Day_04 : BaseDay
{
    private readonly string[] _input;

    public Day_04()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    public override async ValueTask<string> Solve_1()
    {
        var total = 0L;
        foreach (var line in _input)
        {
            var overlap = CountMatches(line);
            if (overlap > 0)
                total += (long)Math.Pow(2, overlap - 1);
        }
        return total.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var cards = _input.SelectArray(line => (overlap: CountMatches(line), count: 1L));

        for (var i = 0; i < cards.Length; i++)
        {
            var card = cards[i];
            var endIdx = card.overlap + i + 1;
            for (var j = i + 1; j < Math.Min(cards.Length, endIdx); j++)
            {
                cards[j].count += card.count;
            }
        }

        return cards.Sum(t => t.count).ToString();
    }

    private static int CountMatches(string line)
    {
        var numbers = line.Split(':')[1].Split('|');
        var winning = numbers[0].ParseInts().ToHashSet();
        var have = numbers[1].ParseInts().ToHashSet();
        return winning.Intersect(have).Count();
    }
}
