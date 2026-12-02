# Housekeeping

This is the Advent of Code repo. The shared library is in `Core/Core`, its tests in `Core/Core.Test`.

- Check if `Core/AoC_Core.sln` is still needed next to `Advent_of_Code.slnx`.
- Merge the four copies of `MatchRegexGroupsN` setup code if it stays readable.
- `BreadthFirstSearch` runs in parallel by default, so which path it returns can vary. Consider making sequential the default, after timing the callers.
- Check which `LinqHelpers` methods .NET now offers itself (e.g. `CountBy`).

## Done when

- `dotnet test Core/Core.Test` passes and `dotnet build Advent_of_Code.slnx` works.
