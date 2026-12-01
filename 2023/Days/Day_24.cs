using Core;
using Core.Combinatorics;

using System.Numerics;

namespace AoC_2023.Days;

public sealed partial class Day_24 : BaseDay
{
    private readonly Hail[] _input;

    public Day_24()
    {
        _input = File.ReadAllLines(InputFilePath).SelectArray(ParseLine);
    }

    public override async ValueTask<string> Solve_1()
    {
        var testX = LongInterval.FromInclusiveEnd(200000000000000, 400000000000000);       
        var testY = LongInterval.FromInclusiveEnd(200000000000000, 400000000000000);

        var collisions = 0;
        foreach (var pair in new Combinations<Hail>(_input, 2))
        {
            var point = GetXYIntersection(pair[0], pair[1]);
            if (point.HasValue)
            {
                if (testX.Contains(point.Value.X) && testY.Contains(point.Value.Y))
                    collisions++;
            }
        }
        return collisions.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        // Rock starts at R with velocity V. For every hailstone i: (p_i - R) x (v_i - V) = 0.
        // Subtracting that for hailstones i and j cancels the nonlinear R x V term:
        //   (p_i - p_j) x V - (v_i - v_j) x R = p_i x v_i - p_j x v_j
        // Each pair gives 3 linear equations in (Rx, Ry, Rz, Vx, Vy, Vz).
        // Two pairs usually suffice; add more if the first hailstones are degenerate.
        for (var pairs = 2; pairs < _input.Length; pairs++)
        {
            var a = new long[3 * pairs, 6];
            var b = new long[3 * pairs];
            for (var k = 0; k < pairs; k++)
                AddPairEquations(a, b, 3 * k, _input[0], _input[k + 1]);

            var solution = LinearSystem.Solve(a, b);
            if (solution.Status == LinearSolutionStatus.Underdetermined)
                continue;

            var r = solution.Values;
            return (r[0] + r[1] + r[2]).ToString();
        }
        throw new InvalidOperationException("No unique rock trajectory found.");
    }

    private static void AddPairEquations(long[,] a, long[] b, int row, Hail hi, Hail hj)
    {
        var dp = hi.Pos - hj.Pos;
        var dv = hi.V - hj.V;
        var rhs = checked(Cross(hi.Pos, hi.V) - Cross(hj.Pos, hj.V));

        // Coefficients of R: -[dv]x (cross-product matrix), coefficients of V: [dp]x
        SetRow(a, row, [0, dv.Z, -dv.Y], [0, -dp.Z, dp.Y]);
        SetRow(a, row + 1, [-dv.Z, 0, dv.X], [dp.Z, 0, -dp.X]);
        SetRow(a, row + 2, [dv.Y, -dv.X, 0], [-dp.Y, dp.X, 0]);
        b[row] = rhs.X;
        b[row + 1] = rhs.Y;
        b[row + 2] = rhs.Z;

        static void SetRow(long[,] a, int row, ReadOnlySpan<long> forR, ReadOnlySpan<long> forV)
        {
            for (var j = 0; j < 3; j++)
            {
                a[row, j] = forR[j];
                a[row, j + 3] = forV[j];
            }
        }
    }

    private static LongPoint3 Cross(LongPoint3 u, LongPoint3 v) => checked(new(
        u.Y * v.Z - u.Z * v.Y,
        u.Z * v.X - u.X * v.Z,
        u.X * v.Y - u.Y * v.X));

    private (double X, double Y)? GetXYIntersection(Hail a, Hail b)
    {
        BigInteger a1 = a.V.Y; //  y2-y1
        BigInteger b1 = -a.V.X; //  x1-x2
        BigInteger c1 = a1 * a.Pos.X + b1 * a.Pos.Y;


        BigInteger a2 = b.V.Y; //  y2-y1
        BigInteger b2 = -b.V.X; //  x1-x2
        BigInteger c2 = a2 * b.Pos.X + b2 * b.Pos.Y;

        var det = (long)(a1 * b2 - a2 * b1);

        if (det == 0)
        {
            return null; //Lines are parallel
        }
        else
        {
            var x = ((double)(b2 * c1 - b1 * c2)) / det;
            var y = ((double)(a1 * c2 - a2 * c1)) / det;

            var ta = (x - a.Pos.X) / a.V.X;
            var tb = (x - b.Pos.X) / b.V.X;

            return (ta >= 0 && tb >= 0) ? (x, y) : null;
        }
    }

    record Hail(LongPoint3 Pos, LongPoint3 V);

    Hail ParseLine(string line)
    {
        var n = line.ParseLongs(6);
        return new Hail(new LongPoint3(n[0], n[1], n[2]), new LongPoint3(n[3], n[4], n[5]));
    }
}