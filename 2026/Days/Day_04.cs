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
        Span<char> printerMemory = barcode.Length <= 128 ? stackalloc char[barcode.Length] : new char[barcode.Length];
        for (var count = 1; count < barcode.Length; count++)
        {
            if (CanPrint(barcode, printerMemory[..count]))
                return count;
        }
        return barcode.Length;
    }

    private static bool CanPrint(ReadOnlySpan<char> barcode, Span<char> instructions)
    {
        instructions.Fill(Illegible);
        for (var i = 0; i < barcode.Length; i++)
        {
            var barcodeColor = barcode[i];
            if (barcodeColor == Illegible)
                continue; // program may have any color

            ref var instruction = ref instructions[i % instructions.Length];
            if (instruction == Illegible)
                instruction = barcodeColor;
            else if (instruction != barcodeColor) // one instruction would hit 2 different colors
                return false;
        }
        return true;
    }
}
