# Move the Chinese Remainder Theorem to Core

This is the Advent of Code repo. The shared library is in `Core/Core`, its tests in `Core/Core.Test`.

`ChineseRemainderTheorem` lives in `2020/Days/Day_13.cs`. 2023 Day 8 also uses a `ChineseRemainderTheorem`: find out where it gets it from.

Put one tested version into Core with `long` or `BigInteger` input, also support moduli that share a factor, and switch both years to it. Add modular inverse and modular power if not available.

## Done when

- Each point has a test in `Core/Core.Test` that failed before the change and passes now.
- `dotnet test Core/Core.Test` passes in Debug and Release, and `dotnet build Advent_of_Code.slnx` works.
- Callers in the year folders still give the same answers.
