using System;
using System.Numerics;

namespace Core;

/// <summary>
/// Finds the one point where a predicate changes its value.
/// Works for every bounded integer type and over its whole range.
/// </summary>
/// <param name="predicate">Must change its value exactly once within the searched interval.</param>
public class BinarySearch<T>(Func<T, bool> predicate)
    where T : struct, IBinaryInteger<T>, IMinMaxValue<T>
{
    private static readonly T Two = T.CreateChecked(2);

    /// <summary>Finds the first match after <paramref name="start"/>, which must not match itself.</summary>
    public T FindFirst(T start = default) => SearchOpenInterval(start, true).upper;

    /// <summary>Finds the first match. <paramref name="start"/> must not match, <paramref name="end"/> must match.</summary>
    public T FindFirst(T start, T end) => SearchClosedInterval(start, end, true).upper;

    /// <summary>Finds the last match from <paramref name="start"/> on, which must match itself.</summary>
    public T FindLast(T start = default) => SearchOpenInterval(start, false).lower;

    /// <summary>Finds the last match. <paramref name="start"/> must match, <paramref name="end"/> must not match.</summary>
    public T FindLast(T start, T end) => SearchClosedInterval(start, end, false).lower;

    private (T lower, T upper) SearchOpenInterval(T start, bool searchValue)
    {
        EnsureStartIsBeforeChange(start, searchValue);

        var lower = start;
        var stepsize = T.One;
        while (lower < T.MaxValue)
        {
            var upper = AddCapped(lower, stepsize);
            if (predicate(upper) == searchValue)
                return NarrowDown(lower, upper, searchValue);

            lower = upper;
            stepsize = AddCapped(stepsize, stepsize);
        }

        throw new InvalidOperationException($"The predicate never becomes {searchValue} after {start}.");
    }

    private (T lower, T upper) SearchClosedInterval(T start, T end, bool searchValue)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(end, start);
        EnsureStartIsBeforeChange(start, searchValue);
        if (predicate(end) != searchValue)
            throw new ArgumentOutOfRangeException(nameof(end), end, $"The predicate must be {searchValue} at the end.");

        return NarrowDown(start, end, searchValue);
    }

    private void EnsureStartIsBeforeChange(T start, bool searchValue)
    {
        if (predicate(start) == searchValue)
            throw new ArgumentOutOfRangeException(nameof(start), start, $"The predicate must be {!searchValue} at the start.");
    }

    // Invariant: the predicate is !searchValue at lower and searchValue at upper.
    private (T lower, T upper) NarrowDown(T lower, T upper, bool searchValue)
    {
        while (lower + T.One < upper)
        {
            var middle = MiddleOf(lower, upper);
            if (predicate(middle) == searchValue)
                upper = middle;
            else
                lower = middle;
        }
        return (lower, upper);
    }

    private static T AddCapped(T value, T amount)
        => value > T.MaxValue - amount ? T.MaxValue : value + amount;

    // The difference may overflow if the signs differ, the sum may overflow if they are the same.
    private static T MiddleOf(T lower, T upper)
        => T.IsNegative(lower) != T.IsNegative(upper)
            ? (lower + upper) / Two
            : lower + (upper - lower) / Two;
}
