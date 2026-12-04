using Core;

namespace AoC_2026.Days;

public sealed class Day_04 : BaseDay
{
    private readonly string[] _input;

    public Day_04()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    public override async ValueTask<string> Solve_1()
    {
        foreach (var l in _input)
            Console.WriteLine(l + " => " + GetMinInstructions(l));
        return _input.Sum(GetMinInstructions).ToString();
    }

    private int GetMinInstructions(string barcode)
    {
    outer: for (var len = 1; len <= barcode.Length; len++)
        {
            // can we do it with len program?
            var candidate = new char[len];
            Array.Fill(candidate, '?');
            for (int i = 0; i < barcode.Length; i++)
            {
                // try to set the spot in the program to fit this
                var programSpot = i % len;
                var barcodeChar = barcode[i];
                if (barcodeChar == '?' || candidate[programSpot] == barcodeChar)
                    continue;
                if (candidate[programSpot] == '?')
                    candidate[programSpot] = barcodeChar;
                else
                    continue outer;
            }
            // we can
            return len;
        }
        return barcode.Length;
    }

    public override async ValueTask<string> Solve_2()
    {
        return GetMinInstructions(string.Concat(_input)).ToString();
    }
}
