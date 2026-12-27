using Core;

namespace AoC_2020.Days;

public sealed class Day_21 : BaseDay
{
    private readonly List<(string[] ing, string[] allerg)> _foods;

    public Day_21()
    {
        _foods = File.ReadAllLines(InputFilePath).SelectList(ParseLine);
    }

    private static (string[] ing, string[] allerg) ParseLine(string line)
    {
        var halves = line.Split("(contains ");
        var i = halves[0].Split(" ", StringSplitOptions.RemoveEmptyEntries);
        var a = halves[1][..^1].Split(", ");
        return (i, a);
    }

    public override async ValueTask<string> Solve_1()
    {
        var allIngredients = new HashSet<string>(_foods.SelectMany(x => x.ing));
        var allAllergens = new HashSet<string>(_foods.SelectMany(x => x.allerg));

        var count = 0;
        foreach (var ingredient in allIngredients)
        {
            var possible = new HashSet<string>(allAllergens);
            foreach (var (ing, allerg) in _foods)
            {
                if (!ing.Contains(ingredient))
                    possible.ExceptWith(allerg);
            }
            if (possible.Count == 0)
            {
                count += _foods.Count(x => x.ing.Contains(ingredient));
            }
        }

        return count.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var allIngredients = new HashSet<string>(_foods.SelectMany(x => x.ing));
        var allAllergens = new HashSet<string>(_foods.SelectMany(x => x.allerg));

        var possible = new Dictionary<string, HashSet<string>>();
        foreach (var ingredient in allIngredients)
        {
            possible[ingredient] = new HashSet<string>(allAllergens);
            foreach (var (ing, allerg) in _foods)
            {
                if (!ing.Contains(ingredient))
                    possible[ingredient].ExceptWith(allerg);
            }
        }

        var known = new List<(string i, string a)>();
        while (possible.Any(x => x.Value.Count > 0))
        {
            var ele = possible.First(x => x.Value.Count == 1);
            known.Add((ele.Key, ele.Value.First()));
            _ = possible.Remove(ele.Key);
            foreach (var other in possible)
            {
                other.Value.ExceptWith(ele.Value);
            }
        }

        return string.Join(",", known.OrderBy(x => x.a, StringComparer.Ordinal).Select(x => x.i));
    }
}
