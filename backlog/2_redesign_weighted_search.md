# Better weighted search

This is the Advent of Code repo. The shared library is in `Core/Core`, its tests in `Core/Core.Test`.

Do `1_fix_searches.md` first.

- Costs are `float`: 16,777,217 becomes 16,777,216. Make the cost exact (`long`, or generic).
- Add: several start nodes, all shortest paths to a target, distances to all nodes.
- Check whether .NET's `PriorityQueue` can replace C5 in Core.

Callers: 2021 Days 15 and 23, 2023 Day 17, 2024 Days 16 and 20.

## Done when

- Each point has a test in `Core/Core.Test` that failed before the change and passes now.
- `dotnet test Core/Core.Test` passes in Debug and Release, and `dotnet build Advent_of_Code.slnx` works.
- Callers in the year folders still give the same answers.
