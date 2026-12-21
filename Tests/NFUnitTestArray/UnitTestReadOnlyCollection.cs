// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using nanoFramework.TestFramework;

namespace NFUnitTestArray
{
    [TestClass]
    public class UnitTestArrayGenericInterfaces
    {
        [TestMethod]
        public void ArrayAsIList()
        {
            int[] array = new int[] { 1, 2, 3 };
            object boxed = array;
            Assert.IsTrue(boxed is IList<int>);

            IList<int> list = (IList<int>)boxed;
            Assert.AreEqual(3, list.Count);
            Assert.AreEqual(2, list[1]);
            Assert.AreEqual(2, list.IndexOf(3));
            Assert.IsTrue(list.Contains(1));
            Assert.IsTrue(list.IsReadOnly);

            list[0] = 7;
            Assert.AreEqual(7, array[0]);

            Assert.ThrowsException(typeof(NotSupportedException), () => { list.Add(4); });
            Assert.ThrowsException(typeof(NotSupportedException), () => { list.Insert(0, 4); });
            Assert.ThrowsException(typeof(NotSupportedException), () => { list.RemoveAt(0); });

            int sum = 0;

            foreach (int item in list)
            {
                sum += item;
            }

            Assert.AreEqual(12, sum);
        }

        [TestMethod]
        public void ArrayAsReadOnlyInterfaces()
        {
            object boxed = new string[] { "a", "b" };
            Assert.IsTrue(boxed is IReadOnlyCollection<string>);
            Assert.IsTrue(boxed is IReadOnlyList<string>);
            Assert.IsTrue(boxed is IReadOnlyList<object>);
            Assert.IsFalse(boxed is IReadOnlyList<int>);

            IReadOnlyCollection<string> collection = (IReadOnlyCollection<string>)boxed;
            Assert.AreEqual(2, collection.Count);

            IReadOnlyList<object> covariant = (IReadOnlyList<object>)boxed;
            Assert.AreEqual("b", (string)covariant[1]);
            Assert.AreEqual(2, covariant.Count);
        }

        [TestMethod]
        public void ArrayInterfacesByReflection()
        {
            Assert.IsTrue(typeof(IList<int>).IsAssignableFrom(typeof(int[])));
            Assert.IsTrue(typeof(IReadOnlyCollection<int>).IsAssignableFrom(typeof(int[])));
            Assert.IsTrue(typeof(IReadOnlyList<int>).IsAssignableFrom(typeof(int[])));
            Assert.IsFalse(typeof(IList<string>).IsAssignableFrom(typeof(int[])));
            Assert.AreEqual(1, Count(typeof(int[]).GetInterfaces(), typeof(IList<int>)));
            Assert.AreEqual(1, Count(typeof(int[]).GetInterfaces(), typeof(IReadOnlyList<int>)));
        }

        private static int Count(Type[] types, Type type)
        {
            int count = 0;

            foreach (Type item in types)
            {
                if (item == type)
                {
                    count++;
                }
            }

            return count;
        }
    }

    [TestClass]
    public class UnitTestReadOnlyCollection
    {
        private class Derived : ReadOnlyCollection<int>
        {
            public Derived(IList<int> list) : base(list)
            {
            }

            public IList<int> Wrapped => Items;
        }

        [TestMethod]
        public void NullListThrows()
        {
            Assert.ThrowsException(typeof(ArgumentNullException), () => { Assert.IsNotNull(new ReadOnlyCollection<int>(null)); });
        }

        [TestMethod]
        public void WrapsTheList()
        {
            int[] array = new int[] { 1, 2, 3 };
            Derived collection = new Derived(array);
            Assert.AreSame(array, collection.Wrapped);
            Assert.AreEqual(3, collection.Count);

            array[1] = 9;
            Assert.AreEqual(9, collection[1]);
            Assert.AreEqual(1, collection.IndexOf(9));
            Assert.AreEqual(-1, collection.IndexOf(2));
            Assert.IsTrue(collection.Contains(3));
            Assert.IsFalse(collection.Contains(2));

            int sum = 0;

            foreach (int item in collection)
            {
                sum += item;
            }

            foreach (object item in (IEnumerable)collection)
            {
                sum += (int)item;
            }

            Assert.AreEqual(26, sum);

            int[] target = new int[4];
            collection.CopyTo(target, 1);
            Assert.AreEqual(0, target[0]);
            Assert.AreEqual(3, target[3]);
            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () => { Assert.AreEqual(0, new ReadOnlyCollection<int>(new int[0])[0]); });
        }

        [TestMethod]
        public void GenericMutatorsThrow()
        {
            int[] array = new int[] { 1 };
            ReadOnlyCollection<int> collection = new ReadOnlyCollection<int>(array);
            IList<int> list = collection;

            Assert.IsTrue(list.IsReadOnly);
            Assert.AreEqual(1, list[0]);
            Assert.ThrowsException(typeof(NotSupportedException), () => { list[0] = 2; });
            Assert.ThrowsException(typeof(NotSupportedException), () => { list.Add(2); });
            Assert.ThrowsException(typeof(NotSupportedException), () => { list.Clear(); });
            Assert.ThrowsException(typeof(NotSupportedException), () => { list.Insert(0, 2); });
            Assert.ThrowsException(typeof(NotSupportedException), () => { Assert.IsTrue(list.Remove(1)); });
            Assert.ThrowsException(typeof(NotSupportedException), () => { list.RemoveAt(0); });
            Assert.AreEqual(1, array[0]);
        }

