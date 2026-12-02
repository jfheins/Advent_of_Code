# Fix AStar, Dijkstra, DFS and BFS

This is the Advent of Code repo. The shared library is in `Core/Core`, its tests in `Core/Core.Test`.

Keep the current public shape where possible. A redesign is a separate prompt (`2_redesign_weighted_search.md`).

- `IndexedDepthFirstSearch` does not mark its start as visited, so paths can return to it. Used by 2023 Day 23.
- `DepthFirstSearch.FindFirst` and `IndexedDepthFirstSearch.FindFirst` find all paths first. They should stop at the first hit, also on endless graphs.
- `AStarSearch` never reopens a finished node. With an inconsistent but admissible heuristic it can miss the shortest path. Example: S-A 1, S-B 3, A-B 1, B-G 3, h(A)=4, all other h=0: result 6, best is 5.

## Done when

- Each point has a test in `Core/Core.Test` that failed before the change and passes now.
- `dotnet test Core/Core.Test` passes in Debug and Release, and `dotnet build Advent_of_Code.slnx` works.
- Callers in the year folders still give the same answers.
