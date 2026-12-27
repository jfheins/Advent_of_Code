using System;
using System.Buffers;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Core;

public enum LinearSolutionStatus
{
    /// <summary>Exactly one solution, and every component is an integer.</summary>
    Unique,

    /// <summary>Exactly one solution, but at least one component is a proper fraction.</summary>
    UniqueNonInteger,

    /// <summary>No solution exists.</summary>
    Inconsistent,

    /// <summary>Infinitely many solutions (rank is lower than the number of unknowns).</summary>
    Underdetermined,
}

/// <summary>
/// Result of <see cref="LinearSystem.Solve(BigInteger[,], BigInteger[])"/>.
/// For unique solutions, x[i] = Numerators[i] / Denominator in lowest terms with a positive denominator.
/// </summary>
public sealed record LinearSolution(
    LinearSolutionStatus Status,
    int Rank,
    BigInteger[] Numerators,
    BigInteger Denominator)
{
    public bool IsUniqueInteger => Status == LinearSolutionStatus.Unique;

    /// <summary>The integer solution. Only available when <see cref="Status"/> is <see cref="LinearSolutionStatus.Unique"/>.</summary>
    public BigInteger[] Values => IsUniqueInteger
        ? Numerators
        : throw new InvalidOperationException($"The system has no unique integer solution (status: {Status}).");
}

/// <summary>
/// Exact solver for A·x = b with integer coefficients of any size.
/// Uses fraction-free Bareiss Gauss–Jordan elimination: every division is exact, so no rational type is needed.
/// Intermediate values are minors of [A | b], which lets us pick the smallest integer type that cannot overflow:
/// long, Int128, or BigInteger.
/// </summary>
public static partial class LinearSystem
{
    /// <summary>
    /// Solves A·x = b exactly. Rows of <paramref name="a"/> are equations, columns are unknowns.
    /// Any shape is allowed: square, overdetermined (redundant equations must be consistent) or underdetermined.
    /// The inputs are not modified.
    /// </summary>
    /// <returns>
    /// <see cref="LinearSolutionStatus.Unique"/> with integer <see cref="LinearSolution.Values"/>;
    /// <see cref="LinearSolutionStatus.UniqueNonInteger"/> when the unique solution is fractional (never rounded);
    /// otherwise <see cref="LinearSolutionStatus.Inconsistent"/> or <see cref="LinearSolutionStatus.Underdetermined"/>.
    /// </returns>
    /// <exception cref="ArgumentException">There are no unknowns, or <paramref name="b"/> does not have one value per row.</exception>
    public static LinearSolution Solve(long[,] a, long[] b) => Dispatch(a, b);

    /// <inheritdoc cref="Solve(long[,], long[])"/>
    public static LinearSolution Solve(BigInteger[,] a, BigInteger[] b) => Dispatch(a, b);

