# Extend the Chinese Remainder Theorem in Core

This is the Advent of Code repo. The shared library is in `Core/Core`, its tests in `Core/Core.Test`.

`ChineseRemainderTheorem` is in Core with `Solve` and `ModInverse`, and used by 2019 Day 22, 2020 Day 13 and 2023 Day 8.

Still missing: support moduli that share a factor (2023 Day 8 divides by its shared factor, the instruction length, by hand), and modular power if .NET's own is not enough.

## Done when

- Each point has a test in `Core/Core.Test` that failed before the change and passes now.
- `dotnet test Core/Core.Test` passes in Debug and Release, and `dotnet build Advent_of_Code.slnx` works.
- Callers in the year folders still give the same answers.
