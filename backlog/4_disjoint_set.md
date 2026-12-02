# Improve DisjointSet

This is the Advent of Code repo. The shared library is in `Core/Core`, its tests in `Core/Core.Test`.

Add set size lookup and union by size. Replace the recursion in `FindSetRoot` with a loop. Fix the comment that says it returns null for unknown items: it asserts in Debug and throws. Callers must not change.

## Done when

- Each point has a test in `Core/Core.Test` that failed before the change and passes now.
- `dotnet test Core/Core.Test` passes in Debug and Release, and `dotnet build Advent_of_Code.slnx` works.
- Callers in the year folders still give the same answers.
