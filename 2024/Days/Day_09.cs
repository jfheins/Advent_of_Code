using Core;

namespace AoC_2024.Days;

public sealed partial class Day_09 : BaseDay
{
    private readonly string[] _input;

    [ColumnList]
    private readonly record struct Block(int Start, int Length)
    {
        public long SumOfPositions => Length * (2L * Start + Length - 1) / 2;
    }

    public Day_09()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    public override async ValueTask<string> Solve_1()
    {
        var line = _input[0];

        var mem = new List<int>();
        var fileId = 0;
        for (var i = 0; i < line.Length; i++)
        {
            mem.AddRange(Enumerable.Repeat(i % 2 == 0 ? fileId++ : -1, line[i] - '0'));
        }

        var lastIdx = mem.Count - 1;
        for (var i = 0; i < mem.Count; i++)
        {
            if (mem[i] == -1)
            {
                // Move
                mem[i] = mem[lastIdx];
                mem[lastIdx] = -1;
                while (mem[lastIdx] == -1)
                    lastIdx--;
            }

            if (i >= lastIdx)
            {
                break;
            }
        }

        var cs = mem.Where(it => it >= 0).Select((x, i) => (long)x * i).Sum();

        return cs.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var files = new BlockColumnList();
        var spaces = new BlockColumnList();
        var start = 0;
        foreach (var (i, digit) in _input[0].Index())
        {
            var block = new Block(start, digit - '0');
            (i % 2 == 0 ? files : spaces).Add(block);
            start += block.Length;
        }

        for (var fileId = files.Count - 1; fileId >= 0; fileId--)
        {
            var file = files[fileId];
            // Vectorized search for the first space that is long enough
            var spaceIdx = spaces.LengthSpan.IndexOfAnyInRange(file.Length, int.MaxValue);
            if (spaceIdx == -1)
                continue;
            var space = spaces[spaceIdx];
            if (space.Start > file.Start)
                continue;

            // The space that the file leaves behind is right of all remaining files, so it is never needed
            files.StartSpan[fileId] = space.Start;
            spaces[spaceIdx] = new Block(space.Start + file.Length, space.Length - file.Length);
        }

        return files.Index().Sum(f => f.Index * f.Item.SumOfPositions).ToString();
    }
}
