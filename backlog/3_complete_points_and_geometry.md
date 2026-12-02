# Complete points and shapes

This is the Advent of Code repo. The shared library is in `Core/Core`, its tests in `Core/Core.Test`.

- `Point3`, `LongPoint3`, `Point4`: add plain neighbors (6 or 8), not only diagonal ones. Consider one generic type for the first two.
- Add a `long` 2D point.
- `Cube.Split` loses cells for odd sizes (8 of 27 remain for size 3). Throw or split unevenly.
- `Cuboid`: add contains and subtract.
- The direction-to-size table exists in both `Direction.cs` and `PointExtensions.cs`. Keep one.

## Done when

- Each point has a test in `Core/Core.Test` that failed before the change and passes now.
- `dotnet test Core/Core.Test` passes in Debug and Release, and `dotnet build Advent_of_Code.slnx` works.
- Callers in the year folders still give the same answers.
