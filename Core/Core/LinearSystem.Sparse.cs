using System;
using System.Collections.Generic;
using System.Linq;

namespace Core;

/// <summary>
/// Result of <see cref="LinearSystem.SolveSparse{TVar}(IEnumerable{(System.Collections.Generic.IEnumerable{(TVar, double)}, double)}, double)"/>.
/// Even when <see cref="Status"/> is <see cref="LinearSolutionStatus.Underdetermined"/>,
/// <see cref="Determined"/> contains every variable whose value is uniquely fixed by the equations.
/// Values within epsilon of an integer are snapped to it.
/// </summary>
public sealed record SparseLinearSolution<TVar>(
    LinearSolutionStatus Status,
    int Rank,
    IReadOnlyDictionary<TVar, double> Determined) where TVar : notnull
{
    public bool IsUniqueInteger => Status == LinearSolutionStatus.Unique;
}

public static partial class LinearSystem
{
    /// <summary>
    /// Solves a sparse linear system via Gauss–Jordan elimination to Reduced Row Echelon Form (RREF).
    /// Unlike the dense <see cref="Solve(long[,], long[])"/> overloads, this scales to large sparse systems
    /// and still extracts every uniquely-determined variable when the overall system is underdetermined.
    /// Repeated variables within one equation are summed. <paramref name="epsilon"/> is an absolute tolerance
    /// for treating coefficients and residuals as zero.
    /// </summary>
    /// <exception cref="ArgumentException">There are no unknowns with non-zero coefficients.</exception>
    public static SparseLinearSolution<TVar> SolveSparse<TVar>(
        IEnumerable<(IEnumerable<(TVar Variable, double Coefficient)> Terms, double Rhs)> equations,
        double epsilon = 1e-9) where TVar : notnull
    {
        ArgumentNullException.ThrowIfNull(equations);
        return SolveSparse(equations.Select(e => (e.Terms, new[] { e.Rhs })), epsilon)[0];
    }

    /// <summary>
    /// Solves A·X = B for several right-hand sides at once, sharing a single elimination of A.
    /// Every equation must have the same number of right-hand side values.
    /// </summary>
    /// <returns>One solution per right-hand side column; <see cref="SparseLinearSolution{TVar}.Rank"/> is shared.</returns>
    /// <exception cref="ArgumentException">
    /// There are no unknowns with non-zero coefficients, or the right-hand sides differ in length or are empty.
    /// </exception>
    /// <inheritdoc cref="SolveSparse{TVar}(IEnumerable{ValueTuple{IEnumerable{ValueTuple{TVar, double}}, double}}, double)"/>
    public static SparseLinearSolution<TVar>[] SolveSparse<TVar>(
        IEnumerable<(IEnumerable<(TVar Variable, double Coefficient)> Terms, double[] Rhs)> equations,
        double epsilon = 1e-9) where TVar : notnull
    {
        ArgumentNullException.ThrowIfNull(equations);

        var allVars = new HashSet<TVar>();
        var pivots = new Dictionary<TVar, (Dictionary<TVar, double> Coeffs, double[] Rhs)>();
        var pivotOrder = new List<TVar>();
        var inconsistent = Array.Empty<bool>();

        foreach (var (terms, initialRhs) in equations)
        {
            if (inconsistent.Length == 0)
            {
                if (initialRhs.Length == 0)
                    throw new ArgumentException("Each equation needs at least one right-hand side value.", nameof(equations));
                inconsistent = new bool[initialRhs.Length];
            }
            else if (initialRhs.Length != inconsistent.Length)
            {
                throw new ArgumentException(
                    $"Expected {inconsistent.Length} right-hand side values, got {initialRhs.Length}.", nameof(equations));
            }

            var row = new Dictionary<TVar, double>();
            foreach (var (variable, coeff) in terms)
                row[variable] = row.GetValueOrDefault(variable) + coeff;
            foreach (var (variable, coeff) in row)
            {
                if (Math.Abs(coeff) < epsilon)
                    row.Remove(variable);
                else
                    allVars.Add(variable);
            }

            var rhs = (double[])initialRhs.Clone();
            EliminatePivots(row, rhs, pivots, epsilon);

            if (row.Count == 0)
            {
                for (var k = 0; k < rhs.Length; k++)
                    inconsistent[k] |= Math.Abs(rhs[k]) >= epsilon;
                continue;
            }

            var pivotVar = SelectPivot(row);
            row.Remove(pivotVar, out var scale);
            foreach (var key in row.Keys)
                row[key] /= scale;
            for (var k = 0; k < rhs.Length; k++)
                rhs[k] /= scale;

            pivots[pivotVar] = (row, rhs);
            pivotOrder.Add(pivotVar);
        }

        if (allVars.Count == 0)
            throw new ArgumentException("The system needs at least one unknown.", nameof(equations));

        // A pivot row only references variables that were not pivots when it was created, i.e. later pivots
        // or free variables. Finalising rows from the last pivot backwards therefore leaves only free variables.
        for (var i = pivotOrder.Count - 1; i >= 0; i--)
        {
            var (coeffs, rhs) = pivots[pivotOrder[i]];
            EliminatePivots(coeffs, rhs, pivots, epsilon);
        }

        var result = new SparseLinearSolution<TVar>[inconsistent.Length];
        for (var k = 0; k < result.Length; k++)
        {
            result[k] = inconsistent[k]
                ? new(LinearSolutionStatus.Inconsistent, pivots.Count, new Dictionary<TVar, double>())
                : CollectDetermined(pivots, k, allVars.Count, epsilon);
        }

        return result;
    }

