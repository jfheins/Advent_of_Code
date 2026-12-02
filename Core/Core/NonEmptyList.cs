using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Core;

public static class NonEmptyList
{
    public static NonEmptyList<T> Create<T>(IEnumerable<T> items) => new(items);
}

/// <summary>A list that always contains at least one item.</summary>
public sealed class NonEmptyList<T> : IList<T>
{
    // Must never be exposed: only the constructors and RemoveAt guard against it being empty.
    private readonly List<T> _items;

    public NonEmptyList(T head)
    {
        _items = [head];
    }

    /// <exception cref="ArgumentException"><paramref name="source"/> is empty.</exception>
    public NonEmptyList(IEnumerable<T> source)
    {
        _items = new List<T>(source);
        if (_items.Count == 0)
            throw new ArgumentException("Source must contain at least one item.", nameof(source));
    }

    public T Head => _items[0];

    /// <summary>All items but the first. Do not modify the list while using the span.</summary>
    public ReadOnlySpan<T> Tail => CollectionsMarshal.AsSpan(_items)[1..];

    public T this[int index]
    {
        get => _items[index];
        set => _items[index] = value;
    }

    public int Count => _items.Count;
    public bool IsReadOnly => false;

    public void Add(T item) => _items.Add(item);

    public void Insert(int index, T item) => _items.Insert(index, item);

    public bool Contains(T item) => _items.Contains(item);

    public int IndexOf(T item) => _items.IndexOf(item);

    public void CopyTo(T[] array, int arrayIndex) => _items.CopyTo(array, arrayIndex);

    /// <exception cref="NotSupportedException">The item is the only one left.</exception>
    public bool Remove(T item)
    {
        var index = IndexOf(item);
        if (index < 0)
            return false;

        RemoveAt(index);
        return true;
    }

    /// <exception cref="NotSupportedException">The item is the only one left.</exception>
    public void RemoveAt(int index)
    {
        if (index == 0 && Count == 1)
            throw new NotSupportedException("Cannot remove the last element!");

        _items.RemoveAt(index);
    }

    /// <exception cref="NotSupportedException">Always, as the list must not become empty.</exception>
    public void Clear() => throw new NotSupportedException("A non-empty list cannot be cleared!");

    public List<T>.Enumerator GetEnumerator() => _items.GetEnumerator();

    IEnumerator<T> IEnumerable<T>.GetEnumerator() => _items.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => _items.GetEnumerator();
}
