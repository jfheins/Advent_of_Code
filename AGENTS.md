# Agent Guide — Advent of Code (.NET)

## 1. Reuse `Core` First

Before writing any search, grid, geometry, interval, linear-algebra, combinatorics, cycle-detection, parsing, or LINQ helper for a puzzle, **read [Core/API.md](./Core/API.md)**.

`Core` already provides battle-tested implementations for:
- **Search:** `BreadthFirstSearch<TNode>`, `DijkstraSearch<TNode>`, `AStarSearch<TNode>`, `DepthFirstSearch<TNode>`, `IndexedDepthFirstSearch`, `BinarySearch<T>`
- **Graphs & sets:** `Graph` / `Graph<TNode, TEdge>`, `DisjointSet<T>`
- **2D grids & spatial indexing:** `FiniteGrid2D<TNode>`, `Grid2D.FromFile`, `Grid2<TNode>`, `GridTiler`
- **Geometry & directions:** `Direction`/`Direction8`, `PointExtensions`, `Point3`, `LongPoint3`, `Point4`, `Rectangle2D`, `Cube`, `Cuboid`, `AlgebraHelpers`, `PolygonArea`, `PickTheorem`
- **Intervals:** `Interval`, `LongInterval` (half-open `[Start, End)`)
- **Math & cycles:** `ChineseRemainderTheorem`, `LinearSystem.Solve` (exact integer Bareiss), `LinearSystem.SolveSparse` (sparse RREF, single or multi-RHS), `LoopDetector`, `Modulo`, `GreatestCommonDivisor`, `LowestCommonMulti`
- **Combinatorics:** `FastCombinations<T>` (zero-alloc `foreach`), `TupleCombinations2/3<T>`, `Permutations<T>`, `Variations<T>`
- **Parsing & LINQ:** `ParseHelpers` (`ParseInts`, `ParseLongs`, `MatchRegexGroups2/3/4`), `TupleHelpers`, `LinqHelpers`, `PriorityDictionary<TKey, TValue>`, `NonEmptyList<T>`, `TinyList<T>`, `StridedSpan<T>`, `[ColumnList]` (generated column-wise lists)

If a puzzle needs a genuinely reusable algorithm or data structure that is not in `Core`, consider adding it to `Core/Core/` with MSTest unit tests in `Core/Core.Test/` and updating [Core/API.md](./Core/API.md).

## 2. Repository Structure

- `Advent_of_Code.slnx` — solution containing all years, `Core`, `Core.Test`, and `AoC_Generators`.
- `Directory.Build.props` — shared settings (`net11.0`, `LangVersion=latest`, `ImplicitUsings=enable`, `Nullable=enable`). Note: `Core/Core/Core.csproj` overrides `ImplicitUsings` to `disable`.
- `Directory.Packages.props` — central package management (`AoCHelper`, `C5`, `morelinq`, `Google.OrTools`, `NoAlloq`, `MSTest`, etc.).
- `global.json` — pins SDK (`11.0.100`).
- `Core/Core/` — shared library; `Core/Core.Test/` — MSTest unit tests.
- `2015/` – `2026/` (2017 and 2018 do not exist) — per-year executable projects using `AoCHelper`.
- `AoC_Generators/` — Roslyn source generators (`[ColumnList]`, 2022 day 11); tested in `Core/Core.Test/`.
- `backlog/` — planned improvements and refactoring notes for `Core`.

## 3. Build, Run & Test Commands

```bash
# Run Core unit tests
dotnet test Core/Core.Test

# Run a single test class or method
dotnet test Core/Core.Test --filter "FullyQualifiedName~LinearSystemTests"

# Build the full solution
dotnet build Advent_of_Code.slnx

# Run the latest day of a year (e.g., 2026)
dotnet run --project 2026 -c Release
```

Debug builds enable `<CheckForOverflowUnderflow>true</CheckForOverflowUnderflow>` in `Core` and `2026` — useful for catching integer overflows while developing; use `-c Release` for timing/benchmarking.

## 4. Puzzle Day Conventions

- Each day lives in `<Year>/Days/Day_XX.cs` and inherits from `BaseDay` (which derives from `AoCHelper.BaseProblem`).
- Input files live at `<Year>/Inputs/Day_XX.txt` and are accessed via `InputFilePath`.
- Implement `Solve_1()` and `Solve_2()` returning `ValueTask<string>`.
- `Solve_2()` may build on the result or state of `Solve_1()` (e.g. via a field): `AoCHelper` always runs part 1 first.
- Never commit `cookie.secret` or personal session cookies.
- Follow `.editorconfig` formatting/style rules (expression bodies where concise, etc.).
