using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Diagnostics;

namespace Core
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1710:Identifiers should have correct suffix", Justification = "Collection is a minor concern")]
    public class FiniteGrid2D<TNode> : ICollection<(Point pos, TNode value)>, IEquatable<FiniteGrid2D<TNode>>
        where TNode : notnull
    {
        public Rectangle Bounds { get => _bounds.Clone(); private set => _bounds = value; }
        public int Count => _values.Count;
        public bool IsReadOnly { get; }
        public int Width => Bounds.Width;
        public int Height => Bounds.Height;
        public Size Size => Bounds.Size;
        public Point TopLeft => Bounds.Location;
        public Point TopRight => new(Bounds.Right - 1, Bounds.Top);
        public Point BottomLeft => new(Bounds.Left, Bounds.Bottom - 1);
        public Point BottomRight => new(Bounds.Right - 1, Bounds.Bottom - 1);

        protected readonly Dictionary<Point, TNode> _values = new();
        private Rectangle _bounds;

        /// <summary>Creates a grid at (0,0) with every cell set to <paramref name="value"/>.</summary>
        public FiniteGrid2D(int width, int height, TNode value)
            : this(width, height, p => value) { }

        /// <summary>Creates a grid at (0,0) without any values.</summary>
        public FiniteGrid2D(int width, int height)
        {
            Bounds = new Rectangle(0, 0, width, height);
        }

        /// <summary>Creates a grid at (0,0) with values from a callback that receives x and y.</summary>
        public FiniteGrid2D(int width, int height, Func<int, int, TNode> dataCallback)
            : this(width, height, p => dataCallback(p.X, p.Y)) { }

        /// <summary>Creates a grid at (0,0) with values from a callback that receives the position.</summary>
        public FiniteGrid2D(Size size, Func<Point, TNode> dataCallback)
            : this(new Rectangle(Point.Empty, size), dataCallback) { }

        /// <summary>Creates a grid at (0,0) with values from a callback that receives the position.</summary>
        public FiniteGrid2D(int width, int height, Func<Point, TNode> dataCallback)
            : this(new Rectangle(0, 0, width, height), dataCallback) { }

        /// <summary>Creates a grid with the given bounds, but without any values.</summary>
        public FiniteGrid2D(Rectangle bounds)
        {
            Bounds = bounds;
        }
        /// <summary>Creates a grid with the given bounds and values from a callback that receives the position.</summary>
        public FiniteGrid2D(Rectangle bounds, Func<Point, TNode> dataCallback) : this(bounds)
        {
            Fill(dataCallback);
        }

        /// <summary>Creates a grid at (0,0) from a sequence of rows. The longest row sets the width. Throws if there are no values.</summary>
        public FiniteGrid2D(IEnumerable<IEnumerable<TNode>> data)
        {
            foreach (var (x, y, value) in data.WithXY())
                this[x, y] = value;
            var maxx = _values.Max(kvp => kvp.Key.X);
            var maxy = _values.Max(kvp => kvp.Key.Y);
            Bounds = new Rectangle(0, 0, maxx + 1, maxy + 1);
        }
        /// <summary>Creates a copy with the same bounds. The values themselves are not cloned.</summary>
        public FiniteGrid2D(FiniteGrid2D<TNode> source)
        {
            Contract.Assert(source != null);
            _values = new Dictionary<Point, TNode>(source._values);
            Bounds = source.Bounds;
        }
        /// <summary>Creates a copy whose bounds extend by <paramref name="inflation"/> on all four sides. Cells without a value get <paramref name="fillValue"/>.</summary>
        public FiniteGrid2D(FiniteGrid2D<TNode> source, int inflation, TNode fillValue)
        {
            Contract.Assert(source != null);
            Contract.Assert(inflation >= 0, "inflation must be positive");

            Bounds = source.Bounds.InflatedCopy(inflation, inflation);
            Fill(p => source.GetValueOrDefault(p, fillValue));
        }

        public IEnumerable<Point> Keys => _values.Keys;

        /// <summary>Extends the bounds upwards. The new cells have no values.</summary>
        public void EnlargeTop(int amount)
        {
            Bounds = new Rectangle(Bounds.X, Bounds.Y - amount, Bounds.Width, Bounds.Height + amount);
        }

        /// <summary>Sets the bounds to the smallest rectangle containing all values. The grid must hold at least one value.</summary>
        public void SizeToFit()
        {
            var (minX, maxX, minY, maxY) = (int.MaxValue, int.MinValue, int.MaxValue, int.MinValue);
            foreach (var p in _values.Keys)
            {
                if (p.X < minX)
                    minX = p.X;
                if (p.X > maxX)
                    maxX = p.X;
                if (p.Y < minY)
                    minY = p.Y;
                if (p.Y > maxY)
                    maxY = p.Y;
            }
            _bounds = new Rectangle(minX, minY, maxX - minX + 1, maxY - minY + 1);
        }

        private void Fill(Func<Point, TNode?> dataCallback)
        {
            for (int y = Bounds.Top; y < Bounds.Bottom; y++)
            {
                for (int x = Bounds.Left; x < Bounds.Right; x++)
                {
                    var p = new Point(x, y);
                    var val = dataCallback(p);
                    if (val != null)
                        _values[p] = val;
                }
            }
        }

        /// <summary>Sets every cell within the bounds that has no value.</summary>
        public void FillGaps(TNode fillValue)
        {
            for (int y = Bounds.Top; y < Bounds.Bottom; y++)
            {
                for (int x = Bounds.Left; x < Bounds.Right; x++)
                {
                    var p = new Point(x, y);
                    if (!_values.ContainsKey(p))
                        _values[p] = fillValue;
                }
            }
        }

        /// <summary>True if the position is within the bounds, whether or not it has a value.</summary>
        public virtual bool Contains(Point pos) => _bounds.Contains(pos);
        /// <summary>True if the position has a value, even if it is outside the bounds.</summary>
        public virtual bool ContainsKey(Point pos) => _values.ContainsKey(pos);

        /// <summary>Gets or sets the value at a position. Getting throws if there is none; setting ignores the bounds.</summary>
        public virtual TNode this[int x, int y]
        {
            get => this[new Point(x, y)];
            set => this[new Point(x, y)] = value;
        }

        /// <summary>Gets or sets the value at a position. Getting throws if there is none; setting ignores the bounds.</summary>
        public virtual TNode this[Point pos]
        {
            get => _values[pos];
            set => _values[pos] = value;
        }

        /// <summary>Returns the value at a position, or <paramref name="defaultValue"/> if there is none.</summary>
        public virtual TNode GetValueOrDefault(Point pos, TNode defaultValue)
            => _values.GetValueOrDefault(pos, defaultValue);

        /// <summary>
        /// Maps <paramref name="p"/> into <see cref="Bounds"/>, as if the grid repeated endlessly in all directions.
        /// </summary>
        /// <exception cref="DivideByZeroException">The grid has a width or height of 0.</exception>
        public Point Wrap(Point p) => new(
            Bounds.Left + (p.X - Bounds.Left).Modulo(Width),
            Bounds.Top + (p.Y - Bounds.Top).Modulo(Height));

        /// <summary>Returns the position of any cell with this value (the search order is undefined). Throws if there is none.</summary>
        public Point FindFirst(TNode x) => _values.First(kvp => kvp.Value.Equals(x)).Key;

        /// <summary>Returns the horizontally and vertically adjacent positions that are within the bounds.</summary>
        public virtual IEnumerable<Point> Get4NeighborsOf(Point pos)
            => pos.MoveLURD().Where(Contains);

        /// <summary>Returns the adjacent positions, including diagonals, that are within the bounds.</summary>
        public virtual IEnumerable<Point> Get8NeighborsOf(Point pos)
            => pos.MoveLURDDiag().Where(Contains);

        /// <summary>Returns the 9 values of the 3x3 square around a position, row by row. Missing values become <paramref name="defaultValue"/>.</summary>
        public IEnumerable<TNode> GetPointWith8Neighbors(Point pos, TNode defaultValue)
        {
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                    yield return _values.GetValueOrDefault(pos.MoveBy(dx, dy), defaultValue);
        }

        /// <summary>Returns the grid as text with row numbers and '?' for cells without a value.</summary>
        public override string ToString() => ToString('?');
        /// <summary>Returns the grid as text with row numbers and <paramref name="filler"/> for cells without a value.</summary>
        public string ToString(char filler)
        {
            var sb = new StringBuilder();
            for (int y = Bounds.Top; y < Bounds.Bottom; y++)
            {
                sb.AppendFormat("{0,5}|", y);
                for (int x = Bounds.Left; x < Bounds.Right; x++)
                {
                    if (_values.TryGetValue(new Point(x, y), out var v))
                        sb.Append(v.ToString());
                    else
                        sb.Append(filler);
                }
                _ = sb.AppendLine();
            }
            return sb.ToString();
        }

        /// <summary>Returns the values from <paramref name="pos"/> (included) in steps of <paramref name="direction"/> until leaving the bounds. Throws at a cell without a value.</summary>
        public IEnumerable<TNode> LineV(Point pos, Size direction) => LineP(pos, direction).Select(it => this[it]);

        /// <summary>Returns the positions from <paramref name="pos"/> (included) in steps of <paramref name="direction"/> until leaving the bounds. Never ends if the direction is zero.</summary>
        public IEnumerable<Point> LineP(Point pos, Size direction)
        {
            while (Contains(pos))
            {
                yield return pos;
                pos += direction;
            }
        }


        /// <summary>Returns one line of positions per direction, from the start (not included) until leaving the bounds.</summary>
        public IEnumerable<IEnumerable<Point>> Lines(Point exclusiveStart, Direction[] dirs)
        {
            var range = Enumerable.Range(1, int.MaxValue);
            return dirs.Select(d => d.ToSize())
                .Select(dir => range.Select(n => exclusiveStart + n * dir)
                .TakeWhile(it => _bounds.Contains(it)));
        }

        /// <summary>Returns the values from <paramref name="pos"/> (included) in a direction until leaving the bounds. Throws at a cell without a value.</summary>
        public IEnumerable<TNode> Line(Point pos, Direction dir) => LineP(pos, dir.ToSize()).Select(it => this[it]);

        /// <summary>Adds a value. Throws if the position already has one. Ignores the bounds.</summary>
        public void Add((Point pos, TNode value) item) => _values.Add(item.pos, item.value);
        /// <summary>Removes all values, but keeps the bounds.</summary>
        public void Clear() => _values.Clear();
        /// <summary>True if the position has exactly this value.</summary>
        public bool Contains((Point pos, TNode value) item)
            => _values.Contains(new KeyValuePair<Point, TNode>(item.pos, item.value));
        /// <summary>Copies all positions and values into an array in undefined order.</summary>
        public void CopyTo((Point pos, TNode value)[] array, int arrayIndex)
        {
            foreach (var kvp in _values)
                array[arrayIndex++] = (kvp.Key, kvp.Value);
        }

        /// <summary>Removes the cell at the position, whatever its value is. Returns false if there was none.</summary>
        public bool Remove((Point pos, TNode value) item) => _values.Remove(item.pos);
        /// <summary>Enumerates all positions and values in undefined order.</summary>
        public IEnumerator<(Point pos, TNode value)> GetEnumerator() => new EnumWrapper(_values);
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        /// <summary>Returns the values of the outermost row or column on that side, left to right or top to bottom. Throws at a cell without a value.</summary>
        public IEnumerable<TNode> GetEdge(Direction dir)
        {
            var dx = Enumerable.Empty<int>();
            var dy = Enumerable.Empty<int>();
            if (dir == Direction.Up)
            {
                dx = Enumerable.Range(Bounds.X, Bounds.Width);
                dy = Bounds.Y.ToEnumerable();
            }
            if (dir == Direction.Down)
            {
                dx = Enumerable.Range(Bounds.X, Bounds.Width);
                dy = (Bounds.Bottom - 1).ToEnumerable();
            }
            if (dir == Direction.Left)
            {
                dx = Bounds.X.ToEnumerable();
                dy = Enumerable.Range(Bounds.Y, Bounds.Height);
            }
            if (dir == Direction.Right)
            {
                dx = (Bounds.Right - 1).ToEnumerable();
                dy = Enumerable.Range(Bounds.Y, Bounds.Height);
            }
            return dx.CartesianProduct(dy).Select(t => this[t.Item1, t.Item2]);
        }

        /// <summary>Sets the cells of a row, starting at the left bound. Does not stop at the right bound.</summary>
        public void SetRow(int y, IEnumerable<TNode> values)
        {
            foreach (var item in values.Index())
            {
                this[item.Index + Bounds.Left, y] = item.Item;
            }
        }

        /// <summary>Returns the values of a row from left to right. Missing values become <paramref name="defaultValue"/>.</summary>
        public IEnumerable<TNode> GetRow(int y, TNode defaultValue)
        {
            return Enumerable.Range(Bounds.Left, Bounds.Width)
                .Select(x => GetValueOrDefault(new Point(x, y), defaultValue));
        }

        /// <summary>Returns all rows from top to bottom. Missing values become <paramref name="defaultValue"/>.</summary>
        public IEnumerable<(int y, IReadOnlyList<TNode> cells)> AllRows(TNode defaultValue)
        {
            return GetRowIndices().Select(y => (y, GetRow(y, defaultValue).ToList() as IReadOnlyList<TNode>));
        }

        /// <summary>Returns all rows from top to bottom with only the existing values, in undefined order within a row.</summary>
        public IEnumerable<(int y, IEnumerable<TNode> cells)> FilledRows()
        {
            var byY = _values.ToLookup(it => it.Key.Y, it => it.Value);
            return GetRowIndices().Select(y => (y, byY[y]));
        }

        /// <summary>Returns the positions and values of a row from left to right. Missing values become <paramref name="defaultValue"/>.</summary>
        public IEnumerable<(Point pos, TNode value)> GetRowTuple(int y, TNode defaultValue)
        {
            return Enumerable.Range(Bounds.Left, Bounds.Width)
                .Select(x => new Point(x, y))
                .Select(p => (p, GetValueOrDefault(p, defaultValue)));
        }

        /// <summary>Returns the positions and values that exist in a row, in undefined order.</summary>
        public IEnumerable<(Point pos, TNode value)> GetRowTuple(int y)
        {
            return _values.Where(p => p.Key.Y == y).Select(t => (t.Key, t.Value));
        }

        /// <summary>Returns the y coordinates of all rows from top to bottom.</summary>
        public IEnumerable<int> GetRowIndices() => Enumerable.Range(Bounds.Top, Bounds.Height);

        /// <summary>Removes the value at a position, if there is one.</summary>
        public void RemoveAt(Point oldpoint)
        {
            _ = _values.Remove(oldpoint);
        }

        /// <summary>Returns the x coordinates of all columns from left to right.</summary>
        public IEnumerable<int> GetColIndices() => Enumerable.Range(Bounds.Left, Bounds.Width);

        /// <summary>Returns the values of a column from top to bottom. Missing values become <paramref name="defaultValue"/>.</summary>
        public IEnumerable<TNode> GetCol(int x, TNode defaultValue)
        {
            return Enumerable.Range(Bounds.Top, Bounds.Height)
                .Select(y => GetValueOrDefault(new Point(x, y), defaultValue));
        }

        /// <summary>Returns the positions and values that exist in a column, in undefined order.</summary>
        public IEnumerable<(Point pos, TNode value)> GetColTuple(int x)
        {
            return _values.Where(p => p.Key.X == x).Select(t => (t.Key, t.Value));
        }

        /// <summary>Sets the cells of a column, starting at the top bound. Does not stop at the bottom bound.</summary>
        public void SetCol(int x, IEnumerable<TNode> values)
        {
            foreach (var item in values.Index())
            {
                this[x, item.Index + Bounds.Top] = item.Item;
            }
        }

        /// <summary>Returns all columns from left to right. Missing values become <paramref name="defaultValue"/>.</summary>
        public IEnumerable<(int x, IReadOnlyList<TNode> cells)> AllCols(TNode defaultValue)
        {
            return GetColIndices().Select(x => (x, GetCol(x, defaultValue).ToList() as IReadOnlyList<TNode>));
        }

        /// <summary>Returns all columns from left to right with only the existing values, in undefined order within a column.</summary>
        public IEnumerable<(int x, IEnumerable<TNode> cells)> FilledCols()
        {
            var byX = _values.ToLookup(it => it.Key.X, it => it.Value);
            return GetColIndices().Select(x => (x, byX[x]));
        }

        /// <summary>Returns the positions and values of a column from top to bottom. Missing values become <paramref name="defaultValue"/>.</summary>
        public IEnumerable<(Point pos, TNode value)> GetColTuple(int x, TNode defaultValue)
        {
            return Enumerable.Range(Bounds.Top, Bounds.Height)
                .Select(y => new Point(x, y))
                .Select(p => (p, GetValueOrDefault(p, defaultValue)));
        }

        /// <summary>Removes the values at all positions that match the predicate.</summary>
        public void RemoveWhere(Func<Point, bool> predicate)
        {
            foreach (var item in _values.Keys.Where(predicate).ToList())
            {
                _values.Remove(item);
            }
        }

        /// <summary>Removes all cells with this value.</summary>
        public void RemoveAll(TNode value)
        {
            foreach (var item in _values.Where(kvp => kvp.Value.Equals(value)).ToList())
            {
                _values.Remove(item.Key);
            }
        }

        /// <summary>Moves in a direction while the next cell is within the bounds and matches the predicate. Returns the last matching position. The start must match too.</summary>
        public Point MoveWhile(Direction dir, Point pos, Func<TNode, bool> predicate)
        {
            Debug.Assert(predicate(this[pos]));
            var next = pos.MoveTo(dir);
            while (Contains(next) && predicate(this[next]))
            {
                pos = next;
                next = pos.MoveTo(dir);
            }
            return pos;
        }

        /// <summary>Inserts a row filled with <paramref name="value"/> at <paramref name="y"/> and shifts the rows from there down by one. Gaps in shifted rows are filled too.</summary>
        public void InsertRow(int y, TNode value)
        {
            Bounds = Bounds with { Height = Height + 1 };
            for (var i = Bounds.Bottom - 1; i >= y; i--)
                SetRow(i, GetRow(i - 1, value));
            SetRow(y, Enumerable.Repeat(value, Bounds.Width));
        }

        /// <summary>Inserts <paramref name="num"/> rows without values at <paramref name="y"/> and shifts the rows from there down.</summary>
        public void InsertEmptyRows(int y, int num = 1)
        {
            var moveInterval = new Interval(y, Bounds.Bottom);
            Bounds = Bounds with { Height = Height + num };
            var points = _values.Where(t => moveInterval.Contains(t.Key.Y)).ToList();
            foreach (var (pos, value) in points)
            {
                RemoveAt(pos);
                this[pos.X, pos.Y + num] = value;
            }
        }

        /// <summary>Inserts a column filled with <paramref name="value"/> at <paramref name="x"/> and shifts the columns from there to the right by one. Gaps in shifted columns are filled too.</summary>
        public void InsertCol(int x, TNode value)
        {
            Bounds = Bounds with { Width = Width + 1 };
            for (var i = Bounds.Right - 1; i >= x; i--)
                SetCol(i, GetCol(i - 1, value));
            SetCol(x, Enumerable.Repeat(value, Bounds.Height));
        }

        /// <summary>Inserts <paramref name="num"/> columns without values at <paramref name="x"/> and shifts the columns from there to the right.</summary>
        public void InsertEmptyCols(int x, int num = 1)
        {
            var moveInterval = new Interval(x, Bounds.Right);
            Bounds = Bounds with { Width = Width + num };
            var points = _values.Where(t => moveInterval.Contains(t.Key.X)).ToList();
            foreach (var (pos, value) in points)
            {
                RemoveAt(pos);
                this[pos.X + num, pos.Y] = value;
            }
        }

        private readonly struct EnumWrapper : IEnumerator<(Point pos, TNode value)>
        {
            private readonly IEnumerator<KeyValuePair<Point, TNode>> _enumerator;

            public EnumWrapper(Dictionary<Point, TNode> values) : this()
            {
                this._enumerator = values.GetEnumerator();
            }

            private (Point pos, TNode value) Convert(KeyValuePair<Point, TNode> kvp)
                => (kvp.Key, kvp.Value);

            public (Point pos, TNode value) Current => Convert(_enumerator.Current);
            object? IEnumerator.Current => Current;

            public void Dispose() => _enumerator.Dispose();
            public bool MoveNext() => _enumerator.MoveNext();
            public void Reset() => _enumerator.Reset();
        }

        /// <summary>True if the bounds match and <paramref name="other"/> has the same value at each position of this grid. Extra values in <paramref name="other"/> are ignored; missing ones throw.</summary>
        public bool Equals(FiniteGrid2D<TNode>? other)
        {
            if (other is null || Bounds != other.Bounds)
                return false;

            return Keys.All(p => this[p].Equals(other[p]));
        }

        /// <summary>Same as <see cref="Equals(FiniteGrid2D{TNode})"/>, but false for other types.</summary>
        public override bool Equals(object? obj)
        {
            return obj is FiniteGrid2D<TNode> other && Equals(other);
        }

        /// <summary>Computes a hash from the size and all positions and values.</summary>
        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(Width);
            hash.Add(Height);
            foreach (var (pos, value) in this.OrderBy(kvp => kvp.pos.X).ThenBy(kvp => kvp.pos.Y))
            {
                hash.Add(pos);
                hash.Add(value);
            }
            return hash.ToHashCode();
        }
    }
}
