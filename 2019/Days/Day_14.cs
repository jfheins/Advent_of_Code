using System.Text.RegularExpressions;
using Core;

namespace AoC_2019.Days;

public sealed partial class Day_14 : BaseDay
{
    private const long AvailableOre = 1_000_000_000_000L;

    private readonly Dictionary<string, Reaction> _reactions;
    private readonly Dictionary<string, int> _levels = new() { { "ORE", 0 } };
    private long _minOrePerFuel;

    public Day_14()
    {
        _reactions = File.ReadAllLines(InputFilePath).Select(ParseReaction).ToDictionary(x => x.Result.Name);
        GetLevel("FUEL");
    }

    public override async ValueTask<string> Solve_1()
    {
        _minOrePerFuel = GetNeededOreForFuel(1);
        return _minOrePerFuel.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var lowerBound = AvailableOre / _minOrePerFuel;
        return new BinarySearch<long>(fuel => GetNeededOreForFuel(fuel) <= AvailableOre).FindLast(lowerBound).ToString();
    }

    private long GetNeededOreForFuel(long amount)
    {
        var needed = new Dictionary<string, long> { { "FUEL", amount } };

        while (needed.Any(x => x.Key != "ORE"))
        {
            // Chemicals of the highest level are not needed for anything else that is still missing
            var (product, productAmount) = needed.MaxBy(x => _levels[x.Key]);
            needed.Remove(product);
            var reaction = _reactions[product];
            var reactionCount = (long)Math.Ceiling(productAmount / (double)reaction.Result.Amount);
            foreach (var reagent in reaction.Reagents)
                needed.AddOrModify(reagent.Name, 0, x => checked(x + reagent.Amount * reactionCount));
        }

        return needed["ORE"];
    }

    /// <summary>Length of the longest reaction chain from ORE to the product.</summary>
    private int GetLevel(string product)
        => _levels.GetOrAdd(product, p => _reactions[p].Reagents.Max(x => GetLevel(x.Name)) + 1);

    private static Reaction ParseReaction(string line)
    {
        var chemicals = ChemicalRegex().Matches(line)
            .SelectArray(m => new Chemical(m.Groups[2].Value, int.Parse(m.Groups[1].Value)));
        return new Reaction(chemicals[..^1], chemicals[^1]);
    }

    [GeneratedRegex(@"(\d+) ([A-Z]+)")]
    private static partial Regex ChemicalRegex();

    private record Chemical(string Name, int Amount);

    private record Reaction(Chemical[] Reagents, Chemical Result);
}
