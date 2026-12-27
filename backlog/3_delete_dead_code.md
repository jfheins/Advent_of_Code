# Delete unused code

This is the Advent of Code repo. The shared library is in `Core/Core`, its tests in `Core/Core.Test`.

No solution used these when checked by name. Check again, then delete with their tests:

- `PriorityDictionary` (two members just `throw null`), `Grid2` in `Grid.cs`, `TinyList`
- In `LinqHelpers`: `StartingIndex`, `Select2D`, `ToRanges`, `GetOrEmpty`, `IndexWhereOn`
- `InsertRow`, `InsertCol` in `FiniteGrid2D`

Keep `IntCodeComputer`, `LongCodeComputer` and `Triplewise`: 2019 uses them.

Keep `Permutations` and `FastCombinations`.

## Done when

- `dotnet test Core/Core.Test` passes and `dotnet build Advent_of_Code.slnx` works.
