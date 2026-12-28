using System;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

namespace Core;

/// <summary>
/// Computes the MD5 of eight short messages at once, one per 32-bit lane.
/// Vector256 also pays off on Arm64: .NET falls back to two interleaved Vector128 halves,
/// which hides the latency of MD5's long dependency chain.
/// </summary>
public static class Md5x8
{
    public const int LaneCount = 8;

    /// <summary>Number of vectors in a message block.</summary>
    public const int BlockWords = 16;

    /// <summary>Longest message that fits into a single block together with its padding.</summary>
    public const int MaxMessageLength = 55;

    private const int BlockBytes = 64;
    private const int HexDigestLength = 32;

    private static ReadOnlySpan<uint> SineTable =>
    [
        0xd76aa478, 0xe8c7b756, 0x242070db, 0xc1bdceee,
        0xf57c0faf, 0x4787c62a, 0xa8304613, 0xfd469501,
        0x698098d8, 0x8b44f7af, 0xffff5bb1, 0x895cd7be,
        0x6b901122, 0xfd987193, 0xa679438e, 0x49b40821,
        0xf61e2562, 0xc040b340, 0x265e5a51, 0xe9b6c7aa,
        0xd62f105d, 0x02441453, 0xd8a1e681, 0xe7d3fbc8,
        0x21e1cde6, 0xc33707d6, 0xf4d50d87, 0x455a14ed,
        0xa9e3e905, 0xfcefa3f8, 0x676f02d9, 0x8d2a4c8a,
        0xfffa3942, 0x8771f681, 0x6d9d6122, 0xfde5380c,
        0xa4beea44, 0x4bdecfa9, 0xf6bb4b60, 0xbebfbc70,
        0x289b7ec6, 0xeaa127fa, 0xd4ef3085, 0x04881d05,
        0xd9d4d039, 0xe6db99e5, 0x1fa27cf8, 0xc4ac5665,
        0xf4292244, 0x432aff97, 0xab9423a7, 0xfc93a039,
        0x655b59c3, 0x8f0ccc92, 0xffeff47d, 0x85845dd1,
        0x6fa87e4f, 0xfe2ce6e0, 0xa3014314, 0x4e0811a1,
        0xf7537e82, 0xbd3af235, 0x2ad7d2bb, 0xeb86d391,
    ];

    /// <summary>Writes the padded message into one lane of the block and leaves the other lanes alone.</summary>
    public static void SetMessage(Span<Vector256<uint>> block, int lane, ReadOnlySpan<byte> message)
    {
        ArgumentOutOfRangeException.ThrowIfNotEqual(block.Length, BlockWords);
        ArgumentOutOfRangeException.ThrowIfNegative(lane);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(lane, LaneCount);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(message.Length, MaxMessageLength);

        Span<byte> padded = stackalloc byte[BlockBytes];
        padded.Clear();
        message.CopyTo(padded);
        padded[message.Length] = 0x80;
        padded[BlockBytes - 8] = (byte)(message.Length * 8 & 0xff);
        padded[BlockBytes - 7] = (byte)(message.Length * 8 >> 8);

        var target = MemoryMarshal.Cast<Vector256<uint>, uint>(block);
        for (var i = 0; i < BlockWords; i++)
            target[i * LaneCount + lane] = BinaryPrimitives.ReadUInt32LittleEndian(padded[(i * 4)..]);
    }

    /// <summary>
    /// Overwrites the whole block: the lowercase hex string of every digest becomes the message of its lane,
    /// so that it can be hashed again.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static void SetHexMessages(Span<Vector256<uint>> block, Md5Digests digests)
    {
        ArgumentOutOfRangeException.ThrowIfNotEqual(block.Length, BlockWords);

        block.Clear();
        (block[0], block[1]) = (ToHex(digests.A), ToHex(digests.A >>> 16));
        (block[2], block[3]) = (ToHex(digests.B), ToHex(digests.B >>> 16));
        (block[4], block[5]) = (ToHex(digests.C), ToHex(digests.C >>> 16));
        (block[6], block[7]) = (ToHex(digests.D), ToHex(digests.D >>> 16));
        block[8] = Vector256.Create(0x80u);
        block[14] = Vector256.Create(HexDigestLength * 8u);
    }

