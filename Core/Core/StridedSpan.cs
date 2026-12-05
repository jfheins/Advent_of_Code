using System;

namespace Core;

/// <summary>
/// Every <c>stride</c>-th element of a span, beginning at <c>start</c>. Allocation-free, usable with foreach.
/// </summary>
public readonly ref struct StridedSpan<T>
{
    private readonly ReadOnlySpan<T> _source;
    private readonly int _start;
    private readonly int _stride;

    public StridedSpan(ReadOnlySpan<T> source, int start, int stride)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(start);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(stride);
        _source = source;
        _start = start;
        _stride = stride;
    }

    public Enumerator GetEnumerator() => new(_source, _start, _stride);

    public ref struct Enumerator
    {
        private readonly ReadOnlySpan<T> _source;
        private readonly int _stride;
        private int _index;

        internal Enumerator(ReadOnlySpan<T> source, int start, int stride)
        {
            _source = source;
            _stride = stride;
            _index = start - stride;
        }

        public bool MoveNext()
        {
            _index += _stride;
            return (uint)_index < (uint)_source.Length;
        }

        public readonly ref readonly T Current => ref _source[_index];
    }
}

public static class StridedSpanExtensions
{
    /// <summary>Yields source[start], source[start + stride], source[start + 2*stride], ...</summary>
    public static StridedSpan<T> Strided<T>(this ReadOnlySpan<T> source, int start, int stride) =>
        new(source, start, stride);

    public static StridedSpan<T> Strided<T>(this Span<T> source, int start, int stride) =>
        new(source, start, stride);
}
