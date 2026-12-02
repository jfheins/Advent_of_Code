# Fix polygon area math

This is the Advent of Code repo. The shared library is in `Core/Core`, its tests in `Core/Core.Test`.

In `LinqHelpers`:

- `PickTheorem` depends on the walking direction. A 2x2 square gives (4, 8, 1) one way and (-4, 8, -7) the other way.
- `PickTheorem` adds `l.Y + r.Y` as int, which can overflow.
- `PolygonArea` halves and rounds at every edge: (0,0),(3,1),(1,4),(0,0) gives 6, correct is 5.5. It is unused. Choose a correct form (e.g. doubled area as long) or delete it.

`PickTheorem` is used by 2023 Day 18.

## Done when

- Each point has a test in `Core/Core.Test` that failed before the change and passes now.
- `dotnet test Core/Core.Test` passes in Debug and Release, and `dotnet build Advent_of_Code.slnx` works.
- Callers in the year folders still give the same answers.
