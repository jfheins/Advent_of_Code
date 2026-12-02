# Fix wrong results in small helpers

This is the Advent of Code repo. The shared library is in `Core/Core`, its tests in `Core/Core.Test`.

These give wrong results or hang. Write a failing test for each, then fix it.

- `NonEmptyList.IndexOf` returns 0 for a missing item, so `Remove(missing)` deletes the first item. It must return -1.
- `LinqHelpers.Modulo` (int and long) adds in a loop, so `(-10_000_000_000_000L).Modulo(3)` hangs. Use constant time arithmetic.
- `LinqHelpers.LowestCommonMulti` multiplies before dividing and overflows, e.g. for 6e9 and 9e9 (correct: 18e9). Divide first.
- `LinqHelpers.GreatestCommonDivisor(4, -6)` returns -2. It should be 2.
- `foreach (var i in 5..5)` runs once. It must not run. Check descending ranges still work.
- `Runs` on an empty sequence yields `(-1, default)`. It must yield nothing. Check both `Chunks` overloads too: the generic one yields an empty chunk.
- `DirectionExtensions.TurnClockwise(Direction.Left, -1)` returns an invalid value. Support negative counts in both turn methods.
- `LongPoint3.FromVector128` always throws. Use a 256-bit vector or delete the two unused vector methods.

## Done when

- Each point has a test in `Core/Core.Test` that failed before the change and passes now.
- `dotnet test Core/Core.Test` passes in Debug and Release, and `dotnet build Advent_of_Code.slnx` works.
- Callers in the year folders still give the same answers.
