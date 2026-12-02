# Add tests for untested Core types

This is the Advent of Code repo. The shared library is in `Core/Core`, its tests in `Core/Core.Test`.

Nothing in `Core/Core.Test` covers: `DepthFirstSearch`, `IndexedDepthFirstSearch`, `DisjointSet`, `Interval`, `LongInterval`, `LoopDetector`, `Graph`, `AlgebraHelpers`, `ParseHelpers`, `WrappingXGrid2D`, `Cube`, `Cuboid`, `Rectangle2D`.

Test behavior and edge cases (empty, one element, negative, very large). Skip types that `3_delete_dead_code.md` removes. Report bugs found instead of adjusting tests to them.

## Done when

- `dotnet test Core/Core.Test` passes and `dotnet build Advent_of_Code.slnx` works.
