# Array-based grid

This is the Advent of Code repo. The shared library is in `Core/Core`, its tests in `Core/Core.Test`.

`FiniteGrid2D` is used in 41 solution files and keeps every cell in a `Dictionary<Point, T>`. Add a faster grid for completely filled grids, backed by an array, with the same method names where possible. Do `1_fix_grid_data_loss.md` first.

Measure before and after with at least two real days and report the numbers. Do not migrate old solutions unless I ask.

## Done when

- Each point has a test in `Core/Core.Test` that failed before the change and passes now.
- `dotnet test Core/Core.Test` passes in Debug and Release, and `dotnet build Advent_of_Code.slnx` works.
- Callers in the year folders still give the same answers.
