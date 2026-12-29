// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Collections;
using System.Collections.Generic;
using nanoFramework.TestFramework;

namespace NFUnitTestArray
{
    [TestClass]
    public class UnitTestGenericElementTests
    {
        [TestMethod]
        public void GenericElement_ExactType()
        {
            Holder<int> ints = new Holder<int>(new int[] { 1, 2, 3 });
            Holder<string> strings = new Holder<string>(new string[] { "a", "b" });

            Assert.AreEqual(3, ints[2]);
            Assert.AreEqual("b", strings[1]);
        }

        [TestMethod]
        public void GenericElement_ObjectArrayWithStrings()
        {
            Holder<object> holder = new Holder<object>(new string[] { "a", "b" });

            Assert.AreEqual("a", (string)holder[0]);
            Assert.AreEqual("b", (string)holder[1]);
        }

        [TestMethod]
        public void GenericElement_ObjectArrayWithBoxedValue()
        {
            Holder<object> holder = new Holder<object>(new object[] { 5, "text", null });

            Assert.AreEqual(5, (int)holder[0]);
            Assert.AreEqual("text", (string)holder[1]);
            Assert.IsNull(holder[2]);
        }

        [TestMethod]
        public void GenericElement_BaseArrayWithDerived()
        {
            Derived derived = new Derived();
            Holder<Base> holder = new Holder<Base>(new Derived[] { derived });

            Assert.IsTrue(object.ReferenceEquals(derived, holder[0]));
        }

        [TestMethod]
        public void GenericElement_InterfaceArrayWithImplementation()
        {
            Derived derived = new Derived();
            Holder<IMarker> holder = new Holder<IMarker>(new IMarker[] { derived });

            Assert.IsTrue(object.ReferenceEquals(derived, holder[0]));
        }

        [TestMethod]
        public void GenericElement_StoredThroughCollectionInterface()
        {
            Derived derived = new Derived();
            ICollection<Base> source = (ICollection<Base>)(object)new Derived[] { derived };
            Holder<Base> holder = new Holder<Base>(source);

            Assert.IsTrue(object.ReferenceEquals(derived, holder[0]));
        }

        [TestMethod]
        public void GenericElement_BaseArrayWithGenericDerived()
        {
            GenericDerived<int> derived = new GenericDerived<int>();
            Holder<Base> holder = new Holder<Base>(new Base[] { derived });

            Assert.IsTrue(object.ReferenceEquals(derived, holder[0]));
        }

        [TestMethod]
        public void GenericElement_GenericBaseArrayWithDerived()
        {
            IntBox box = new IntBox();
            Holder<Box<int>> holder = new Holder<Box<int>>(new Box<int>[] { box });

            Assert.IsTrue(object.ReferenceEquals(box, holder[0]));
        }

        [TestMethod]
        public void GenericElement_GenericInterfaceArrayWithImplementation()
        {
            IntSequence sequence = new IntSequence();
            Holder<IEnumerable<int>> holder = new Holder<IEnumerable<int>>(new IEnumerable<int>[] { sequence });

            Assert.IsTrue(object.ReferenceEquals(sequence, holder[0]));
        }

        private interface IMarker
        {
        }

        private class Base
        {
        }

        private class Derived : Base, IMarker
        {
        }

        private class GenericDerived<T> : Base
        {
        }

        private class Box<T>
        {
        }

        private class IntBox : Box<int>
        {
        }

        private class IntSequence : IEnumerable<int>
        {
            public IEnumerator<int> GetEnumerator()
            {
                return null;
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return null;
            }
        }

        private class Holder<T>
        {
            private readonly T[] _items;

            public Holder(IEnumerable<T> source)
            {
                ICollection<T> collection = (ICollection<T>)source;

                _items = new T[collection.Count];
                collection.CopyTo(_items, 0);
            }

            public T this[int index]
            {
                get { return _items[index]; }
            }
        }
    }
}
