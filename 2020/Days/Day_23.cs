using Core;

namespace AoC_2020.Days;

public sealed class Day_23 : BaseDay
{
    private readonly List<int> _input;

    public Day_23()
    {
        _input = File.ReadAllText(InputFilePath).Select(c => c - '0').ToList();
    }

    public override async ValueTask<string> Solve_1()
    {
        var numbers = _input.ToList();
        var minmax = numbers.MinMax()!.Value;

        for (var i = 0; i < 100; i++)
        {
            var curr = numbers[0];
            var picked = numbers.Skip(1).Take(3).ToList();
            numbers.RemoveRange(1, 3);

            var destidx = -1;
            var needle = curr;
            while (destidx == -1)
            {
                needle = needle == 1 ? minmax.max : needle - 1;
                destidx = numbers.FindIndex(x => x == needle);
            }
            numbers.InsertRange(destidx + 1, picked);
            var first = numbers[0];
            numbers.RemoveAt(0);
            numbers.Add(first);
        }

        var oneidx = numbers.FindIndex(x => x == 1);
        var final = string.Concat(numbers.Skip(oneidx + 1).Concat(numbers.Take(oneidx)).Select(i => i.ToString()));

        return final;
    }

    public override async ValueTask<string> Solve_2()
    {
        const int cupCount = 1_000_000;
        var successorOf = new int[cupCount];

        var cups = _input.Concat(Enumerable.Range(10, cupCount - _input.Count + 1)).Select(x => x - 1);
        foreach (var (cup, successor) in cups.PairwiseWithOverlap())
        {
            successorOf[cup] = successor;
        }
        successorOf[cupCount - 1] = _input[0] - 1;

        int[] GetNextThree(int cup)
        {
            var res = new int[3];
            for (var i = 0; i < res.Length; i++)
            {
                cup = res[i] = successorOf[cup] % cupCount;
            }
            return res;
        }

        var currentCup = _input[0] - 1;
        for (var i = 0; i < 10_000_000; i++)
        {
            var picked = GetNextThree(currentCup);
            // remove them from linked list
            successorOf[currentCup] = successorOf[picked[^1]];

            var dest = (currentCup - 1 + cupCount) % cupCount;
            while (Array.IndexOf(picked, dest) > -1)
                dest = (dest + cupCount - 1) % cupCount;

            successorOf[picked[^1]] = successorOf[dest];
            successorOf[dest] = picked[0];

            currentCup = successorOf[currentCup];
        }

        var next = GetNextThree(0);
        var final = (next[0] + 1L) * (next[1] + 1L);

        return final.ToString();
    }
}