        [TestMethod]
        public void NonGenericList()
        {
            int[] array = new int[] { 1, 2 };
            IList list = new ReadOnlyCollection<int>(array);

            Assert.IsTrue(list.IsReadOnly);
            Assert.IsTrue(list.IsFixedSize);
            Assert.IsFalse(list.IsSynchronized);
            Assert.AreSame(array.SyncRoot, list.SyncRoot);
            Assert.AreEqual(2, list.Count);
            Assert.AreEqual(2, (int)list[1]);
            Assert.IsTrue(list.Contains(2));
            Assert.IsFalse(list.Contains("2"));
            Assert.IsFalse(list.Contains(null));
            Assert.AreEqual(1, list.IndexOf(2));
            Assert.AreEqual(-1, list.IndexOf("2"));
            Assert.AreEqual(-1, list.IndexOf(null));
            Assert.ThrowsException(typeof(NotSupportedException), () => { list[0] = 2; });
            Assert.ThrowsException(typeof(NotSupportedException), () => { Assert.AreEqual(0, list.Add(2)); });
            Assert.ThrowsException(typeof(NotSupportedException), () => { list.Clear(); });
            Assert.ThrowsException(typeof(NotSupportedException), () => { list.Insert(0, 2); });
            Assert.ThrowsException(typeof(NotSupportedException), () => { list.Remove(1); });
            Assert.ThrowsException(typeof(NotSupportedException), () => { list.RemoveAt(0); });

            IList strings = new ReadOnlyCollection<string>(new string[] { "a", null });
            Assert.IsTrue(strings.Contains(null));
            Assert.AreEqual(1, strings.IndexOf(null));
        }

        [TestMethod]
        public void NonGenericCopyTo()
        {
            ICollection numbers = new ReadOnlyCollection<int>(new int[] { 1, 2 });

            int[] ints = new int[3];
            numbers.CopyTo(ints, 1);
            Assert.AreEqual(2, ints[2]);

            object[] objects = new object[2];
            numbers.CopyTo(objects, 0);
            Assert.AreEqual(2, (int)objects[1]);

            Assert.ThrowsException(typeof(ArgumentNullException), () => { numbers.CopyTo(null, 0); });
            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () => { numbers.CopyTo(new int[2], -1); });
            Assert.ThrowsException(typeof(ArgumentException), () => { numbers.CopyTo(new int[2], 1); });
            Assert.ThrowsException(typeof(ArgumentException), () => { numbers.CopyTo(new string[2], 0); });

            ICollection names = new ReadOnlyCollection<object>(new object[] { "a", 1 });
            Assert.ThrowsException(typeof(InvalidCastException), () => { names.CopyTo(new string[2], 0); });
        }

        [TestMethod]
        public void NonGenericCopyToElementType()
        {
            ICollection empty = new ReadOnlyCollection<string>(new string[0]);
            Assert.ThrowsException(typeof(ArgumentException), () => { empty.CopyTo(new Exception[0], 0); });
            Assert.ThrowsException(typeof(ArgumentException), () => { empty.CopyTo(new int[0], 0); });

            ICollection nulls = new ReadOnlyCollection<string>(new string[] { null });
            Assert.ThrowsException(typeof(ArgumentException), () => { nulls.CopyTo(new Exception[1], 0); });

            ICollection numbers = new ReadOnlyCollection<int>(new int[0]);
            Assert.ThrowsException(typeof(ArgumentException), () => { numbers.CopyTo(new string[0], 0); });

            // unrelated elements, related element types
            IComparable[] comparables = new IComparable[1];
            new ReadOnlyCollectionCopy<string>("a").CopyTo(comparables, 0);
            Assert.AreEqual("a", (string)comparables[0]);

            ValueType[] values = new ValueType[1];
            new ReadOnlyCollectionCopy<int>(5).CopyTo(values, 0);
            Assert.AreEqual(5, (int)values[0]);

            Exception[] bases = new Exception[1];
            ArgumentException derived = new ArgumentException();
            new ReadOnlyCollectionCopy<ArgumentException>(derived).CopyTo(bases, 0);
            Assert.AreSame(derived, bases[0]);

            ArgumentException[] narrowed = new ArgumentException[1];
            new ReadOnlyCollectionCopy<Exception>(derived).CopyTo(narrowed, 0);
            Assert.AreSame(derived, narrowed[0]);
            Assert.ThrowsException(typeof(InvalidCastException), () => { new ReadOnlyCollectionCopy<Exception>(new Exception()).CopyTo(narrowed, 0); });
        }

        private class ReadOnlyCollectionCopy<T>
        {
            private readonly ICollection _collection;

            public ReadOnlyCollectionCopy(T item)
            {
                _collection = new ReadOnlyCollection<T>(new T[] { item });
            }

            public void CopyTo(Array array, int index) => _collection.CopyTo(array, index);
        }

        [TestMethod]
        public void DerivedElements()
        {
            Exception[] array = new Exception[] { new ArgumentException() };
            IList<Exception> list = array;
            Assert.IsTrue(list[0] is ArgumentException);

            ReadOnlyCollection<Exception> collection = new ReadOnlyCollection<Exception>(array);
            Assert.IsTrue(collection[0] is ArgumentException);
        }

        [TestMethod]
        public void AsInterfaces()
        {
            object collection = new ReadOnlyCollection<string>(new string[] { "a" });

            Assert.IsTrue(collection is IList<string>);
            Assert.IsTrue(collection is ICollection<string>);
            Assert.IsTrue(collection is IList);
            Assert.IsTrue(collection is IReadOnlyList<string>);
            Assert.IsTrue(collection is IReadOnlyCollection<object>);

            IReadOnlyList<object> covariant = (IReadOnlyList<object>)collection;
            Assert.AreEqual(1, covariant.Count);
            Assert.AreEqual("a", (string)covariant[0]);
        }
    }
}
