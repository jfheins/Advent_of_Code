# Fix FiniteGrid2D and WrappingXGrid2D

This is the Advent of Code repo. The shared library is in `Core/Core`, its tests in `Core/Core.Test`.

- `InsertEmptyRows` and `InsertEmptyCols` move cells one by one and overwrite cells not moved yet. A full 1x3 grid loses a cell (verified for rows). Used by 2023 Day 11.
- `Equals` checks only the keys of one side: `a.Equals(b)` can be true while `b.Equals(a)` throws.
- `GetValueWraparound`, `GetTupleWraparound` and `SetValueWraparound` ignore `Bounds.Location` and break if the grid does not start at (0,0).
- `WrappingXGrid2D.Wrap` fails for negative x.
- `Remove((pos, value))` ignores the value, unlike `Contains((pos, value))`.

## Done when

- Each point has a test in `Core/Core.Test` that failed before the change and passes now.
- `dotnet test Core/Core.Test` passes in Debug and Release, and `dotnet build Advent_of_Code.slnx` works.
- Callers in the year folders still give the same answers.
