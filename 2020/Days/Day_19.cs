using System.Text.RegularExpressions;
using Core;

namespace AoC_2020.Days;

public sealed class Day_19 : BaseDay
{
    private readonly Dictionary<int, string> _cache = new();
    private readonly string[] _rules;
    private readonly string[] _messages;
    private Dictionary<int, string> _ruleDict = new();

    public Day_19()
    {
        var input = File.ReadAllLines(InputFilePath).SplitBy("");
        _rules = input[0].Select(l => l.Replace("\"", "")).ToArray();
        _messages = input[1].ToArray();
    }

    public override async ValueTask<string> Solve_1()
    {
        static KeyValuePair<int, string> ParseRule(string rule)
        {
            var parts = rule.Split(": ");
            return KeyValuePair.Create(int.Parse(parts[0]), parts[1]);
        }

        _ruleDict = new Dictionary<int, string>(_rules.Select(ParseRule));
        var regex = new Regex("^" + Resolve(0) + "$", RegexOptions.ExplicitCapture);
        return _messages.Count(regex.IsMatch).ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        // 0: 8 11
        // 8: 42 | 42 8
        // 11: 42 31 | 42 11 31
        // => 42*m 42*n 31*n where m, n > 0

        var p42 = Resolve(42);
        var p31 = Resolve(31);
        var overall = new Regex($"^{p42}+(?'n'{p42})+(?'-n'{p31})+(?(n)(?!))$", RegexOptions.ExplicitCapture);
        return _messages.Count(overall.IsMatch).ToString();
    }

    private string Resolve(int index)
    {
        var value = _ruleDict[index];
        var addParens = value.Contains("|");
        if (!value.Any(char.IsDigit))
        {
            return value;
        }
        var links = value.ParseInts();
        var repl = links.Distinct()
            .ToDictionary(link => link, link => _cache.GetOrAdd(link, Resolve));
        value = Regex.Replace(value, @"\d+", m => repl[int.Parse(m.Value)]);

        if (addParens)
        {
            value = "(" + value + ")";
        }
        return value.Replace(" ", "");
    }
}
