using System.Diagnostics;
using System.Numerics;
using Core;
using Core.Combinatorics;

namespace AoC_2021.Days;

public sealed class Day_19 : BaseDay
{
    private readonly List<Scanner> _scanners;
    private readonly List<Scanner> _solvedScanners;

    public record Scanner(string Name, Point3[] Scan, IReadOnlyList<Triangle> Triangles)
    {
        public Point3 Position { get; set; }

        public ICollection<long> Hashes { get; } = Triangles.Select(t => t.Hash).ToHashSet();

        internal static Scanner WithOffset(Scanner next, Matrix4x4 rot, Point3 offset)
        {
            var offsetPoints = Transform(next.Scan, rot, offset);
            var combi = new TupleCombinations3<Point3>(offsetPoints.ToList());
            var triangles = combi.Select(t => new Triangle(t.Item1, t.Item2, t.Item3)).ToList();
            return new Scanner(next.Name, offsetPoints.ToArray(), triangles);
        }
    }

    public record Triangle
    {
        public Point3 A { get; }
        public Point3 B { get; }
        public Point3 C { get; }
        public long Hash { get; }

        public Point3[] Points { get; }
        public Point3 Sum => Points.Aggregate(Point3.Empty, (a, b) => a + b);

        public (Point3 a, Point3 b) CalcVectors()
        {
            var sideA = Points[1] - Points[0];
            var sideB = Points[2] - Points[0];
            return (sideA, sideB);
        }

        public Triangle(Point3 a, Point3 b, Point3 c)
        {
            A = a;
            B = b;
            C = c;
            var distances = new[] { a.ManhattanDistTo(b), b.ManhattanDistTo(c), c.ManhattanDistTo(a) };
            Array.Sort(distances);
            Hash = ((long)distances[2]) << 40 | ((long)distances[1] << 20) | (uint)distances[0];
            Debug.Assert(distances.Max() < (1 << 20));

            Points = new[] { A, B, C }.OrderBy(p => p.X).ThenBy(p => p.Y).ThenBy(p => p.Z).ToArray();
        }
    }

    public Day_19()
    {
        var input = File.ReadAllLines(InputFilePath).SplitBy("");
        _scanners = input.SelectList(ParseBlock);
        _solvedScanners = new List<Scanner> { _scanners[0] };
    }

    private Scanner ParseBlock(ArraySegment<string> block)
    {
        var name = block[0];
        var scan = block[1..].Select(line => line.ParseInts(3).ToPoint3()).ToArray();
        var combi = new TupleCombinations3<Point3>(scan);
        var triangles = combi.Select(t => new Triangle(t.Item1, t.Item2, t.Item3)).ToList();
        return new Scanner(name, scan, triangles);
    }

    public override async ValueTask<string> Solve_1()
    {
        var beacons = new HashSet<Point3>(_scanners[0].Scan);

        for (var i = 1; i < _scanners.Count; i++)
        {
            // pick a scanner with big overlap out of the list
            var (known, next) = GetNextScanner(_solvedScanners);

            var intersectingTriangles = Overlap(known, next);

            var knownTri = known.Triangles.Where(t => intersectingTriangles.Contains(t.Hash)).ToList();
            var nextTri = knownTri.Select(kt => next.Triangles.First(t => t.Hash == kt.Hash)).ToList();

            // Rotation
            var rotated = Rotations().Select(potRot =>
            {
                var rotatedTriangles = Rotate(nextTri, potRot);
                var matches = rotatedTriangles.Zip(knownTri, IsKongruent).Count(x => x);
                return (isMatch: matches > 200, rotation: potRot, triangles: rotatedTriangles);
            }).First(t => t.isMatch);

            // Find a triangle in both collections that is actually congruent
            // Read: not only same side lengths
            Triangle? match = null;
            var knownIdx = -1;
            while (match == null)
            {
                knownIdx++;
                match = rotated.triangles.FirstOrDefault(t => IsKongruent(t, knownTri[knownIdx]));
            }

            var offset3 = match.Sum - knownTri[knownIdx].Sum;
            var offset = new Point3(offset3.X / 3, offset3.Y / 3, offset3.Z / 3);

            var newScannerPos = offset.Inverse();

            var offsetScanner = Scanner.WithOffset(next, rotated.rotation, newScannerPos);
            offsetScanner.Position = newScannerPos;
            _solvedScanners.Add(offsetScanner);

            foreach (var newBeacon in offsetScanner.Scan)
            {
                beacons.Add(newBeacon);
            }
        }
        return beacons.Count.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var c = new TupleCombinations2<Scanner>(_solvedScanners);
        return c.Max(pair => pair.Item1.Position.ManhattanDistTo(pair.Item2.Position)).ToString();
    }

    private static IReadOnlyList<Point3> Transform(IReadOnlyList<Point3> points, Matrix4x4 matrix, Point3 offset)
    {
        return points.Select(TransformPoint).ToList();

        Point3 TransformPoint(Point3 p)
        {
            var rotated = Vector3.Transform(p.ToVector(), matrix);
            return new Point3((int)rotated.X, (int)rotated.Y, (int)rotated.Z).TranslateBy(offset);
        }
    }

    private IReadOnlyList<Triangle> Rotate(IEnumerable<Triangle> triangles, Matrix4x4 matrix)
    {
        return triangles.Select(RotateTriangle).ToList();

        Triangle RotateTriangle(Triangle t) => new(RotatePoint(t.A), RotatePoint(t.B), RotatePoint(t.C));

        Point3 RotatePoint(Point3 p)
        {
            var rotated = Vector3.Transform(p.ToVector(), matrix);
            return new Point3((int)rotated.X, (int)rotated.Y, (int)rotated.Z);
        }
    }

    private (Scanner known, Scanner next) GetNextScanner(List<Scanner> knownScanners)
    {
        var knownList = knownScanners.Select(s => s.Name).ToHashSet();
        foreach (var potNext in _scanners.ExceptBy(knownList, s => s.Name))
        {
            var known = knownScanners.FirstOrDefault(k => Overlap(potNext, k).Count >= 220);
            if (known != null)
                return (known, potNext);
        }

        throw new Exception("No suitable scanner found!");
    }

    private static IReadOnlySet<long> Overlap(
        Scanner a,
        Scanner b)
    {
        return a.Hashes.Intersect(b.Hashes).ToHashSet();
    }

    private static IEnumerable<Matrix4x4> Rotations()
    {
        var facing = new[]
        {
            new Vector3(1, 0, 0),
            new Vector3(0, 1, 0),
            new Vector3(0, 0, 1),
            new Vector3(-1, 0, 0),
            new Vector3(0, -1, 0),
            new Vector3(0, 0, -1),
        };
        foreach (var face in facing)
        {
            foreach (var right in facing)
            {
                var up = Vector3.Cross(face, right);
                if (up.LengthSquared() > 0)
                {
                    yield return new Matrix4x4(
                        face.X, right.X, up.X, 0,
                        face.Y, right.Y, up.Y, 0,
                        face.Z, right.Z, up.Z, 0,
                        0, 0, 0, 1);
                }
            }
        }
    }

    /// <summary>
    /// Returns if this is the same triangle (correct orientation) at (maybe) another position in space
    /// </summary>
    private static bool IsKongruent(Triangle left, Triangle right)
    {
        if (left.Hash != right.Hash)
            return false;
        // Same dimensions
        var (lefta, leftb) = left.CalcVectors();
        var (righta, rightb) = right.CalcVectors();

        return lefta == righta && leftb == rightb;
    }
}
