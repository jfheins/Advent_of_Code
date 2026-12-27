using System.Collections.Immutable;
using Core;
using NoAlloq;

namespace AoC_2023.Days;

public sealed class Day_12 : BaseDay
{
    private readonly string[] _input;
    private readonly Dictionary<string, long> _cache = new(100_000);

    public Day_12()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    private Spring ParseLine1(string s)
    {
        var parts = s.Split(' ');
        var map = parts[0].Prepend('.').Append('.').ToImmutableArray();
        return new Spring(map, parts[1].ParseInts());
    }

    private Spring ParseLine2(string s)
    {
        var parts = s.Split(' ');

        var springs = string.Join('?', Enumerable.Repeat(parts[0], 5));
        var groups = string.Join(' ', Enumerable.Repeat(parts[1], 5));

        var map = springs.Prepend('.').Append('.').ToImmutableArray();
        return new Spring(map, groups.ParseInts());
    }

    private record Spring(ImmutableArray<char> Map, int[] Runs)
    {
        public override string ToString()
        {
            return new string(Map.AsSpan()) + " | " + string.Join(", ", Runs);
        }

        public override int GetHashCode()
        {
            var h = new HashCode();
            foreach (var item in Map.AsSpan())
                h.Add(item);
            return h.ToHashCode();
        }

        public virtual bool Equals(Spring? other)
        {
            return other is not null
                   && Map.AsSpan().SequenceEqual(other.Map.AsSpan())
                   && Runs.SequenceEqual(other.Runs);
        }
    }

    public override async ValueTask<string> Solve_1()
    {
        var springs = _input.SelectArray(ParseLine1);
        return springs.Sum(CountCached).ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var springs = _input.SelectArray(ParseLine2);
        return springs.Sum(CountCached).ToString();
    }

    private long CountCached(Spring s)
    {
        var key = new string(s.Map.AsSpan()) + string.Join(',', s.Runs);
        if (_cache.TryGetValue(key, out var count))
            return count;
        count = CountArrangements(s);
        _cache[key] = count;
        return count;
    }

    private long CountArrangements(Spring s)
    {
        var qidx = s.Map.IndexOf('?');
        if (qidx > -1)
        {
            Span<char> map = stackalloc char[s.Map.Length];
            s.Map.AsSpan().CopyTo(map);

            map[qidx] = '.';
            var left = MakeChild(map, s.Runs);
            map[qidx] = '#';
            var right = MakeChild(map, s.Runs);

            var res = 0L;
            if (left != null)
                res += CountCached(left);
            if (right != null)
                res += CountCached(right);
            return res;
        }
        return IsValid(s) ? 1 : 0;

        static Spring? MakeChild(ReadOnlySpan<char> arr, int[] runs)
        {
            if (runs.Length == 0)
            {
                return arr.Contains('#') ? null : new Spring(['.'], runs);
            }
            if (arr.Count('#') + arr.Count('?') < runs.Sum())
                return null;

            // Can it be simplified?
            var (runLen, prefixLen) = StartRun(arr);
            if (runLen > 0)
            {
                if (runLen == runs[0])
                {
                    // Shorten
                    var newRuns = runs[1..];
                    var newMap = arr[prefixLen..];
                    return new Spring(newMap.ToImmutableArray(), newRuns);
                }
                return null;
            }
            (runLen, var suffixLen) = EndRun(arr);
            if (runLen > 0)
            {
                if (runLen == runs[^1])
                {
                    // Shorten
                    var newRuns = runs[..^1];
                    var newMap = arr[..^suffixLen];
                    return new Spring(newMap.ToImmutableArray(), newRuns);
                }
                return null;
            }
            var dotPrefix = arr.IndexOfAnyExcept('.');
            if (dotPrefix > 1)
                arr = arr.Slice(dotPrefix - 1, arr.Length - dotPrefix + 1);

            return new Spring(arr.ToImmutableArray(), runs);
        }
    }

    private static bool IsValid(Spring s)
    {
        if (s.Runs.Length == 0)
            return s.Map.AllEqual('.');

        var map = s.Map.AsSpan();
        foreach (var runLen in s.Runs)
        {
            var (len, prefix) = StartRun(map);
            if (len != runLen)
                return false;
            map = map.Slice(prefix);
        }
        return map.All(it => it == '.');
    }

    private static (int RunLen, int PrefixLen) StartRun(ReadOnlySpan<char> s)
    {
        var start = s.IndexOf('#');
        var q = s.IndexOf('?');
        if (start == -1 || (q > -1 && q < start))
            return (0, -1);
        var length = s[start..].IndexOfAny('?', '.');
        return s[start + length] == '.' ? (length, start + length) : (0, -1);
    }

    private static (int RunLen, int SuffixLen) EndRun(ReadOnlySpan<char> s)
    {
        var end = s.LastIndexOf('#');
        if (end == -1 || s.LastIndexOf('?') > end)
            return (0, -1);
        var start = s[..end].LastIndexOfAny('?', '.');
        return s[start] == '.' ? (end - start, s.Length - start - 1) : (0, -1);
    }
}
