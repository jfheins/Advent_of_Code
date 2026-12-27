using Core;

namespace AoC_2025.Days;

public sealed class Day_12 : BaseDay
{
    private readonly IReadOnlyDictionary<int, Shape> _shapes;
    private readonly IReadOnlyList<TreeRegion> _regions;

    public Day_12()
    {
        var input = File.ReadAllLines(InputFilePath);
        var parts = input.SplitBy("");
        _shapes = parts.SkipLast(1).Select(ParseShape).ToDictionary(s => s.Id);
        _regions = parts.Last().Select(ParseRegion).ToArray();
    }

    private static Shape ParseShape(ArraySegment<string> arg)
    {
        var id = arg[0].ParseInts(1).First();
        var grid = new FiniteGrid2D<char>(arg[1..]);
        return new Shape(id, grid);
    }

    private static TreeRegion ParseRegion(string arg)
    {
        var x = arg.ParseInts();
        var width = x[0];
        var height = x[1];
        var presents = x.Skip(2).ToArray();
        return new TreeRegion(new Rectangle2D(0, 0, width, height), presents);
    }

    private record Shape(int Id, FiniteGrid2D<char> Outline);

    private record TreeRegion(Rectangle2D Size, int[] Presents);

    public override async ValueTask<string> Solve_1()
    {
        return _regions.Count(QuickCheck).ToString();
    }

    public override async ValueTask<string> Solve_2() => "just click";

    private bool QuickCheck(TreeRegion region)
    {
        var totalShapeArea = region.Presents
            .Select((count, shapeId) => count * CountFilledCells(_shapes[shapeId].Outline))
            .Sum();
        var regionArea = region.Size.Width * region.Size.Height;
        return totalShapeArea <= regionArea;

        int CountFilledCells(FiniteGrid2D<char> shape)
            => shape.Count(t => t.value != '.');
    }
}
