using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using System.Text;
using Core;

namespace AoC_2016.Days;

public sealed class Day_14 : BaseDay
{
    private const int KeyCount = 64;
    private const int Window = 1000;
    // Multiple of Md5x8.LaneCount
    private const int ChunkSize = 512;
    private const int ChunksPerBatch = 16;
    private const int MaxIndexDigits = 10;
    private const byte NoTriple = 0xff;

    private readonly byte[] _salt;

    public Day_14()
    {
        _salt = Encoding.ASCII.GetBytes(File.ReadAllText(InputFilePath).Trim());
        ArgumentOutOfRangeException.ThrowIfGreaterThan(_salt.Length, Md5x8.MaxMessageLength - MaxIndexDigits);
    }

    public override async ValueTask<string> Solve_1() => FindLastKey(extraHashings: 0).ToString();

    public override async ValueTask<string> Solve_2() => FindLastKey(extraHashings: 2016).ToString();

    private int FindLastKey(int extraHashings)
    {
        // Per index: the digit of the first triple, and one bit for every digit that occurs five times in a row
        var triples = Array.Empty<byte>();
        var quints = Array.Empty<ushort>();

        while (true)
        {
            var firstChunk = triples.Length / ChunkSize;
            var chunkCount = firstChunk + ChunksPerBatch;
            Array.Resize(ref triples, chunkCount * ChunkSize);
            Array.Resize(ref quints, chunkCount * ChunkSize);

            // Every index is written by exactly one chunk, so no locking is needed
            Parallel.For(firstChunk, chunkCount, chunk =>
            {
                var start = chunk * ChunkSize;
                ScanHashes(start, extraHashings, triples.AsSpan(start, ChunkSize), quints.AsSpan(start, ChunkSize));
            });

            var keys = FindKeysDescending(triples, quints);
            if (keys.Count >= KeyCount)
                return keys[^KeyCount];
        }
    }

    /// <summary>
    /// Walks backwards and remembers the closest quintuple of each digit.
    /// Skips the last indices, because the hashes that could confirm them are not all known yet.
    /// </summary>
    private static List<int> FindKeysDescending(byte[] triples, ushort[] quints)
    {
        var keys = new List<int>();
        Span<int> nextQuint = stackalloc int[16];
        nextQuint.Fill(int.MaxValue);

        for (var i = triples.Length - 1; i >= 0; i--)
        {
            var isDecidable = i + Window < triples.Length;
            if (isDecidable && triples[i] != NoTriple && nextQuint[triples[i]] - i <= Window)
                keys.Add(i);

            // Only now, because a hash cannot confirm itself
            for (int digits = quints[i]; digits != 0; digits &= digits - 1)
                nextQuint[BitOperations.TrailingZeroCount(digits)] = i;
        }

        return keys;
    }

    private void ScanHashes(int start, int extraHashings, Span<byte> triples, Span<ushort> quints)
    {
        triples.Fill(NoTriple);

        Span<byte> message = stackalloc byte[Md5x8.MaxMessageLength];
        _salt.CopyTo(message);
        Span<Vector256<uint>> block = stackalloc Vector256<uint>[Md5x8.BlockWords];

        for (var offset = 0; offset < triples.Length; offset += Md5x8.LaneCount)
        {
            for (var lane = 0; lane < Md5x8.LaneCount; lane++)
            {
                (start + offset + lane).TryFormat(message[_salt.Length..], out var digitCount);
                Md5x8.SetMessage(block, lane, message[..(_salt.Length + digitCount)]);
            }

            var digests = Md5x8.Hash(block);
            for (var i = 0; i < extraHashings; i++)
            {
                Md5x8.SetHexMessages(block, digests);
                digests = Md5x8.Hash(block);
            }

            for (var lanes = FindLanesWithTriple(digests); lanes != 0; lanes &= lanes - 1)
            {
                var lane = BitOperations.TrailingZeroCount(lanes);
                (triples[offset + lane], quints[offset + lane]) = FindRuns(digests[lane]);
            }
        }
    }

    /// <summary>Returns a bitmask of the lanes whose hash has the same hex digit three times in a row.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static uint FindLanesWithTriple(Md5Digests digests)
    {
        var a = ReverseBytes(digests.A);
        var b = ReverseBytes(digests.B);
        var c = ReverseBytes(digests.C);
        var d = ReverseBytes(digests.D);

        var pairsA = FindZeroDigits(a ^ ((a << 4) | (b >>> 28)));
        var pairsB = FindZeroDigits(b ^ ((b << 4) | (c >>> 28)));
        var pairsC = FindZeroDigits(c ^ ((c << 4) | (d >>> 28)));
        // The very last digit has no successor
        var pairsD = FindZeroDigits(d ^ (d << 4)) & Vector256.Create(~1u);

        var triples = (pairsA & ((pairsA << 4) | (pairsB >>> 28)))
                    | (pairsB & ((pairsB << 4) | (pairsC >>> 28)))
                    | (pairsC & ((pairsC << 4) | (pairsD >>> 28)))
                    | (pairsD & (pairsD << 4));

        return Vector256.GreaterThan(triples, Vector256<uint>.Zero).ExtractMostSignificantBits();
    }

    /// <summary>Sets the lowest bit of every hex digit that is zero.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Vector256<uint> FindZeroDigits(Vector256<uint> x)
    {
        x |= x >>> 2;
        x |= x >>> 1;
        return ~x & Vector256.Create(0x11111111u);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Vector256<uint> ReverseBytes(Vector256<uint> x)
    {
        var mask = Vector256.Create(0x00ff00ffu);
        x = ((x & mask) << 8) | ((x >>> 8) & mask);
        return (x << 16) | (x >>> 16);
    }

    /// <summary>Same bit trick as <see cref="FindLanesWithTriple"/>, but for a single hash that has a triple.</summary>
    private static (byte triple, ushort quints) FindRuns(UInt128 hash)
    {
        var differences = hash ^ (hash << 4);
        differences |= differences >> 2;
        differences |= differences >> 1;
        var everyDigit = UInt128.MaxValue / 15;
        var pairs = ~differences & everyDigit & ~UInt128.One;

        var triples = pairs & (pairs << 4);
        var firstTriple = (int)UInt128.Log2(triples);

        var quintDigits = 0;
        for (var quints = triples & (triples << 8); quints != 0; quints &= quints - 1)
            quintDigits |= 1 << DigitAt(hash, (int)UInt128.TrailingZeroCount(quints));

        return ((byte)DigitAt(hash, firstTriple), (ushort)quintDigits);
    }

    private static int DigitAt(UInt128 hash, int shift) => (int)(hash >> shift & 0xf);
}
