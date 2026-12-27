namespace AoC_2019.Days;

public sealed class Day_08 : BaseDay
{
    private const int ImgWidth = 25;
    private const int ImgHeight = 6;
    private readonly List<char[]> _layers;

    public Day_08()
    {
        _layers = File.ReadAllText(InputFilePath).Trim().Chunk(ImgWidth * ImgHeight).ToList();
    }

    public override async ValueTask<string> Solve_1()
    {
        var minLayer = _layers.MinBy(layer => layer.Count(pixel => pixel == '0'))!;
        var checksum = minLayer.Count(p => p == '1') * minLayer.Count(p => p == '2');
        return checksum.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        // 0 is black, 1 is white and 2 is transparent
        var combined = _layers.Aggregate((front, back) => front.Zip(back, (f, b) => f == '2' ? b : f).ToArray());
        var rows = combined.Select(pixel => pixel == '1' ? '█' : ' ')
            .Chunk(ImgWidth)
            .Select(row => new string(row));
        return Environment.NewLine + string.Join(Environment.NewLine, rows);
    }
}
