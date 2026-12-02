# Finish Graph or delete it

This is the Advent of Code repo. The shared library is in `Core/Core`, its tests in `Core/Core.Test`.

`Graph<TNode, TEdge>` stores nodes and edges but has no algorithms, no solution uses it, and duplicate edge values throw.

Ask me first: finish or delete? If finishing: topological sort, connected components, max clique, min cut. Prefer functions that take a neighbor callback like the search classes.

## Done when

- Each point has a test in `Core/Core.Test` that failed before the change and passes now.
- `dotnet test Core/Core.Test` passes in Debug and Release, and `dotnet build Advent_of_Code.slnx` works.
- Callers in the year folders still give the same answers.
