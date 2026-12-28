using System.Numerics;
using System.Runtime.Intrinsics;
using System.Text;
using Core;

namespace AoC_2015.Days;

public sealed class Day_04 : BaseDay
{
    // Multiple of Md5x8.LaneCount
    private const int ChunkSize = 1024;
    private const int ChunksPerBatch = 64;
    private const int MaxNumberDigits = 10;

    // Digests are little-endian, so the third byte holds the fifth hex digit in its upper half
    private const uint FiveZeros = 0x00f0ffff;
    private const uint SixZeros = 0x00ffffff;

    private readonly byte[] _secretKey;

    public Day_04()
    {
        _secretKey = Encoding.ASCII.GetBytes(File.ReadAllText(InputFilePath).Trim());
        ArgumentOutOfRangeException.ThrowIfGreaterThan(_secretKey.Length, Md5x8.MaxMessageLength - MaxNumberDigits);
    }

    public override async ValueTask<string> Solve_1() => FindLowestNumber(FiveZeros).ToString();

    public override async ValueTask<string> Solve_2() => FindLowestNumber(SixZeros).ToString();

    /// <summary>Finds the lowest positive number whose hash is zero in all bits of the mask, which covers the first 8 hex digits.</summary>
    private int FindLowestNumber(uint mask)
    {
        for (var start = 1; ; start += ChunkSize * ChunksPerBatch)
        {
            // Min skips the chunks without a match
            var lowest = Enumerable.Range(0, ChunksPerBatch)
                .AsParallel()
                .Select(chunk => FindInChunk(start + chunk * ChunkSize, mask))
                .Min();

            if (lowest is { } number)
                return number;
        }
    }

    private int? FindInChunk(int start, uint mask)
    {
        Span<byte> message = stackalloc byte[Md5x8.MaxMessageLength];
        _secretKey.CopyTo(message);
        Span<Vector256<uint>> block = stackalloc Vector256<uint>[Md5x8.BlockWords];

        for (var number = start; number < start + ChunkSize; number += Md5x8.LaneCount)
        {
            for (var lane = 0; lane < Md5x8.LaneCount; lane++)
            {
                (number + lane).TryFormat(message[_secretKey.Length..], out var digitCount);
                Md5x8.SetMessage(block, lane, message[..(_secretKey.Length + digitCount)]);
            }

            var firstDigits = Md5x8.Hash(block).A & Vector256.Create(mask);
            var matches = Vector256.Equals(firstDigits, Vector256<uint>.Zero).ExtractMostSignificantBits();
            if (matches != 0)
                return number + BitOperations.TrailingZeroCount(matches);
        }

        return null;
    }
}