    private static LinearSolution Dispatch<TIn>(TIn[,] a, TIn[] b) where TIn : IBinaryInteger<TIn>
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);
        var rows = a.GetLength(0);
        var unknowns = a.GetLength(1);
        if (unknowns == 0)
            throw new ArgumentException("The system needs at least one unknown.", nameof(a));
        if (b.Length != rows)
            throw new ArgumentException($"Expected {rows} right-hand side values, got {b.Length}.", nameof(b));

        // Each intermediate entry is a minor of [A | b], bounded by Hadamard's bound H.
        // A single update computes p·x − q·y before dividing, so it needs room for 2·H².
        var log2H = HadamardLog2(a, b);
        var bitsNeeded = 2 * log2H + 1 + 2; // +2 bits safety margin for double rounding

        if (bitsNeeded < 63)
            return Eliminate<TIn, long>(a, b);
        if (bitsNeeded < 127)
            return Eliminate<TIn, Int128>(a, b);
        return Eliminate<TIn, BigInteger>(a, b);
    }

    /// <summary>log2 of the Hadamard bound: Σ log2(max(1, ‖row‖)).</summary>
    private static double HadamardLog2<TIn>(TIn[,] a, TIn[] b) where TIn : IBinaryInteger<TIn>
    {
        var rows = a.GetLength(0);
        var cols = a.GetLength(1);
        var sum = 0.0;
        for (var i = 0; i < rows; i++)
        {
            var squares = Square(b[i]);
            for (var j = 0; j < cols; j++)
                squares += Square(a[i, j]);
            if (squares > 1)
                sum += 0.5 * Math.Log2(squares);
        }
        return sum; // becomes +∞ for absurdly large inputs, which selects BigInteger

        static double Square(TIn x)
        {
            var d = double.CreateSaturating(x);
            return d * d;
        }
    }

    private static LinearSolution Eliminate<TIn, T>(TIn[,] a, TIn[] b)
        where TIn : IBinaryInteger<TIn>
        where T : IBinaryInteger<T>
    {
        var rows = a.GetLength(0);
        var unknowns = a.GetLength(1);
        var stride = unknowns + 1;
        var length = rows * stride;

        // Pooled so repeated solves do not allocate the matrix. Values fit (checked by the caller).
        var buffer = ArrayPool<T>.Shared.Rent(length);
        try
        {
            var m = buffer.AsSpan(0, length);
            for (var i = 0; i < rows; i++)
            {
                var row = m.Slice(i * stride, stride);
                for (var j = 0; j < unknowns; j++)
                    row[j] = T.CreateTruncating(a[i, j]);
                row[unknowns] = T.CreateTruncating(b[i]);
            }
            return EliminateInPlace(m, rows, unknowns);
        }
        finally
        {
            ArrayPool<T>.Shared.Return(buffer, RuntimeHelpers.IsReferenceOrContainsReferences<T>());
        }
    }

    /// <summary>
    /// Fraction-free Gauss–Jordan on the augmented matrix m (rows × (unknowns + 1), row-major).
    /// Invariant: after each pivot step, every pivot row has the latest pivot on its diagonal,
    /// so at the end each pivot row reads d·x_i = c_i with the same d.
    /// </summary>
    private static LinearSolution EliminateInPlace<T>(Span<T> m, int rows, int unknowns)
        where T : IBinaryInteger<T>
    {
        var stride = unknowns + 1;
        var previousPivot = T.One;
        var rank = 0;

        for (var col = 0; col < unknowns && rank < rows; col++)
        {
            // Find a row with a non-zero entry in this column.
            var pivotRow = -1;
            for (var i = rank; i < rows; i++)
            {
                if (!T.IsZero(m[i * stride + col]))
                {
                    pivotRow = i;
                    break;
                }
            }
            if (pivotRow < 0)
                continue; // free column

            if (pivotRow != rank)
                SwapRows(m, pivotRow, rank, stride);

            var pivotRowSpan = m.Slice(rank * stride, stride);
            var pivot = pivotRowSpan[col];

            for (var i = 0; i < rows; i++)
            {
                if (i == rank)
                    continue;
                var row = m.Slice(i * stride, stride);
                var factor = row[col];
                // Columns left of col are either 0 or a diagonal that equals previousPivot by the invariant,
                // so only the columns right of col need updating.
                for (var j = col + 1; j < stride; j++)
                {
                    var numerator = pivot * row[j] - factor * pivotRowSpan[j];
                    Debug.Assert(T.IsZero(numerator % previousPivot), "Bareiss division must be exact");
                    row[j] = numerator / previousPivot;
                }
                row[col] = T.Zero;
            }

            previousPivot = pivot;
            rank++;
        }

        // Rows from rank on have all-zero coefficients; a non-zero right-hand side means no solution.
        for (var i = rank; i < rows; i++)
        {
            if (!T.IsZero(m[i * stride + unknowns]))
                return new LinearSolution(LinearSolutionStatus.Inconsistent, rank, [], BigInteger.Zero);
        }

        if (rank < unknowns)
            return new LinearSolution(LinearSolutionStatus.Underdetermined, rank, [], BigInteger.Zero);

        // Full rank: pivot columns are 0..unknowns-1 in order, each row reads d·x_i = c_i.
        var denominator = BigInteger.CreateTruncating(previousPivot);
        var numerators = new BigInteger[unknowns];
        var gcd = denominator;
        for (var i = 0; i < unknowns; i++)
        {
            numerators[i] = BigInteger.CreateTruncating(m[i * stride + unknowns]);
            gcd = BigInteger.GreatestCommonDivisor(gcd, numerators[i]);
        }

        if (denominator.Sign < 0)
            gcd = -gcd;
        if (!gcd.IsOne)
        {
            denominator /= gcd;
            for (var i = 0; i < numerators.Length; i++)
                numerators[i] /= gcd;
        }

        var status = denominator.IsOne ? LinearSolutionStatus.Unique : LinearSolutionStatus.UniqueNonInteger;
        return new LinearSolution(status, rank, numerators, denominator);
    }

    private static void SwapRows<T>(Span<T> m, int r1, int r2, int stride)
    {
        var a = m.Slice(r1 * stride, stride);
        var b = m.Slice(r2 * stride, stride);
        for (var j = 0; j < stride; j++)
            (a[j], b[j]) = (b[j], a[j]);
    }
}
