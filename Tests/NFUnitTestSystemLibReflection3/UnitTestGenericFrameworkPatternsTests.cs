// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Collections;
using System.Collections.Generic;
using nanoFramework.TestFramework;

namespace NFUnitTestSystemLib
{
    [TestClass]
    public class UnitTestGenericFrameworkPatternsTests
    {
        public class SameAssemblyException : Exception
        {
            public SameAssemblyException(string message)
                : base(message)
            {
            }
        }

        public class ThrowingStaticConstructor<T>
        {
            public static int Value = Fail();

            private static int Fail()
            {
                throw new SameAssemblyException("static constructor");
            }
        }

        public class Source<T> : IEnumerable<T>
        {
            private readonly T[] _items;

            public Source(T[] items)
            {
                _items = items;
            }

            public IEnumerator<T> GetEnumerator()
            {
                return new Cursor(_items);
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }

            private sealed class Cursor : IEnumerator<T>
            {
                private readonly T[] _items;
                private int _index = -1;

                public Cursor(T[] items)
                {
                    _items = items;
                }

                public T Current
                {
                    get { return _items[_index]; }
                }

                object IEnumerator.Current
                {
                    get { return Current; }
                }

                public bool MoveNext()
                {
                    _index++;

                    return _index < _items.Length;
                }

                public void Reset()
                {
                    _index = -1;
                }

                public void Dispose()
                {
                }
            }
        }

        [TestMethod]
        public void NullableTypeArgument_IsBoxedAndCompared()
        {
            object some = Box<int?>(5);
            object none = Box<int?>(null);

            Assert.IsTrue(some is int);
            Assert.AreEqual(5, (int)some);
            Assert.IsNull(none);

            Assert.IsTrue(object.Equals(some, Box<int?>(5)));
            Assert.IsFalse(object.Equals(some, Box<int?>(6)));
            Assert.IsFalse(object.Equals(some, none));
            Assert.IsTrue(object.Equals(none, Box<int?>(null)));

            Assert.IsTrue(AreEqual<int?>(1, 1));
            Assert.IsTrue(AreEqual<int?>(null, null));
            Assert.IsFalse(AreEqual<int?>(1, null));
            Assert.IsFalse(AreEqual<int?>(null, 1));
            Assert.IsFalse(AreEqual<int?>(1, 2));
        }

        [TestMethod]
        public void Array_IsEnumerableOfElement_InGenericMethod()
        {
            int[] numbers = new int[] { 1, 2, 3 };
            IEnumerable<int> direct = numbers;

            Assert.AreEqual(3, Count(direct));
            Assert.AreEqual(3, CountOf<int>(numbers));
            Assert.IsTrue(IsEnumerableOf<int>(numbers));
            Assert.IsFalse(IsEnumerableOf<string>(numbers));
            Assert.IsNotNull(AsEnumerableOf<int>(numbers));
            Assert.IsNull(AsEnumerableOf<string>(numbers));
            Assert.AreEqual(2, CountOf<string>(new string[] { "a", "b" }));
            Assert.AreEqual(6, Sum(direct));
            Assert.AreEqual("ab", Join(new string[] { "a", "b" }));
        }

        [TestMethod]
        public void UserEnumerable_IsIteratedInGenericMethod()
        {
            Assert.AreEqual(3, Count(new Source<int>(new int[] { 1, 2, 3 })));
            Assert.AreEqual(0, Count(new Source<string>(new string[0])));
            Assert.AreEqual(6, Sum(new Source<int>(new int[] { 1, 2, 3 })));
            Assert.AreEqual("ab", Join(new Source<string>(new string[] { "a", "b" })));
            Assert.AreEqual(2, CountOf<string>(new Source<string>(new string[] { "a", "b" })));
        }

        [TestMethod]
        public void TypeParameter_BoundToExceptionOfSameAssembly_IsCast()
        {
            SameAssemblyException thrown = new SameAssemblyException("same");

            Assert.IsTrue(object.ReferenceEquals(thrown, Capture<SameAssemblyException>(() => { throw thrown; })));
            Assert.IsTrue(object.ReferenceEquals(thrown, Capture<Exception>(() => { throw thrown; })));
            Assert.IsTrue(object.ReferenceEquals(thrown, CastTo<SameAssemblyException>(thrown)));
            Assert.IsTrue(object.ReferenceEquals(thrown, CastTo<SameAssemblyException>((object)thrown)));
            Assert.IsTrue(IsOf<SameAssemblyException>(thrown));
            Assert.IsFalse(IsOf<SameAssemblyException>(new ArgumentException()));

            ArgumentException other = new ArgumentException("other");

            Assert.IsTrue(object.ReferenceEquals(other, Capture<ArgumentException>(() => { throw other; })));
            Assert.ThrowsException(
                typeof(InvalidCastException),
                () => CastTo<SameAssemblyException>(other));
        }

