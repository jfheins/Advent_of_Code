using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Core.Combinatorics
{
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
            private readonly IReadOnlyList<T> values;
            private int IndexA;
            private int IndexB;

            public Enumerator(IReadOnlyList<T> values) : this()
            {
                this.values = values;
                IndexA = 0;
                IndexB = 0;
            }

            public (T, T) Current => (values[IndexA], values[IndexB]);

            object IEnumerator.Current => Current;

            public void Dispose() { }

            public bool MoveNext()
            {
                if (IndexB < values.Count - 1)
                {
                    IndexB++;
                    return true;
                }
                else if (IndexA < values.Count - 2)
                {
                    IndexA++;
                    IndexB = IndexA + 1;
                    return true;
                }
                return false;
            }

            public void Reset()
            {
                IndexA = 0;
                IndexB = 0;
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
            private readonly IReadOnlyList<T> values;
            private int IndexA;
            private int IndexB;
            private int IndexC;

            public Enumerator(IReadOnlyList<T> values) : this()
            {
                this.values = values;
                IndexA = 0;
                IndexB = 1;
                IndexC = 1;
            }

            public (T, T, T) Current => (values[IndexA], values[IndexB], values[IndexC]);

            object IEnumerator.Current => Current;

            public void Dispose() { }

            public bool MoveNext()
            {
                var maxc = values.Count - 1;
                var maxb = values.Count - 2;
                var maxa = values.Count - 3;

                if (IndexC < maxc)
                {
                    IndexC++;
                    return true;
                }
                else if (IndexB < maxb)
                {
                    IndexB++;
                    IndexC = IndexB + 1;
                    return true;
                }
                else if (IndexA < maxa)
                {
                    IndexA++;
                    IndexB = IndexA + 1;
                    IndexC = IndexA + 2;
                    return true;
                }
                return false;
            }

            public void Reset()
            {
                IndexA = 0;
                IndexB = 1;
                IndexC = 1;
            }
        }
    }
}
