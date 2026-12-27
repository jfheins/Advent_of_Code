using System.Diagnostics;
using Core;

namespace AoC_2020.Days;

internal record TicketField(string Name, List<Interval> Ranges)
{
    public bool IsValid(int value) => Ranges.Any(r => r.Contains(value));
    public bool IsValidForAll(IEnumerable<int> values) => values.All(IsValid);
}

public sealed class Day_16 : BaseDay
{
    private readonly TicketField[] _fields;
    private readonly int[] _myTicket;
    private readonly List<int[]> _nearbyTickets;

    public Day_16()
    {
        var input = File.ReadAllLines(InputFilePath).SplitBy("");
        Debug.Assert(input.Count == 3);
        Debug.Assert(input[1].First().Contains("your"));

        _fields = input[0].Select(ParseField).ToArray();
        _myTicket = input[1].ElementAt(1).ParseInts();
        _nearbyTickets = input[2].Skip(1).Select(l => l.ParseInts()).ToList();
    }

    private TicketField ParseField(string line)
    {
        var name = line[..line.IndexOf(':')];
        var ranges = line.ParseNNInts().Pairwise().Select2(Interval.FromInclusiveBounds);
        return new TicketField(name, ranges.ToList());
    }

    public override async ValueTask<string> Solve_1()
    {
        bool IsInvalidValue(int value) => !_fields.Any(f => f.IsValid(value));

        long errorRate = 0;
        foreach (var ticket in _nearbyTickets)
        {
            errorRate += ticket.Where(IsInvalidValue).Sum();
        }
        // Remove invalid tickets for part 2
        _ = _nearbyTickets.RemoveAll(t => t.Any(IsInvalidValue));
        return errorRate.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var possibleIdx = new Dictionary<string, List<int>>();
        foreach (var field in _fields)
        {
            possibleIdx[field.Name] = new List<int>();
        }

        for (var idx = 0; idx < _fields.Length; idx++)
        {
            var values = _nearbyTickets.Select(t => t[idx]).ToList();
            foreach (var field in _fields.Where(f => f.IsValidForAll(values)))
                possibleIdx[field.Name].Add(idx);
        }

        var knownIdx = new Dictionary<string, int>();
        for (var i = 0; i < _fields.Length; i++)
        {
            // Find the field with only one possible index
            var (name, indices) = possibleIdx.First(x => x.Value.Count == 1);
            var index = indices[0];
            _ = possibleIdx.Remove(name);
            knownIdx[name] = index;
            foreach (var other in possibleIdx)
            {
                _ = other.Value.Remove(index);
            }
        }

        return knownIdx.Where(kvp => kvp.Key.StartsWith("departure"))
            .Select(kvp => _myTicket[kvp.Value]).Product().ToString();
    }
}