    private static SparseLinearSolution<TVar> CollectDetermined<TVar>(
        Dictionary<TVar, (Dictionary<TVar, double> Coeffs, double[] Rhs)> pivots,
        int column,
        int unknowns,
        double epsilon) where TVar : notnull
    {
        var determined = new Dictionary<TVar, double>();
        var allIntegers = true;
        foreach (var (variable, (coeffs, rhs)) in pivots)
        {
            if (coeffs.Count != 0)
                continue;

            var value = rhs[column];
            var rounded = Math.Round(value);
            if (Math.Abs(value - rounded) < epsilon)
                value = rounded;
            else
                allIntegers = false;
            determined[variable] = value;
        }

        var status = pivots.Count < unknowns
            ? LinearSolutionStatus.Underdetermined
            : allIntegers
                ? LinearSolutionStatus.Unique
                : LinearSolutionStatus.UniqueNonInteger;

        return new(status, pivots.Count, determined);
    }

    /// <summary>Substitutes pivot rows into <paramref name="row"/> until it references no pivot variable.</summary>
    private static void EliminatePivots<TVar>(
        Dictionary<TVar, double> row,
        double[] rhs,
        Dictionary<TVar, (Dictionary<TVar, double> Coeffs, double[] Rhs)> pivots,
        double epsilon) where TVar : notnull
    {
        while (TryFindPivot(row, pivots, out var hit))
        {
            row.Remove(hit, out var factor);
            var (pivotCoeffs, pivotRhs) = pivots[hit];
            foreach (var (variable, coeff) in pivotCoeffs)
            {
                var updated = row.GetValueOrDefault(variable) - factor * coeff;
                if (Math.Abs(updated) < epsilon)
                    row.Remove(variable);
                else
                    row[variable] = updated;
            }

            for (var k = 0; k < rhs.Length; k++)
                rhs[k] -= factor * pivotRhs[k];
        }
    }

    private static bool TryFindPivot<TVar>(
        Dictionary<TVar, double> row,
        Dictionary<TVar, (Dictionary<TVar, double> Coeffs, double[] Rhs)> pivots,
        out TVar hit) where TVar : notnull
    {
        foreach (var variable in row.Keys)
        {
            if (pivots.ContainsKey(variable))
            {
                hit = variable;
                return true;
            }
        }

        hit = default!;
        return false;
    }

    private static TVar SelectPivot<TVar>(Dictionary<TVar, double> row) where TVar : notnull
    {
        var bestVar = default(TVar)!;
        var bestAbs = -1.0;
        foreach (var (variable, coeff) in row)
        {
            var abs = Math.Abs(coeff);
            if (abs > bestAbs)
            {
                bestAbs = abs;
                bestVar = variable;
            }
        }

        return bestVar;
    }
}
