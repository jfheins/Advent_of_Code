# Make easy mistakes harder

This is the Advent of Code repo. The shared library is in `Core/Core`, its tests in `Core/Core.Test`.

- `FastCombinations` reuses its buffer, so `.ToList()` gives the same combination repeatedly. Keep the fast path, but make the LINQ path safe or clearly document it.
- `TupleCombinations2/3` throw for too few items. Yield nothing instead.
- `ReadOneLong` drops the minus sign and joins all digits in the text. Rename or document it.
- `ParseInts` reads "3-5" as 3 and -5. Document it and point to `ParseNNInts`.
- `LoopDetector.Extrapolate` takes an int iteration. Support long.

## Done when

- Each point has a test in `Core/Core.Test` that failed before the change and passes now.
- `dotnet test Core/Core.Test` passes in Debug and Release, and `dotnet build Advent_of_Code.slnx` works.
- Callers in the year folders still give the same answers.
