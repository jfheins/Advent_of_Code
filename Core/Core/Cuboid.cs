using System;
using System.Runtime.Intrinsics;

namespace Core
{
    public interface ICuboid
    {
        Point3 Location { get; }
        int Width { get; }
        int Height { get; }
        int Depth { get; }
        Point3 TopRight { get; }
    }

    public record Cuboid : ICuboid
    {
        public Point3 Location { get; init; }
        /// <summary>
        /// Size in X
        /// </summary>
        public int Width { get; init; }
        /// <summary>
        /// Size in Y
        /// </summary>
        public int Height { get; init; }

        /// <summary>
        /// Size in Z
        /// </summary>
        public int Depth { get; init; }

        public Point3 TopRight => Location.TranslateBy(Width, Height, Depth);

        public long Size => checked(Width * (long)Height * Depth);

        public Cuboid? Intersect(ICuboid other)
        {
            return Vector128.IsHardwareAccelerated ? IntersectVectorized(other) : IntersectScalar(other);
        }

        private Cuboid? IntersectVectorized(ICuboid other)
        {
            // Cross-platform Vector128 ops map to SSE on x64 and NEON on Arm64
            var start = Vector128.Max(Location.AsVector128(), other.Location.AsVector128());
            var end = Vector128.Min(TopRight.AsVector128(), other.TopRight.AsVector128());

            var isvalid = Vector128.LessThan(start, end).Equals(Vector128.Create(-1, -1, -1, 0));
            if (!isvalid)
                return null;

            var diff = end - start;
            return new Cuboid
            {
                Location = Point3.FromVector128(start),
                Width = diff.GetElement(0),
                Height = diff.GetElement(1),
                Depth = diff.GetElement(2),
            };
        }

        private Cuboid? IntersectScalar(ICuboid other)
        {
            var a = Location;
            var b = other.Location;
            var aEnd = TopRight;
            var bEnd = other.TopRight;

            var start = new Point3(Math.Max(a.X, b.X), Math.Max(a.Y, b.Y), Math.Max(a.Z, b.Z));
            var end = new Point3(Math.Min(aEnd.X, bEnd.X), Math.Min(aEnd.Y, bEnd.Y), Math.Min(aEnd.Z, bEnd.Z));

            if (start.X >= end.X || start.Y >= end.Y || start.Z >= end.Z)
                return null;

            return new Cuboid
            {
                Location = start,
                Width = end.X - start.X,
                Height = end.Y - start.Y,
                Depth = end.Z - start.Z,
            };
        }
    }
}
