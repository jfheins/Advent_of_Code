# Core Library API Overview

All types live in namespace `Core` unless noted otherwise (`Core.Combinatorics` for combinatorics types).
Source lives in [Core/](./Core/) and tests in [Core.Test/](./Core.Test/).

> **Note:** `Core` targets `net11.0` with `<ImplicitUsings>disable</ImplicitUsings>` and `<Nullable>enable</Nullable>`.

## Contents

1. [Search & Pathfinding](#1-search--pathfinding)
2. [Graphs & Disjoint Sets](#2-graphs--disjoint-sets)
3. [2D Grids & Spatial Indexing](#3-2d-grids--spatial-indexing)
4. [Directions, Points & Geometry](#4-directions-points--geometry)
5. [Intervals](#5-intervals)
6. [Math, Linear Algebra & Cycle Detection](#6-math-linear-algebra--cycle-detection)
7. [Combinatorics](#7-combinatorics)
8. [Parsing & Regex](#8-parsing--regex)
9. [LINQ, Collections & Spans](#9-linq-collections--spans)

---

## 1. Search & Pathfinding

### `IPath<out TNode>` (`IPath.cs`)
Common path result interface:
- `TNode Target { get; }`
- `int Length { get; }` (number of edges; `Steps.Length - 1`)
- `TNode[] Steps { get; }` (from initial node to `Target`)

### `BreadthFirstSearch<TNode>` (`BreadthFirstSearch.cs`)
Unweighted shortest-path and reachability search (`where TNode : notnull`).
- **Constructor:** `BreadthFirstSearch(IEqualityComparer<TNode>? comparer, Func<TNode, IEnumerable<TNode>> expander)`
- **Methods:**
  - `IPath<TNode>? FindFirst(TNode initialNode, Func<TNode, bool> targetPredicate, ProgressReporterCallback? progressReporter = null, int maxDepth = int.MaxValue)`
  - `IPath<TNode>? FindFirst(TNode initialNode, Func<NodeWithPredecessor, bool> targetPredicate, ...)`
  - `IList<IPath<TNode>> FindAll(TNode initialNode, Func<TNode, bool> targetPredicate, ProgressReporterCallback? progressReporter = null, int minResults = int.MaxValue, int maxDepth = int.MaxValue)`
  - `IList<IPath<TNode>> FindAll2(TNode initialNode, Func<NodeWithPredecessor, bool> targetPredicate, ...)` — predicate receives `NodeWithPredecessor` (`Item`, `Predecessor`, `Distance`, `GetHistory()`).
  - `IList<IPath<TNode>> FindLeafs(TNode initialNode, ProgressReporterCallback? progressReporter = null, int minResults = int.MaxValue)` — paths to nodes with no successors outside already-visited levels.
  - `IReadOnlyList<TNode> FindReachable(TNode initialNode, ProgressReporterCallback? progressReporter = null, int maxDepth = int.MaxValue)` — all reachable nodes in BFS order (no predecessor allocation).

### `DijkstraSearch<TNode>` (`Dijkstra.cs`)
Weighted shortest-path search with `float` edge costs (`where TNode : notnull`).
- **Constructor:** `DijkstraSearch(IEqualityComparer<TNode>? comparer, Func<TNode, IEnumerable<(TNode node, float cost)>> expander)`
- **Methods:**
  - `DijkstraPath? FindFirst(TNode initialNode, Func<TNode, bool> targetPredicate, ProgressReporterCallback? progressReporter = null)`
  - `IList<DijkstraPath> FindAll(TNode initialNode, Func<TNode, bool> targetPredicate, ProgressReporterCallback? progressReporter = null, int minResults = int.MaxValue)`
- **Result (`DijkstraPath : IPath<TNode>`):** adds `float Cost`.

### `AStarSearch<TNode>` (`AStar.cs`)
Heuristic-guided weighted shortest-path search with `float` costs (`where TNode : notnull`).
- **Constructor:** `AStarSearch(IEqualityComparer<TNode>? comparer, Func<TNode, IEnumerable<(TNode node, float edgeCost)>> expander)`
- **Methods:**
  - `AStarPath? FindFirst(TNode initialNode, Func<TNode, bool> targetPredicate, Func<TNode, float> heuristic, ProgressReporterCallback? progressReporter = null, float maxCost = float.PositiveInfinity)`
  - `IList<AStarPath> FindAll(TNode initialNode, Func<TNode, bool> targetPredicate, Func<TNode, float> heuristic, ProgressReporterCallback? progressReporter = null, int minResults = int.MaxValue, float maxCost = float.PositiveInfinity)`
- **Result (`AStarPath : IPath<TNode>`):** adds `float Cost`. Heuristic must be admissible (never overestimate).

### `DepthFirstSearch<TNode>` (`DepthFirstSearch.cs`)
All-simple-paths DFS tracking per-path `ImmutableHashSet<TNode> Visited` (`where TNode : notnull`).
- **Constructor:** `DepthFirstSearch(IEqualityComparer<TNode>? comparer, Func<TNode, IEnumerable<TNode>> expander)`
- **Methods:** `FindFirst`, `FindAll`, `FindAll2(initialNode, Func<DfsNode, bool>)` where `DfsNode` exposes `Item`, `Predecessor`, `Visited`, `GetHistory()`.

### `IndexedDepthFirstSearch` (`IndexedDepthFirstSearch.cs`)
Compact `byte`-indexed DFS using `BitArray` for per-path visited tracking.
- **Constructor:** `IndexedDepthFirstSearch(int elemCount, Func<byte, IEnumerable<byte>> expander)`
- **Methods:** `FindFirst`, `FindAll`, `FindAll2(byte initialNode, Func<DfsNode, bool>)`.

### `BinarySearch<T>` (`BinarySearch.cs`)
Finds the single transition point of a monotonic predicate over any bounded integer type (`where T : struct, IBinaryInteger<T>, IMinMaxValue<T>`, e.g. `int`, `long`, `Int128`). Supports both bounded and open-ended (exponential galloping + binary search) intervals without overflow.
- **Constructor:** `BinarySearch(Func<T, bool> predicate)`
- **Methods:**
  - `T FindFirst(T start = default)` — first `true` after `start` (precondition: `predicate(start) == false`).
  - `T FindFirst(T start, T end)` — first `true` in `[start, end]` (`predicate(start) == false`, `predicate(end) == true`).
  - `T FindLast(T start = default)` — last `true` from `start` onward (`predicate(start) == true`).
  - `T FindLast(T start, T end)` — last `true` in `[start, end]` (`predicate(start) == true`, `predicate(end) == false`).

---

## 2. Graphs & Disjoint Sets

### `Graph` / `Graph<TNode, TEdge>` (`Graph.cs`)
Directed graph with indexed nodes and edges (`where TNode : notnull where TEdge : notnull`).
- **Factories:**
  - `Graph.FromEdges<TNode, TEdge>(IEnumerable<TEdge> edges, Func<TEdge, (TNode, TNode)> linker)`
  - `Graph.FromNodeCloud<TNode, TEdge>(IEnumerable<TNode> nodes)`
- **Properties on `Graph<TNode, TEdge>`:** `Nodes` (`IReadOnlyDictionary<TNode, GraphNode<...>>`), `Edges` (`IReadOnlyDictionary<TEdge, GraphEdge<...>>`), `NodeComparer`.
- **`GraphNode<TNode, TEdge>`:** `Value`, `IncomingEdges`, `OutgoingEdges`, `Neighbors` (both incoming sources and outgoing destinations).
- **`GraphEdge<TNode, TEdge>`:** `Value`, `Source`, `Destination`.

### `DisjointSet<T>` (`DisjointSet.cs`)
Union-Find with path compression (`where T : notnull`).
- **Constructor:** `DisjointSet(int capacity = 0)`
- **Properties:** `DisjointSetCount`, `TotalItemCount`
- **Methods:**
  - `void Add(T item)`
  - `void Union(T a, T b)` (both items must already be added)
  - `void AddConnection(T a, T b)` (adds both items if needed, then unions them)
  - `T FindSetRoot(T item)`
  - `bool AreInSameSet(T a, T b)`
  - `IReadOnlyCollection<IReadOnlyList<T>> GetAllConnectedSets()`

---

## 3. 2D Grids & Spatial Indexing

### `FiniteGrid2D<TNode>` (`FiniteGrid2D.cs`)
Dictionary-backed (`Dictionary<Point, TNode>`) 2D grid with `System.Drawing.Rectangle Bounds` (`where TNode : notnull`). Supports sparse cells and arbitrary (including negative) coordinates.
- **File factories (`Grid2D` in `Grid2D.cs`):**
  - `Grid2D.FromFile(string filePath)` -> `FiniteGrid2D<char>`
  - `Grid2D.FromFile(string filePath, Range lines, Range columns)`
  - `Grid2D.FromArray(string[] content, Range lines, Range columns)`
- **Constructors:**
  - `(int width, int height)` (empty), `(int width, int height, TNode value)`, `(int width, int height, Func<int, int, TNode>)`, `(int width, int height, Func<Point, TNode>)`, `(Size, Func<Point, TNode>)`, `(Rectangle bounds)`, `(Rectangle bounds, Func<Point, TNode>)`
  - `(IEnumerable<IEnumerable<TNode>> data)` (from rows, e.g. `string[]` for `char`)
  - `(FiniteGrid2D<TNode> source)` (shallow copy), `(FiniteGrid2D<TNode> source, int inflation, TNode fillValue)` (padded copy)
- **Bounds & dimensions:** `Bounds`, `Width`, `Height`, `Size`, `TopLeft`, `BottomRight` (inclusive), `Count`, `Keys`
- **Indexing & lookup:**
  - `this[int x, int y]` / `this[Point pos]` — getting throws if missing; setting ignores bounds.
  - `GetValueOrDefault(Point pos, TNode defaultValue)`
  - `Contains(Point pos)` — checks `Bounds` (whether populated or not).
  - `ContainsKey(Point pos)` — checks whether a value is stored at `pos`.
  - `FindFirst(TNode x)` — position of a cell with value `x` (throws if absent).
  - `Wrap(Point p)` — wraps `p` into `Bounds` periodically (toroidal).
- **Neighbors & rays:**
  - `Get4NeighborsOf(Point pos)` / `Get8NeighborsOf(Point pos)` — in-bounds adjacent points.
  - `GetPointWith8Neighbors(Point pos, TNode defaultValue)` — 9 values of 3×3 neighborhood row by row.
  - `LineP(Point pos, Size direction)` / `LineV(Point pos, Size direction)` / `Line(Point pos, Direction dir)` — ray from `pos` (inclusive) until leaving `Bounds`.
  - `Lines(Point exclusiveStart, Direction[] dirs)` — one ray of positions per direction, excluding start.
  - `MoveWhile(Direction dir, Point pos, Func<TNode, bool> predicate)` — steps while in-bounds and matching; returns last matching position.
- **Rows, columns & edges:**
  - `GetEdge(Direction dir)`
  - `GetRowIndices()`, `GetColIndices()`
  - `GetRow(int y, TNode defaultValue)`, `SetRow(int y, IEnumerable<TNode> values)`, `AllRows(TNode defaultValue)`, `FilledRows()`, `GetRowTuple(int y)`, `GetRowTuple(int y, TNode defaultValue)`
  - `GetCol(int x, TNode defaultValue)`, `SetCol(int x, IEnumerable<TNode> values)`, `AllCols(TNode defaultValue)`, `FilledCols()`, `GetColTuple(int x)`, `GetColTuple(int x, TNode defaultValue)`
- **Mutation & resizing:**
  - `EnlargeTop(int amount)`, `SizeToFit()`, `FillGaps(TNode fillValue)`
  - `InsertRow(int y, TNode value)`, `InsertEmptyRows(int y, int num = 1)`, `InsertCol(int x, TNode value)`, `InsertEmptyCols(int x, int num = 1)`
  - `RemoveAt(Point)`, `RemoveWhere(Func<Point, bool>)`, `RemoveAll(TNode value)`, `Clear()`
- **Formatting & equality:** `ToString()` / `ToString(char filler)` (row-numbered ASCII dump), `Equals`, `GetHashCode`, implements `ICollection<(Point pos, TNode value)>`.

### `Grid2<TNode>` (`Grid.cs`)
Lazy infinite 2D grid backed by `Dictionary<Point, TNode>` and a `Func<Point, TNode>` factory callback (`this[x, y]` / `this[Point]`).

### `GridTiler` (`GridTiler.cs`)
8×8 spatial hash grid for fast Manhattan-radius point queries.
- **Constructor:** `GridTiler(ICollection<Point> points, Rectangle bounds)`
- **Methods:** `IEnumerable<Point> GetNeighborhood(Point pos, int manhattanRadius)`, `IReadOnlyCollection<Point> GetPointsOnTile(int x, int y)`

---

## 4. Directions, Points & Geometry

### `Direction`, `Direction8`, `Directions`, `DirectionExtensions` (`Direction.cs`)
- `enum Direction { Left, Up, Right, Down }`
- `enum Direction8 { UpLeft, Up, UpRight, Left, Right, DownLeft, Down, DownRight }`
- `Directions`: `Vertical`, `Horizontal`, `Reading` (`Right, Down`), `AntiReading` (`Left, Up`), `All4`, `All8`, `Diagonal`, and `char.Parse()` (`'<'`, `'^'`, `'>'`, `'v'` -> `Direction`).
- `DirectionExtensions`:
  - `ToSize(this Direction)` (and `ToSize(this Direction8)` in `PointExtensions`)
  - `TurnClockwise(this Direction, int times = 1)`, `TurnCounterClockwise(this Direction, int times = 1)`, `Opposite(this Direction)`, `Perpendicular(this Direction)`
  - `TurnClockwise(this Direction8)` (90°), `TurnCounterClockwise(this Direction8)`, `Opposite(this Direction8)`
  - `ToDirection(this ConsoleKeyInfo)`

### `PointExtensions` & `DrawingExtensions` (`PointExtensions.cs`, `DrawingExtensions.cs`)
Extension methods on `System.Drawing.Point` and `System.Drawing.Rectangle`:
- Movement: `MoveTo(Direction, int steps = 1)`, `MoveTo(Direction8, int steps = 1)`, `MoveBy(int dx, int dy)`, `Minus(Point)`, `MoveLURD()`, `MoveLURDDiag()`
- Distances & vectors: `Manhattan()`, `MaxAbs()`, `ManhattanDistTo(Point)`, `Cross(Point)` (`long` 2D cross product), `DivMod(int x, int y)`
- Rotation & reflection: `TurnQuarterClockwise(int quarterTurns = 1)` (exact integer 90° turns, y-down), `TurnClockwise(int degrees)`, `TurnCounterClockwise(int degrees)`, `FlipX()`
- `Point3` distances: `ManhattanDistTo(Point3)`, `EuklidDistTo(Point3)`
- `DrawingExtensions`: `Rectangle.Clone()`, `Rectangle.InflatedCopy(int width, int height)`

### 3D / 4D Points (`Point3.cs`, `LongPoint3.cs`, `Point4.cs`)
- `struct Point3(int x, int y, int z)` — `Empty`, `IsEmpty`, `TranslateBy(...)`, `FromArray(int[], int offset = 0)`, `GetNeighborsDiag()` (26 neighbors), `+`, `-`, `==`, `!=`, `Inverse()`, `ToVector()`, `AsVector128()`, `FromVector128(...)`.
- `struct LongPoint3(long x, long y, long z)` — same with `long` coordinates plus `* long` and `* double`.
- `struct Point4(int x, int y, int z, int t)` — `Empty`, `TranslateBy(...)`, `FromArray(...)`, `GetNeighborsDiag()` (80 neighbors), `==`, `!=`.

### `Rectangle2D`, `LineSegment2Dx`, `LineSegment2Dy` (`Rectangle.cs`)
- `Rectangle2D(Point topLeft, int width, int height)` (or `(int x, int y, int width, int height)`):
  - Half-open bounds: `BottomRight` is exclusive.
  - `Area` (`long`), `Center`, `Corners` (inclusive `Point[4]`), `GetEdges()` (`IEnumerable<ILineSegment2D>`), `Contains(Point)`.
- `LineSegment2Dx(int MinX, int MaxX, int Y)` and `LineSegment2Dy(int X, int MinY, int MaxY)` (`ILineSegment2D : IEnumerable<Point>`): `First`, `Last`, `ClosestPointTo(Point)`, `IntersectsLine(Point a, Point b)`.

### `Cube` & `Cuboid` (`Cube.cs`, `Cuboid.cs`)
Both implement `ICuboid` (`Location`, `Width`, `Height`, `Depth`, `TopRight` exclusive).
- `Cube(Point3 root, int side)`: `Center`, `GetEdges()` (`IEnumerable<ILineSegment>` with `ClosestPointTo`), `Cube.Split(Cube)` (octree split into 8 sub-cubes), `Contains(Point3)`.
- `record Cuboid`: `Size` (`long`, checked), `Cuboid? Intersect(ICuboid other)` (SIMD `Vector128`-accelerated when available).

### `AlgebraHelpers` (`AlgebraHelpers.cs`) & Polygon helpers (`LinqHelpers.cs`)
- `AlgebraHelpers.Orient(Point a, Point b, Point c)` — returns `+1` (left), `-1` (right), `0` (collinear).
- `AlgebraHelpers.ProperIntersection(Point a, Point b, Point c, Point d)` — strict segment crossing (excluding shared endpoints).
- `AlgebraHelpers.IsPointOnSegment(Point p, Point a, Point b)` — whether `p` lies on segment `(a, b)`, endpoints included.
- `AlgebraHelpers.IsPointInPolygon(Point point, IReadOnlyCollection<Point> polygon)` — winding number test. **Points on the border (edges and vertices) count as inside.** Works for any simple polygon in either orientation; the last point connects to the first, so repeating the first point at the end is optional.
- `LinqHelpers.PolygonArea(this IEnumerable<Point> points)` — shoelace area.
- `LinqHelpers.PickTheorem(this IReadOnlyList<Point> points)` — returns `(long Area, long Edge, long Inside)` for a closed, axis-aligned polygon (`points[0] == points[^1]`).

---

## 5. Intervals

Both interval types are **half-open `[Start, End)`** (`Start` inclusive, `End` exclusive).

### `Interval` (`Interval.cs`)
`readonly record struct Interval : IEnumerable<int>`
- **Construction:** `new Interval(int start, int end)`, `Interval.Whole`, `FromInclusiveBounds(start, end)`, `FromInclusiveBoundsOrInverse(start, end)`, `Create(start, end)` (returns `null` if `start >= end`).
- **Properties:** `Start`, `End`, `Length`, `IsEmpty`
- **Methods:** `Contains(int point)`, `Contains(Interval other)`, `OverlapsWith(Interval other)`, `Intersect(Interval other)` -> `(Interval? prefix, Interval? intersection, Interval? suffix)`.

### `LongInterval` (`LongInterval.cs`)
`readonly record struct LongInterval : IEnumerable<long>`
- **Construction:** `new LongInterval(long start, long end)`, `FromStartAndLength(start, length)`, `FromInclusiveEnd(start, end)`, `Create(start, end)`, `ParseInclusive(ReadOnlySpan<char> str)` (parses `"a-b"` as `[a, b+1)`), explicit cast `(LongInterval)interval`.
- **Properties & methods:** `Start`, `End`, `Length`, `IsEmpty`, `Last()`, `Contains(long)`, `Contains(double)`, `Contains(LongInterval)`, `OverlapsWith(LongInterval)`, `Intersect(LongInterval)` -> `(prefix, intersection, suffix)`, `Union(LongInterval)` (throws if non-overlapping), `Merge(LongInterval)` -> `LongInterval?` (merges overlapping or adjacent intervals; `null` if disjoint).

---

## 6. Math, Linear Algebra & Cycle Detection

### `LinearSystem` (`LinearSystem.cs`, `LinearSystem.Sparse.cs`)
Two complementary solvers sharing `LinearSolutionStatus` (`Unique`, `UniqueNonInteger`, `Inconsistent`, `Underdetermined`):

1. **Dense exact integer solver (`LinearSystem.cs`)** — fraction-free Bareiss Gauss–Jordan elimination; auto-selects `long`, `Int128`, or `BigInteger` via Hadamard's bound so intermediate values never overflow:
   - `LinearSolution Solve(long[,] a, long[] b)`
   - `LinearSolution Solve(BigInteger[,] a, BigInteger[] b)`
   - Supports square, overdetermined, and underdetermined systems.
   - `LinearSolution(Status, Rank, Numerators, Denominator)`: exact reduced fractions `Numerators[i] / Denominator`; `IsUniqueInteger`; `Values` (`BigInteger[]` when `Status == Unique`).

2. **Sparse floating-point RREF solver (`LinearSystem.Sparse.cs`)** — scales to large sparse systems with arbitrary variable keys `TVar` and extracts every uniquely-determined variable even when the overall system is underdetermined:
   - `SparseLinearSolution<TVar> SolveSparse<TVar>(IEnumerable<(IEnumerable<(TVar Variable, double Coefficient)> Terms, double Rhs)> equations, double epsilon = 1e-9)`
   - `SparseLinearSolution<TVar>[] SolveSparse<TVar>(IEnumerable<(IEnumerable<(TVar Variable, double Coefficient)> Terms, double[] Rhs)> equations, double epsilon = 1e-9)` — solves multiple right-hand sides in one elimination pass.
   - `SparseLinearSolution<TVar>(Status, Rank, IReadOnlyDictionary<TVar, double> Determined)` — values within `epsilon` of an integer are snapped to that integer.

### `LoopDetector` (`LoopDetector.cs`)
Detects repeating cycles in a stream of `long` values and extrapolates to large iteration counts.
- **Constructor:** `LoopDetector(int windowSize = 100)` (`MinLoopCheckSize` init property, default `1`).
- **Properties:** `WindowSize`, `LastIteration`, `HasLoop`, `LoopSize`.
- **Methods:** `Feed(int iteration, long value)`, `DetectLoop()`, `long Extrapolate(int targetIter)`.

### `ChineseRemainderTheorem` (`ChineseRemainderTheorem.cs`)
- `long Solve(IReadOnlyList<long> moduli, IReadOnlyList<long> remainders)` — smallest non-negative x with `x ≡ remainders[i] (mod moduli[i])`. Moduli must be pairwise coprime (throws otherwise) and their product must fit into a `long`.
- `long ModInverse(long number, long modulo)` — multiplicative inverse in `[1, modulo)`.

### `IntCodeComputer` & `LongCodeComputer` (`IntCodeComputer.cs`, `LongCodeComputer.cs`)
Intcode interpreters for 2019 (`int` / checked `long` memory). `Inputs` and `Outputs` are queues; the initial state is copied.
- Both: `Run(int maxSteps = int.MaxValue)`, `RunWith(input)` — runs until the next output, `null` when halted. The constructor takes an optional first input or memory overrides.
- `LongCodeComputer` only: `FromFile(path)`, `Load`/`Store(address)`, `RunForOutputs(count)`, `RunUntilInputRequired()`, `QueueInput(string)` (ASCII plus newline), `DefaultInput` (used when the queue is empty).

### `Md5x8` & `Md5Digests` (`Md5x8.cs`)
SIMD MD5 of eight messages at once, each up to 55 bytes. Much faster than `MD5.HashData` for brute-force puzzles.
- `Md5x8.SetMessage(Span<Vector256<uint>> block, int lane, ReadOnlySpan<byte> message)` — writes one padded message into a block of `BlockWords` (16) vectors; `lane` is in `[0, LaneCount)`.
- `Md5x8.SetHexMessages(Span<Vector256<uint>> block, Md5Digests digests)` — makes the lowercase hex string of each digest the next message of its lane, for repeated hashing without leaving SIMD.
- `Md5Digests Md5x8.Hash(ReadOnlySpan<Vector256<uint>> block)` — hashes all `LaneCount` (8) lanes.
- `Md5Digests`: `UInt128 this[int lane]` (first hex digit is the most significant one), raw little-endian state words `A`, `B`, `C`, `D`.

### Number & Arithmetic Helpers (`LinqHelpers.cs`, `Combinatorics/SmallPrimeUtility.cs`)
- `Modulo(this int x, int ringSize)` / `Modulo(this long x, long ringSize)` — always returns non-negative result in `[0, ringSize)`.
- `OneBasedModulo(this int x, int ringSize)` / `OneBasedModulo(this long x, int ringSize)` — returns result in `[1, ringSize]`.
- `GreatestCommonDivisor(long a, long b)` and `IEnumerable<long>.GreatestCommonDivisor()`
- `LowestCommonMulti(long a, long b)` and `IEnumerable<long>.LowestCommonMulti()`
- `Product(this IEnumerable<int>)`, `Product(this IEnumerable<long>)`, plus tuple `Sum`/`Product` for 2-tuples and 3-tuples.
- `DigitCount(this long n)` — base-10 digit count for non-negative `long`.
- `SmallPrimeUtility` (`Core.Combinatorics`): `PrimeTable` (primes < 65536), `Factor(int)`, `MultiplyPrimeFactors`, `DividePrimeFactors`, `EvaluatePrimeFactors`.

---

## 7. Combinatorics

All types in namespace `Core.Combinatorics`:

- **`FastCombinations<T>` (`FastCombinations.cs`):** k-combinations in lexicographic order (`GenerateOption.WithoutRepetition` or `WithRepetition`).
  - `new FastCombinations<T>(IEnumerable<T> values, int lowerIndex, GenerateOption type = GenerateOption.WithoutRepetition)`
  - Properties: `UpperIndex` (n), `LowerIndex` (k), `Count` (`long`), `Type`.
  - **Allocation note:** `foreach` uses a struct enumerator yielding `ReadOnlySpan<T>` over a reused buffer (0 allocations per step; copy with `.ToArray()` to retain). LINQ iterates `IEnumerable<IReadOnlyList<T>>` over the same reused buffer.
- **`TupleCombinations2<T>` & `TupleCombinations3<T>` (`TupleCombinations.cs`):**
  - Unordered pairs `(T, T)` or triples `(T, T, T)` from `IReadOnlyList<T>` without repetition. Pairs nicely with tuple `Sum()`/`Product()` in `LinqHelpers`.
- **`Permutations<T>` (`Permutations.cs`):**
  - `new Permutations<T>(IList<T> values, GenerateOption type = GenerateOption.WithoutRepetition, IComparer<T>? comparer = null)`
  - Yields `IList<T>` in lexicographic order; `Count`, `UpperIndex`, `LowerIndex`.
- **`Variations<T>` (`Variations.cs`):**
  - Ordered k-subsets (k-permutations / Cartesian powers): `new Variations<T>(IList<T> values, int lowerIndex, GenerateOption type = GenerateOption.WithoutRepetition)`.

---

## 8. Parsing & Regex

### `ParseHelpers` (`ParseHelpers.cs`)
- `string.ParseInts(int? count = null)` -> `int[]` (signed integers via `[GeneratedRegex]`; debug-asserts `count` if given).
- `ReadOnlySpan<char>.ParseInts(int? count = null)` -> `IReadOnlyList<int>`.
- `string.ParseNNInts(int? count = null)` -> `int[]` (unsigned digits only; treats `-` as delimiter).
- `string.ParseLongs(int? count = null)` -> `long[]` (signed `long`s).
- `string.ReadOneLong()` -> concatenates all ASCII digits in the string into a single `long`.
- `ReadOnlySpan<char>.Slice(ValueMatch)` / `string.AsSpan(ValueMatch)` — slice using regex `ValueMatch`.
- `IEnumerable<string>.MatchRegexGroup<T>(string pattern, int? count = null)`
- `IEnumerable<string>.MatchRegexGroups2<T1, T2>(...)` / `MatchRegexGroups3<T1, T2, T3>(...)` / `MatchRegexGroups4<T1, T2, T3, T4>(...)`
- `IEnumerable<string>.MatchRegexGroups(string pattern, int? count = null)` (`LinqHelpers.cs`) -> `IEnumerable<string[]>`.

### `TupleHelpers` (`TupleConverters.cs`)
- `ToTuple2/3/4<T1, ...>(this IEnumerable<string>)` — converts string elements via `Convert.ChangeType`.
- `ToTuple2/3/4<T>(this IList<T>)` and `(this IEnumerable<T>)`.
- `ToPoint(this IList<int>)`, `ToPoint3(this IList<int>)`, `ToSize(this IList<int>)`.
- `ToArray<T>(this (T, T))` / `(this (T, T, T))`.
- `Diff` on `(int, int)`, `(long, long)`, `(double, double)` and `IEnumerable<int|long|double>` (consecutive differences).
- `Select` on 2-tuples and 3-tuples to unpack into a lambda.

---

## 9. LINQ, Collections & Spans

### `LinqHelpers` (`LinqHelpers.cs`)
- **Dictionaries & sets:**
  - `GetOrAdd(key, factory)` / `GetOrAdd(key, defaultValue)`
  - `AddToList(key, value)` / `AddToSet(key, value)` / `ISet<T>.AddRange(items)`
  - `AddOrModify(key, initValue, modifier)` / `AddOrModifyAction(key, initValueFactory, modifier)`
  - `GetOrEmpty(key)` (0-or-1 element sequence)
- **Filtering & projection:**
  - `ToEnumerable()`, `ExceptFor(value)`, `ExceptWhere(predicate)`, `OmitAt(index)`, `IndexWhere(predicate)`
  - `WhereNotNull()` (reference and nullable value types), `FirstOrNull()`
  - `SelectList`, `SelectArray`, `Select2` (unpack `(T1, T2)`), `Select((T1, T2) => ...)`, `WithXY` (on `IEnumerable<IEnumerable<T>>` and `T[,]`), `Select2D`
- **Pairing, windowing & grouping:**
  - `PairwiseWithOverlap()` (sliding pairs `(a, b)`), `Pairwise()` (non-overlapping pairs), `Triplewise()` (non-overlapping triples)
  - `WindowArr(int size)` (sliding `ArraySegment<T>` on `T[]`)
  - `SplitBy(T separator, int? expectedCount = null)` (on `T[]`), `SplitInto(int chunks)` (on `ICollection<T>` and `string`)
  - `Histogram()` / `Histogram(keySelector)`, `Runs()`, `Chunks()` (consecutive equal elements on `IEnumerable<T>` and `string`)
  - `CartesianProduct(a, b)`, `ZipMany(sequences, selector)`, `StepBy(stepSize, skipFirst = 0)`
- **Aggregation & predicates:**
  - `MinMax()`, `FirstLast()`, `FirstAndRest()`, `CenterItem()`
  - `AllEqual(value)`, `AreAllEqual()`, `AreAllDistinct()`, `AreAllDistinct2()` (O(n²) no-alloc for small `IList<T>`)
  - `Count(T value)`
  - `CumulativeSum()` (`int`/`long`), `RunningFold(seed, agg)` (without seed), `RunningFoldWithSeed(seed, agg)` (with seed)
  - `StartingIndex(IList<T> needle)` (subsequence search), `Repeat(int count = 2)`, `RepeatIndefinitely()`
- **Stacks, lists, strings, ranges, bits:**
  - `Stack<T>.PopMany(int count)`, `IList<T>.TryPop(out T?)`
  - `string.Reverse()`, `string.IndexOfOrThrow(char)`, `ReadOnlySpan<T>.IndexOf(value, start)`
  - `Range.GetEnumerator()` (enables `foreach (var i in a..b)` in ascending or descending order), `Range.AsString()` (char range), `ValueMatchEnumerator.ToRanges()`
  - `BitVector32.IndexWhereOn()`, `BitVector32.PopCount()`
  - `IEnumerable<Point>.PointsInBoundingRect()`

### Specialized Collections & Spans
- **`PriorityDictionary<TKey, TValue>` (`PriorityDictionary.cs`):** `IDictionary<TKey, TValue>` backed by a C5 `IntervalHeap`. Supports `PeekMin()`, `PopMin()`, `PeekMax()`, `PopMax()`, and priority updates via `dict[key] = newValue`.
- **`NonEmptyList<T>` (`NonEmptyList.cs`):** `IList<T>` guaranteed to hold ≥ 1 element (`Head`, `ReadOnlySpan<T> Tail`; `Clear()` and removing the last item throw `NotSupportedException`). Factory: `NonEmptyList.Create(items)`.
- **`TinyList<T>` (`TinyList.cs`):** stack-only `ref struct` list over a caller-provided `Span<T>` (`where T : struct`): `Add`, `Get`, `this[i]`, `AsSpan()`, `Count`, `Clear()`.
- **`StridedSpan<T>` (`StridedSpan.cs`):** zero-allocation `ref struct` for every `stride`-th element of a `Span<T>`/`ReadOnlySpan<T>`. Extension: `span.Strided(start, stride)`.
- **`[ColumnList]` (source generator, `AoC_Generators/ColumnListGenerator.cs`):** on a struct `Product`, generates a `ProductColumnList` (`IList<Product>`) that stores every property in its own contiguous list.
  - `[ColumnList("Inventory")]` names the generated class `Inventory` instead.
  - Columns are named in plural: `list.Prices` (`IReadOnlyList<int>`, LINQ like `Sum()`/`Max()` is vectorized) and `list.PriceSpan` (`Span<int>`, writable, invalid after adding/removing).
  - `list[i]` and `foreach` rebuild the struct from its columns. This is slower than with a `List<Product>`, so it pays off when scanning single columns.
  - Nested (also private) structs work if the containing types are `partial`. Unsupported structs report error `COL001`.
  - The project needs `<ProjectReference Include="..\AoC_Generators\AoC_Generators.csproj" OutputItemType="Analyzer" ReferenceOutputAssembly="false" />`.
- **`Constants` (`Constants.cs`):** `LowerCaseAbc`, `UpperCaseAbc`.