    /// <summary>Hashes the eight messages of the block, see <see cref="SetMessage"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static Md5Digests Hash(ReadOnlySpan<Vector256<uint>> block)
    {
        ArgumentOutOfRangeException.ThrowIfNotEqual(block.Length, BlockWords);

        var k = SineTable;
        var a0 = Vector256.Create(0x67452301u);
        var b0 = Vector256.Create(0xefcdab89u);
        var c0 = Vector256.Create(0x98badcfeu);
        var d0 = Vector256.Create(0x10325476u);
        var (a, b, c, d) = (a0, b0, c0, d0);

        for (var i = 0; i < 16; i += 4)
        {
            a = Step(Vector256.ConditionalSelect(b, c, d), a, b, block[i], k[i], 7);
            d = Step(Vector256.ConditionalSelect(a, b, c), d, a, block[i + 1], k[i + 1], 12);
            c = Step(Vector256.ConditionalSelect(d, a, b), c, d, block[i + 2], k[i + 2], 17);
            b = Step(Vector256.ConditionalSelect(c, d, a), b, c, block[i + 3], k[i + 3], 22);
        }

        for (var i = 16; i < 32; i += 4)
        {
            a = Step(Vector256.ConditionalSelect(d, b, c), a, b, block[(5 * i + 1) & 15], k[i], 5);
            d = Step(Vector256.ConditionalSelect(c, a, b), d, a, block[(5 * i + 6) & 15], k[i + 1], 9);
            c = Step(Vector256.ConditionalSelect(b, d, a), c, d, block[(5 * i + 11) & 15], k[i + 2], 14);
            b = Step(Vector256.ConditionalSelect(a, c, d), b, c, block[(5 * i) & 15], k[i + 3], 20);
        }

        for (var i = 32; i < 48; i += 4)
        {
            a = Step(b ^ c ^ d, a, b, block[(3 * i + 5) & 15], k[i], 4);
            d = Step(a ^ b ^ c, d, a, block[(3 * i + 8) & 15], k[i + 1], 11);
            c = Step(d ^ a ^ b, c, d, block[(3 * i + 11) & 15], k[i + 2], 16);
            b = Step(c ^ d ^ a, b, c, block[(3 * i + 14) & 15], k[i + 3], 23);
        }

        for (var i = 48; i < 64; i += 4)
        {
            a = Step(c ^ (b | ~d), a, b, block[(7 * i) & 15], k[i], 6);
            d = Step(b ^ (a | ~c), d, a, block[(7 * i + 7) & 15], k[i + 1], 10);
            c = Step(a ^ (d | ~b), c, d, block[(7 * i + 14) & 15], k[i + 2], 15);
            b = Step(d ^ (c | ~a), b, c, block[(7 * i + 5) & 15], k[i + 3], 21);
        }

        return new Md5Digests(a + a0, b + b0, c + c0, d + d0);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Vector256<uint> Step(Vector256<uint> mix, Vector256<uint> a, Vector256<uint> b,
        Vector256<uint> word, uint constant, int shift)
    {
        var sum = a + mix + (word + Vector256.Create(constant));
        return b + ((sum << shift) | (sum >>> (32 - shift)));
    }

    /// <summary>Turns the lower two bytes of every lane into four hex characters.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Vector256<uint> ToHex(Vector256<uint> x)
    {
        // One hex digit per byte. The high one comes first, in the lower byte
        x = (x & Vector256.Create(0xffu)) | ((x & Vector256.Create(0xff00u)) << 8);
        var digits = ((x >>> 4) | (x << 8)) & Vector256.Create(0x0f0f0f0fu);

        // Adding 6 carries into bit 4 for a to f only, and those are 39 characters further than '9' + 1
        var isLetter = ((digits + Vector256.Create(0x06060606u)) >>> 4) & Vector256.Create(0x01010101u);
        return digits + Vector256.Create(0x30303030u) + isLetter * ('a' - '9' - 1);
    }
}

/// <summary>Eight MD5 digests. Each vector holds one little-endian state word of all of them.</summary>
public readonly record struct Md5Digests(Vector256<uint> A, Vector256<uint> B, Vector256<uint> C, Vector256<uint> D)
{
    /// <summary>The digest of one lane. Its most significant hex digit is the first one of the usual hex string.</summary>
    public UInt128 this[int lane] => new(
        (ulong)BinaryPrimitives.ReverseEndianness(A[lane]) << 32 | BinaryPrimitives.ReverseEndianness(B[lane]),
        (ulong)BinaryPrimitives.ReverseEndianness(C[lane]) << 32 | BinaryPrimitives.ReverseEndianness(D[lane]));
}