        [TestMethod]
        public void ExceptionFromSharedHelper_IsCaughtByCaller()
        {
            Assert.ThrowsException(typeof(SameAssemblyException), () => Run<Exception>(null));
            Assert.ThrowsException(typeof(SameAssemblyException), () => Run<SameAssemblyException>(null));
            Assert.ThrowsException(typeof(SameAssemblyException), () => Run<ArgumentException>(null));

            bool caught = false;

            try
            {
                Run<Exception>(null);
            }
            catch (SameAssemblyException)
            {
                caught = true;
            }

            Assert.IsTrue(caught);
        }

        [TestMethod]
        public void StaticConstructorThrowingAtTryStart_IsCaughtByTheTry()
        {
            Assert.IsTrue(ReadFailsInTry<string>());
        }

        [TestMethod]
        public void Run_NonNullAction_CatchesTypeParameterOnly()
        {
            Run<ArgumentException>(() => { throw new ArgumentException("x"); });
            Run<Exception>(() => { throw new SameAssemblyException("y"); });

            Assert.ThrowsException(
                typeof(InvalidOperationException),
                () => Run<ArgumentException>(() => { throw new InvalidOperationException(); }));
        }

        [TestMethod]
        public void ExceptionFromHelperBeforeTry_DoesNotRunFinally()
        {
            _finallyRuns = 0;

            Assert.ThrowsException(typeof(SameAssemblyException), () => RunWithFinally(null));
            Assert.AreEqual(0, _finallyRuns);

            RunWithFinally(() => { });
            Assert.AreEqual(1, _finallyRuns);
        }

        private static object Box<T>(T value)
        {
            object boxed = value;

            return boxed;
        }

        private static bool AreEqual<T>(T expected, T actual)
        {
            return object.Equals(expected, actual);
        }

        private static int Count<T>(IEnumerable<T> source)
        {
            int count = 0;

            foreach (T item in source)
            {
                count++;
            }

            return count;
        }

        private static int CountOf<T>(object source)
        {
            return Count((IEnumerable<T>)source);
        }

        private static bool IsEnumerableOf<T>(object source)
        {
            return source is IEnumerable<T>;
        }

        private static IEnumerable<T> AsEnumerableOf<T>(object source)
        {
            return source as IEnumerable<T>;
        }

        private static int Sum(IEnumerable<int> source)
        {
            int sum = 0;

            foreach (int item in source)
            {
                sum += item;
            }

            return sum;
        }

        private static string Join(IEnumerable<string> source)
        {
            string result = string.Empty;

            foreach (string item in source)
            {
                result += item;
            }

            return result;
        }

        private static T Capture<T>(Action action)
            where T : Exception
        {
            try
            {
                action();
            }
            catch (Exception exception)
            {
                if (exception is T)
                {
                    return (T)exception;
                }

                throw;
            }

            throw new InvalidOperationException();
        }

        private static T CastTo<T>(object value)
        {
            return (T)value;
        }

        private static bool IsOf<T>(object value)
        {
            return value is T;
        }

        private static void Run<T>(Action action)
            where T : Exception
        {
            EnsureNotNull(action);

            try
            {
                action();
            }
            catch (T)
            {
            }
        }

        private static bool ReadFailsInTry<T>()
        {
            try
            {
                _sink = ThrowingStaticConstructor<T>.Value;
            }
            catch (Exception)
            {
                return true;
            }

            return false;
        }

        private static int _sink;

        private static int _finallyRuns;

        private static void RunWithFinally(Action action)
        {
            EnsureNotNull(action);

            try
            {
                action();
            }
            finally
            {
                _finallyRuns++;
            }
        }

        private static void EnsureNotNull(Action action)
        {
            if (action == null)
            {
                throw new SameAssemblyException("action");
            }
        }
    }
}
