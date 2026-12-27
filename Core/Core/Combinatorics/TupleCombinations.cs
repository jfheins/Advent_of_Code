using System;
using System.Collections;
using System.Collections.Generic;

namespace Core.Combinatorics;

public class TupleCombinations2<T> : IEnumerable<ValueTuple<T, T>> where T : notnull
{
    public IReadOnlyList<T> SourceValues { get; }

    public TupleCombinations2(IReadOnlyList<T> sourceValues)
    {
        if (sourceValues.Count < 2)
            throw new InvalidOperationException("Source collection must contain at east 2 elements");

        SourceValues = sourceValues;
    }

    public IEnumerator<(T, T)> GetEnumerator()
    {
        return new Enumerator(SourceValues);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return new Enumerator(SourceValues);
    }

    private struct Enumerator : IEnumerator<ValueTuple<T, T>>
    {
        private readonly IReadOnlyList<T> _values;
        private int _indexA;
        private int _indexB;

        public Enumerator(IReadOnlyList<T> values) : this()
        {
            _values = values;
            _indexA = 0;
            _indexB = 0;
        }

        public (T, T) Current => (_values[_indexA], _values[_indexB]);

        object IEnumerator.Current => Current;

        public void Dispose() { }

        public bool MoveNext()
        {
            if (_indexB < _values.Count - 1)
            {
                _indexB++;
                return true;
            }
            if (_indexA < _values.Count - 2)
            {
                _indexA++;
                _indexB = _indexA + 1;
                return true;
            }
            return false;
        }

        public void Reset()
        {
            _indexA = 0;
            _indexB = 0;
        }
    }
}

public class TupleCombinations3<T> : IEnumerable<ValueTuple<T, T, T>> where T : notnull
{
    public IReadOnlyList<T> SourceValues { get; }

    public TupleCombinations3(IReadOnlyList<T> sourceValues)
    {
        if (sourceValues.Count < 3)
            throw new InvalidOperationException("Source collection must contain at least 3 elements");

        SourceValues = sourceValues;
    }

    public IEnumerator<(T, T, T)> GetEnumerator()
    {
        return new Enumerator(SourceValues);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return new Enumerator(SourceValues);
    }

    private struct Enumerator : IEnumerator<ValueTuple<T, T, T>>
    {
        private readonly IReadOnlyList<T> _values;
        private int _indexA;
        private int _indexB;
        private int _indexC;

        public Enumerator(IReadOnlyList<T> values) : this()
        {
            _values = values;
            _indexA = 0;
            _indexB = 1;
            _indexC = 1;
        }

        public (T, T, T) Current => (_values[_indexA], _values[_indexB], _values[_indexC]);

        object IEnumerator.Current => Current;

        public void Dispose() { }

        public bool MoveNext()
        {
            var maxc = _values.Count - 1;
            var maxb = _values.Count - 2;
            var maxa = _values.Count - 3;

            if (_indexC < maxc)
            {
                _indexC++;
                return true;
            }
            if (_indexB < maxb)
            {
                _indexB++;
                _indexC = _indexB + 1;
                return true;
            }
            if (_indexA < maxa)
            {
                _indexA++;
                _indexB = _indexA + 1;
                _indexC = _indexA + 2;
                return true;
            }
            return false;
        }

        public void Reset()
        {
            _indexA = 0;
            _indexB = 1;
            _indexC = 1;
        }
    }
}
