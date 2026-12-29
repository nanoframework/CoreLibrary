// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Collections.Generic;

namespace System.Collections.ObjectModel
{
    /// <summary>
    /// Provides the base class for a generic read-only collection.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    public class ReadOnlyCollection<T> : IList<T>, IList, IReadOnlyList<T>
    {
        private readonly IList<T> _list;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReadOnlyCollection{T}"/> class that is a read-only wrapper around the specified list.
        /// </summary>
        /// <param name="list">The list to wrap.</param>
        /// <exception cref="ArgumentNullException"><paramref name="list"/> is <see langword="null"/>.</exception>
        public ReadOnlyCollection(IList<T> list)
        {
            if (list == null)
            {
                throw new ArgumentNullException();
            }

            _list = list;
        }

        /// <summary>
        /// Gets the number of elements contained in the <see cref="ReadOnlyCollection{T}"/>.
        /// </summary>
        public int Count => _list.Count;

        /// <summary>
        /// Gets the element at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index of the element to get.</param>
        public T this[int index] => _list[index];

        /// <summary>
        /// Returns the list that the <see cref="ReadOnlyCollection{T}"/> wraps.
        /// </summary>
        protected IList<T> Items => _list;

        /// <summary>
        /// Determines whether an element is in the <see cref="ReadOnlyCollection{T}"/>.
        /// </summary>
        /// <param name="value">The object to locate.</param>
        /// <returns><see langword="true"/> if <paramref name="value"/> is found; otherwise, <see langword="false"/>.</returns>
        public bool Contains(T value) => _list.Contains(value);

        /// <summary>
        /// Copies the entire <see cref="ReadOnlyCollection{T}"/> to an array, starting at the specified index of the target array.
        /// </summary>
        /// <param name="array">The destination array.</param>
        /// <param name="index">The zero-based index in <paramref name="array"/> at which copying begins.</param>
        public void CopyTo(T[] array, int index) => _list.CopyTo(array, index);

        /// <summary>
        /// Returns an enumerator that iterates through the <see cref="ReadOnlyCollection{T}"/>.
        /// </summary>
        /// <returns>An enumerator for the collection.</returns>
        public IEnumerator<T> GetEnumerator() => _list.GetEnumerator();

        /// <summary>
        /// Searches for the specified object and returns the zero-based index of the first occurrence.
        /// </summary>
        /// <param name="value">The object to locate.</param>
        /// <returns>The zero-based index of the first occurrence of <paramref name="value"/>, if found; otherwise, -1.</returns>
        public int IndexOf(T value) => _list.IndexOf(value);

        IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable)_list).GetEnumerator();

        bool ICollection<T>.IsReadOnly => true;

        T IList<T>.this[int index]
        {
            get => _list[index];
            set => throw new NotSupportedException();
        }

        void ICollection<T>.Add(T item) => throw new NotSupportedException();

        void ICollection<T>.Clear() => throw new NotSupportedException();

        bool ICollection<T>.Remove(T item) => throw new NotSupportedException();

        void IList<T>.Insert(int index, T item) => throw new NotSupportedException();

        void IList<T>.RemoveAt(int index) => throw new NotSupportedException();

        bool ICollection.IsSynchronized => false;

        object ICollection.SyncRoot => _list is ICollection collection ? collection.SyncRoot : this;

        void ICollection.CopyTo(Array array, int index)
        {
            if (array == null)
            {
                throw new ArgumentNullException();
            }

            if (index < 0)
            {
                throw new ArgumentOutOfRangeException();
            }

            int count = _list.Count;

            if (array.Length - index < count)
            {
                throw new ArgumentException();
            }

            if (array is T[] items)
            {
                _list.CopyTo(items, index);
                return;
            }

            Type targetType = array.GetType().GetElementType();
            Type sourceType = typeof(T);

            // also for an empty collection or null elements, which copy without a type check
            if (!(targetType.IsAssignableFrom(sourceType) || sourceType.IsAssignableFrom(targetType)))
            {
                throw new ArgumentException();
            }

            object[] objects = array as object[];

            if (objects == null)
            {
                throw new ArgumentException();
            }

            try
            {
                for (int i = 0; i < count; i++)
                {
                    objects[index++] = _list[i];
                }
            }
            catch (ArrayTypeMismatchException)
            {
                throw new ArgumentException();
            }
        }

        bool IList.IsFixedSize => true;

        bool IList.IsReadOnly => true;

        object IList.this[int index]
        {
            get => _list[index];
            set => throw new NotSupportedException();
        }

        int IList.Add(object value) => throw new NotSupportedException();

        void IList.Clear() => throw new NotSupportedException();

        bool IList.Contains(object value) => IsCompatibleObject(value) && _list.Contains((T)value);

        int IList.IndexOf(object value) => IsCompatibleObject(value) ? _list.IndexOf((T)value) : -1;

        void IList.Insert(int index, object value) => throw new NotSupportedException();

        void IList.Remove(object value) => throw new NotSupportedException();

        void IList.RemoveAt(int index) => throw new NotSupportedException();

        private static bool IsCompatibleObject(object value) => value is T || (value == null && default(T) == null);
    }
}
