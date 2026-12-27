using Core;

namespace AoC_2023.Days;

public sealed class Day_08 : BaseDay
{
    private readonly string _instructions;
    private readonly Dictionary<string, (string left, string right)> _nodes;

    public Day_08()
    {
        var input = File.ReadAllLines(InputFilePath);
        _instructions = input[0];
        _nodes = input[2..].ToDictionary(line => line[..3], line => (line[7..10], line[12..15]));
    }

    public override async ValueTask<string> Solve_1()
    {
        var currentNode = "AAA";
        var steps = 0;
        while (currentNode != "ZZZ")
        {
            var instr = _instructions[steps.Modulo(_instructions.Length)];
            currentNode = instr == 'L' ? _nodes[currentNode].left : _nodes[currentNode].right;
            steps++;
        }

        return steps.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var loops = new Dictionary<string, (int start, long len)>();
        var loopCount = 0;

        var currentNodes = _nodes.Keys.Where(n => n.EndsWith('A')).ToList();
        var steps = 0;
        while (true)
        {
            var instr = _instructions[steps.Modulo(_instructions.Length)];

            for (var i = 0; i < currentNodes.Count; i++)
            {
                var n = _nodes[currentNodes[i]];
                currentNodes[i] = instr == 'L' ? n.left : n.right;
            }
            steps++;

            foreach (var n in currentNodes)
            {
                if (n.EndsWith('Z'))
                {
                    if (loops.TryGetValue(n, out var l))
                    {
                        if (l.len == 0)
                        {
                            loops[n] = l with { len = steps - l.start };
                            loopCount++;
                        }
                    }
                    else
                    {
                        loops.Add(n, (steps, 0));
                    }
                }
            }
            if (loopCount == currentNodes.Count)
                break;
        }

        var maxStart = loops.Values.Max(t => t.start);
        var tuples = loops.Values.SelectList(it => (it.len, remain: it.len - ((maxStart - it.start) % it.len)));
        // All loop lengths are multiples of the instruction length
        var coprimes = tuples.Select((x, i) => i == 0 ? x.len : x.len / _instructions.Length).ToArray();
        var remain = tuples.SelectArray(x => x.remain);

        var remainder = ChineseRemainderTheorem.Solve(coprimes, remain);
        return (maxStart + remainder).ToString();
    }
}
