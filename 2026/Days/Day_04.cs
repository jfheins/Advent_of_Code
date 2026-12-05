using Core;

namespace AoC_2026.Days;

public sealed class Day_04 : BaseDay
{
    private const char Illegible = '?';
    private readonly string[] _barcodes;

    public Day_04()
    {
        _barcodes = File.ReadAllLines(InputFilePath);
    }

    public override async ValueTask<string> Solve_1() => _barcodes.Sum(FewestInstructions).ToString();

    public override async ValueTask<string> Solve_2() => FewestInstructions(string.Concat(_barcodes)).ToString();

    /// <summary>
    /// Fewest instructions the printer needs to reprint the barcode by repeating them.
    /// Illegible colors may be printed in any color.
    /// </summary>
    private static int FewestInstructions(string barcode)
    {
        for (var count = 1; count < barcode.Length; count++)
        {
            if (CanPrint(barcode, count))
                return count;
        }
        return barcode.Length;
    }

    /// <summary>
    /// Lays the barcode out in rows of <paramref name="count"/> - every column is printed by one instruction,
    /// so each column must be unicolor (one color plus illegible spots).
    /// </summary>
    private static bool CanPrint(ReadOnlySpan<char> barcode, int count)
    {
        for (var column = 0; column < count; column++)
        {
            if (!IsUnicolor(barcode, column, count))
                return false;
        }
        return true;
    }

    private static bool IsUnicolor(ReadOnlySpan<char> barcode, int start, int stride)
    {
        var color = Illegible;
        foreach (var c in barcode.Strided(start, stride))
        {
            if (c == Illegible || c == color)
                continue;
            if (color != Illegible)
                return false;
            color = c;
        }
        return true;
    }
}
