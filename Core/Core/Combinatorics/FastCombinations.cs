using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Core.Combinatorics;

/// <summary>
/// All subsets of size <see cref="LowerIndex"/> taken from a list (k-combinations), in lexicographic index order.
/// Each step costs O(1) amortised; with <c>foreach</c> nothing is allocated per combination.
/// </summary>
/// <remarks>
/// <para><c>foreach</c> uses a struct enumerator whose <see cref="Enumerator.Current"/> is a <see cref="ReadOnlySpan{T}"/>
/// over a reused buffer, so it does not allocate per combination. Copy it (<c>ToArray()</c>) to keep it.</para>
/// <para>LINQ goes through <see cref="IEnumerable{T}"/> and yields that same reused buffer every time, so filter or
/// project immediately; to keep combinations, copy them first (e.g. <c>.Select(c => c.ToArray())</c>).</para>
/// </remarks>
public sealed class FastCombinations<T> : IEnumerable<IReadOnlyList<T>>
{
    private readonly T[] _values;

    /// <param name="values">The items to choose from. They are copied, so later changes to the source do not matter.</param>
    /// <param name="lowerIndex">The size k of each combination.</param>
    /// <param name="type">
    /// <see cref="GenerateOption.WithoutRepetition"/>: each position is picked at most once (n choose k).
    /// <see cref="GenerateOption.WithRepetition"/>: positions may repeat, as in {A A B} (multisets, (n+k-1) choose k).
    /// </param>
    public FastCombinations(IEnumerable<T> values, int lowerIndex, GenerateOption type = GenerateOption.WithoutRepetition)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentOutOfRangeException.ThrowIfNegative(lowerIndex);

        _values = values.ToArray();
        LowerIndex = lowerIndex;
        Type = type;
        Count = type == GenerateOption.WithoutRepetition
            ? Binomial(_values.Length, lowerIndex)
            : _values.Length == 0
                ? (lowerIndex == 0 ? 1 : 0)
                : Binomial(_values.Length + lowerIndex - 1, lowerIndex);
    }

    /// <summary>Number of items to choose from (n).</summary>
    public int UpperIndex => _values.Length;

    /// <summary>Size of each combination (k).</summary>
    public int LowerIndex { get; }

    public GenerateOption Type { get; }

    /// <summary>Number of combinations that will be produced.</summary>
    public long Count { get; }

    public Enumerator GetEnumerator() => new(_values, LowerIndex, Type == GenerateOption.WithRepetition, Count == 0);

    IEnumerator<IReadOnlyList<T>> IEnumerable<IReadOnlyList<T>>.GetEnumerator()
    {
        var e = GetEnumerator();
        IReadOnlyList<T> buffer = e.Buffer;
        while (e.MoveNext())
            yield return buffer;
    }

    IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable<IReadOnlyList<T>>)this).GetEnumerator();

    private static long Binomial(int n, int k)
    {
        if (k > n)
            return 0;
        k = Math.Min(k, n - k);
        UInt128 result = 1;
        for (var i = 0; i < k; i++)
        {
            // Exact: result is C(n, i), and C(n, i) · (n − i) = C(n, i + 1) · (i + 1). Values only grow, so stop early.
            result = result * (UInt128)(n - i) / (UInt128)(i + 1);
            if (result > long.MaxValue)
                throw new OverflowException($"{n} choose {k} does not fit in a long.");
        }
        return (long)result;
    }

    /// <summary>
    /// Allocation-free (after start) enumerator. <see cref="Current"/> is only valid until the next <see cref="MoveNext"/>.
    /// </summary>
    public struct Enumerator
    {
        private readonly T[] _values;
        private readonly int[] _indices;
        private readonly T[] _current;
        private readonly bool _withRepetition;
        private bool _started;
        private bool _finished;

        internal Enumerator(T[] values, int k, bool withRepetition, bool isEmpty)
        {
            _values = values;
            _indices = new int[k];
            _current = new T[k];
            _withRepetition = withRepetition;
            _started = false;
            _finished = isEmpty;
        }

        public readonly ReadOnlySpan<T> Current => _current;

        internal readonly T[] Buffer => _current;

        public bool MoveNext()
        {
            if (_finished)
                return false;

            var k = _indices.Length;
            if (!_started)
            {
                _started = true;
                for (var j = 0; j < k; j++)
                {
                    var index = _withRepetition ? 0 : j;
                    _indices[j] = index;
                    _current[j] = _values[index];
                }
                return true;
            }

            // Fast path: in most steps only the last position moves. Its maximum is n − 1 in both modes.
            var n = _values.Length;
            var last = k - 1;
            if (last >= 0)
            {
                var lastIndex = _indices[last] + 1;
                if (lastIndex < n)
                {
                    _indices[last] = lastIndex;
                    _current[last] = _values[lastIndex];
                    return true;
                }
            }

            // Otherwise find the rightmost earlier position that can still move up.
            var i = k - 2;
            if (_withRepetition)
            {
                while (i >= 0 && _indices[i] == n - 1)
                    i--;
            }
            else
            {
                while (i >= 0 && _indices[i] == n - k + i)
                    i--;
            }

            if (i < 0)
            {
                _finished = true;
                return false;
            }

            // Bump it and reset everything to its right to the smallest valid values.
            var next = _indices[i] + 1;
            for (var j = i; j < k; j++)
            {
                var index = _withRepetition ? next : next + (j - i);
                _indices[j] = index;
                _current[j] = _values[index];
            }
            return true;
        }
    }
}
