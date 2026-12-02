# Complete intervals and add an interval set

This is the Advent of Code repo. The shared library is in `Core/Core`, its tests in `Core/Core.Test`.

- Merge `Interval` and `LongInterval` into one generic type if it stays readable.
- `Intersect` returns three nulls when there is no overlap. Decide and document what should happen to the part before or after.
- `Union` rejects intervals that only touch, like [0,2) and [2,4).
- Empty intervals: `Interval` allows them, `LongInterval` asserts against them but has `IsEmpty`. Make this consistent.
- Add a set type that keeps disjoint intervals: add, subtract, contains, total length, enumerate merged.

Intervals are used by 2022 Day 4 and 2023 Day 5, among others.

## Done when

- Each point has a test in `Core/Core.Test` that failed before the change and passes now.
- `dotnet test Core/Core.Test` passes in Debug and Release, and `dotnet build Advent_of_Code.slnx` works.
- Callers in the year folders still give the same answers.
