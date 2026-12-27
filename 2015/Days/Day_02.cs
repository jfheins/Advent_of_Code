using Core;

namespace AoC_2015.Days;

public sealed class Day_02 : BaseDay
{
    private readonly List<int[]> _input;

    public Day_02()
    {
        _input = File.ReadAllLines(InputFilePath).Select(line => line.ParseNNInts(3)).ToList();
    }

    private static IEnumerable<int> ShiftLeft(int[] source)
        => source.Skip(1).Append(source[0]);

    private static IEnumerable<int> FaceAreas(int[] s)
        => s.Zip(ShiftLeft(s)).Select(t => t.First * t.Second);

    private static IEnumerable<int> FacePerimeters(int[] s)
        => s.Zip(ShiftLeft(s)).Select(t => 2 * (t.First + t.Second));

    private static int CalculateArea(int[] s) => 2 * FaceAreas(s).Sum();
    private static int SmallestFace(int[] s) => FaceAreas(s).Min();

    private static long Volume(int[] s) => s.Product();

    public override async ValueTask<string> Solve_1()
    {
        return _input.Sum(gift => CalculateArea(gift) + SmallestFace(gift)).ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        return _input.Sum(gift => FacePerimeters(gift).Min() + Volume(gift)).ToString();
    }
}
