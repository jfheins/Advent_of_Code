# Add a memoization helper

This is the Advent of Code repo. The shared library is in `Core/Core`, its tests in `Core/Core.Test`.

Several solutions keep their own cache (e.g. 2020 Day 10 and 19, 2022 Day 21). Add a small helper that caches a recursive function by its argument. Show it on one existing day.

## Done when

- Each point has a test in `Core/Core.Test` that failed before the change and passes now.
- `dotnet test Core/Core.Test` passes in Debug and Release, and `dotnet build Advent_of_Code.slnx` works.
- Callers in the year folders still give the same answers.
