# Delete unused code

This is the Advent of Code repo. The shared library is in `Core/Core`, its tests in `Core/Core.Test`.

No solution used these when checked by name. Check again, then delete with their tests:

- `PriorityDictionary` (two members just `throw null`), `Grid2` in `Grid.cs`, `TinyList`
- In `LinqHelpers`: `Triplewise`, `StartingIndex`, `Select2D`, `ToRanges`, `GetOrEmpty`, `IndexWhereOn`
- `SetValueWraparound`, `InsertRow`, `InsertCol` in `FiniteGrid2D`

Ask me before deleting `IntCodeComputer` and `LongCodeComputer` (about 910 lines with tests): they are only useful for 2019.

Keep `Permutations` and `FastCombinations`.

## Done when

- `dotnet test Core/Core.Test` passes and `dotnet build Advent_of_Code.slnx` works.
