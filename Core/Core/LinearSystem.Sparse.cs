using System;
using System.Collections.Generic;
using System.Linq;

namespace Core;

/// <summary>
/// Result of <see cref="LinearSystem.SolveSparse{TVar}"/>.
/// Even when <see cref="Status"/> is <see cref="LinearSolutionStatus.Underdetermined"/>,
/// <see cref="Determined"/> contains every variable whose value is uniquely fixed by the equations.
/// </summary>
public sealed record SparseLinearSolution<TVar>(
    LinearSolutionStatus Status,
    int Rank,
    IReadOnlyDictionary<TVar, double> Determined) where TVar : notnull;

public static partial class LinearSystem
{
    /// <summary>
    /// Solves a sparse linear system via Gauss–Jordan elimination to Reduced Row Echelon Form (RREF).
    /// Unlike the dense <see cref="Solve(long[,], long[])"/> overloads, this scales to large sparse systems
    /// and still extracts every uniquely-determined variable when the overall system is underdetermined.
    /// </summary>
    /// <exception cref="ArgumentException">There are no unknowns with non-zero coefficients.</exception>
    public static SparseLinearSolution<TVar> SolveSparse<TVar>(
        IEnumerable<(IReadOnlyDictionary<TVar, double> Coefficients, double Rhs)> equations,
        double epsilon = 1e-9) where TVar : notnull
    {
        ArgumentNullException.ThrowIfNull(equations);

        var allVars = new HashSet<TVar>();
        var pivots = new Dictionary<TVar, (Dictionary<TVar, double> Coeffs, double Rhs)>();
        var pivotOrder = new List<TVar>();

        foreach (var (coefficients, initialRhs) in equations)
        {
            var row = new Dictionary<TVar, double>();
            foreach (var (variable, coeff) in coefficients)
            {
                if (Math.Abs(coeff) < epsilon)
                    continue;
                row[variable] = coeff;
                allVars.Add(variable);
            }

            var rhs = initialRhs;

            while (TryFindPivot(row, pivots, out var hit))
            {
                var factor = row[hit];
                row.Remove(hit);
                SubtractScaledSparse(row, ref rhs, pivots[hit], factor, epsilon);
            }

            if (row.Count == 0)
            {
                if (Math.Abs(rhs) >= epsilon)
                    return new(LinearSolutionStatus.Inconsistent, pivots.Count, new Dictionary<TVar, double>());
                continue;
            }

            var pivotVar = SelectPivot(row);
            var scale = row[pivotVar];
            row.Remove(pivotVar);
            foreach (var key in row.Keys.ToList())
                row[key] /= scale;

            pivots[pivotVar] = (row, rhs / scale);
            pivotOrder.Add(pivotVar);
        }

        if (allVars.Count == 0)
            throw new ArgumentException("The system needs at least one unknown.", nameof(equations));

        // Back-substitute into earlier pivots so only free variables remain on any RHS.
        for (var i = pivotOrder.Count - 1; i >= 0; i--)
        {
            var pivotVar = pivotOrder[i];
            var pivotEq = pivots[pivotVar];

            for (var j = i - 1; j >= 0; j--)
            {
                var earlierVar = pivotOrder[j];
                var earlierEq = pivots[earlierVar];
                if (!earlierEq.Coeffs.Remove(pivotVar, out var factor))
                    continue;

                var rhs = earlierEq.Rhs;
                SubtractScaledSparse(earlierEq.Coeffs, ref rhs, pivotEq, factor, epsilon);
                pivots[earlierVar] = (earlierEq.Coeffs, rhs);
            }
        }

        var determined = new Dictionary<TVar, double>();
        var allIntegers = true;
        foreach (var (variable, (coeffs, rhs)) in pivots)
        {
            if (coeffs.Count != 0)
                continue;

            var value = Math.Abs(rhs - Math.Round(rhs)) < epsilon ? Math.Round(rhs) : rhs;
            if (value != Math.Round(value))
                allIntegers = false;
            determined[variable] = value;
        }

        var status = pivots.Count < allVars.Count
            ? LinearSolutionStatus.Underdetermined
            : allIntegers
                ? LinearSolutionStatus.Unique
                : LinearSolutionStatus.UniqueNonInteger;

        return new(status, pivots.Count, determined);
    }

    private static bool TryFindPivot<TVar>(
        Dictionary<TVar, double> row,
        Dictionary<TVar, (Dictionary<TVar, double> Coeffs, double Rhs)> pivots,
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

    private static void SubtractScaledSparse<TVar>(
        Dictionary<TVar, double> row,
        ref double rhs,
        (Dictionary<TVar, double> Coeffs, double Rhs) pivotEq,
        double factor,
        double epsilon) where TVar : notnull
    {
        foreach (var (variable, coeff) in pivotEq.Coeffs)
        {
            var updated = row.GetValueOrDefault(variable) - factor * coeff;
            if (Math.Abs(updated) < epsilon)
                row.Remove(variable);
            else
                row[variable] = updated;
        }

        rhs -= factor * pivotEq.Rhs;
    }
}
