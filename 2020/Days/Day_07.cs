using System.Text.RegularExpressions;
using Core;

namespace AoC_2020.Days;

public sealed class Day_07 : BaseDay
{
    private readonly Dictionary<string, (string color, int count)[]> _contentsOf = new();
    private readonly Dictionary<string, List<string>> _containersOf = new();

    public Day_07()
    {
        var input = File.ReadAllLines(InputFilePath);

        var containerRegex = new Regex(@"(\w+ \w+) bags contain");
        var contentRegex = new Regex(@"(\d) (\w+ \w+) bag");

        foreach (var line in input)
        {
            var container = containerRegex.Match(line).Groups[1].Value;
            var content = contentRegex.Matches(line)
                .Select(match => (color: match.Groups[2].Value, count: int.Parse(match.Groups[1].Value)))
                .ToArray();

            _contentsOf[container] = content;
            foreach (var (color, _) in content)
                _containersOf.AddToList(color, container);
        }
    }

    public override async ValueTask<string> Solve_1()
    {
        var emptyList = new List<string>();
        var search = new BreadthFirstSearch<string>(StringComparer.Ordinal, bag => _containersOf.GetValueOrDefault(bag, emptyList))
        {
            PerformParallelSearch = false
        };
        return search.FindAll("shiny gold", bag => bag != "shiny gold").Count.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var content = new Dictionary<string, int>();
        var newContent = new Dictionary<string, int>();

        foreach (var (color, count) in _contentsOf["shiny gold"])
            newContent.Add(color, count);

        while (newContent.Any())
        {
            foreach (var kvp in newContent)
                content.AddOrModify(kvp.Key, 0, c => c + kvp.Value);

            var nextItems = newContent
                .SelectMany(bag => _contentsOf[bag.Key].Select(child => child with { count = bag.Value * child.count }))
                .ToList();
            newContent.Clear();
            foreach (var (color, count) in nextItems)
                newContent.AddOrModify(color, 0, c => c + count);
        }

        return content.Values.Sum().ToString();
    }
}
