using System.Runtime.Intrinsics;
using Core;

namespace AoC_2019.Days;

public sealed class Day_12 : BaseDay
{
    private readonly Point3[] _moons;

    public Day_12()
    {
        _moons = File.ReadAllLines(InputFilePath).SelectArray(s => Point3.FromArray(s.ParseInts(3)));
    }

    public override async ValueTask<string> Solve_1()
    {
        var problems = CreateProblems();
        foreach (var problem in problems)
        {
            for (var i = 0; i < 1000; i++)
                problem.Step();
        }

        var potentialEnergy = Vector128<int>.Zero;
        var kineticEnergy = Vector128<int>.Zero;
        foreach (var problem in problems)
        {
            potentialEnergy += Vector128.Abs(problem.Positions);
            kineticEnergy += Vector128.Abs(problem.Velocities);
        }

        return Vector128.Dot(potentialEnergy, kineticEnergy).ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        return CreateProblems().Select(p => (long)p.FindPeriod()).LowestCommonMulti().ToString();
    }

    // The axes are independent of each other
    private Problem1D[] CreateProblems() =>
    [
        new(Vector128.Create(_moons.SelectArray(m => m.X))),
        new(Vector128.Create(_moons.SelectArray(m => m.Y))),
        new(Vector128.Create(_moons.SelectArray(m => m.Z)))
    ];

    /// <summary>The movement of all four moons along a single axis.</summary>
    private sealed class Problem1D(Vector128<int> positions)
    {
        public Vector128<int> Positions { get; private set; } = positions;
        public Vector128<int> Velocities { get; private set; }

        /// <summary>
        /// Every state has exactly one predecessor, so the first state to repeat is the initial one.
        /// </summary>
        public int FindPeriod()
        {
            var referencePos = Positions;
            var referenceVel = Velocities;
            var stepCount = 0;
            do
            {
                stepCount++;
                Step();
            } while (Positions != referencePos || Velocities != referenceVel);

            return stepCount;
        }

        public void Step()
        {
            // Comparisons yield -1 where they are true
            var shifted1 = Vector128.Shuffle(Positions, Vector128.Create(3, 0, 1, 2));
            var shifted2 = Vector128.Shuffle(Positions, Vector128.Create(2, 3, 0, 1));
            var shifted3 = Vector128.Shuffle(Positions, Vector128.Create(1, 2, 3, 0));

            Velocities += Vector128.GreaterThan(Positions, shifted1)
                          + Vector128.GreaterThan(Positions, shifted2)
                          + Vector128.GreaterThan(Positions, shifted3)
                          - Vector128.LessThan(Positions, shifted1)
                          - Vector128.LessThan(Positions, shifted2)
                          - Vector128.LessThan(Positions, shifted3);
            Positions += Velocities;
        }
    }
}
