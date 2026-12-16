// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Collections;
using System.Collections.Generic;
using nanoFramework.TestFramework;

namespace NFUnitTestSystemLib
{
    [TestClass]
    public class UnitTestGenericCastAfterArrayEnumerationTests
    {
        public class Item
        {
        }

        public struct Point
        {
            public int X;
            public int Y;
        }

        public class Holder<T>
        {
            public bool Is(object value)
            {
                return value is T;
            }

            public T As(object value)
            {
                return (T)value;
            }

            public T ThroughLocal(T value)
            {
                T local = default(T);

                for (int i = 0; i < 1; i++)
                {
                    local = value;
                }

                return local;
            }

            public object DefaultLocal()
            {
                T local = default(T);
                object result = null;

                for (int i = 0; i < 1; i++)
                {
                    result = local;
                }

                return result;
            }
        }

        public class Probe
        {
            public int Calls;

            public override bool Equals(object obj)
            {
                Calls++;

                VerifyClassArgument();
                VerifyStructArgument();
                VerifyArrayArgument();
                VerifyOtherTypesAreRejected();

                return true;
            }

            public override int GetHashCode()
            {
                return 0;
            }
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void GenericMethod_WithClassArgument(bool throughGenericCollection)
        {
            EnumerateNumbers(throughGenericCollection);

            VerifyClassArgument();
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void GenericMethod_WithStructArgument(bool throughGenericCollection)
        {
            EnumerateNumbers(throughGenericCollection);

            VerifyStructArgument();
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void GenericMethod_WithArrayArgument(bool throughGenericCollection)
        {
            EnumerateNumbers(throughGenericCollection);

            VerifyArrayArgument();
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void GenericClass_WithClassArgument(bool throughGenericCollection)
        {
            EnumerateNumbers(throughGenericCollection);

            Holder<Item> holder = new Holder<Item>();
            Item item = new Item();

            Assert.IsTrue(holder.Is(item));
            Assert.AreSame(item, holder.As(item));
            Assert.AreSame(item, holder.ThroughLocal(item));
            Assert.IsNull(holder.DefaultLocal());
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void GenericClass_WithStructArgument(bool throughGenericCollection)
        {
            EnumerateNumbers(throughGenericCollection);

            Holder<Point> holder = new Holder<Point>();
            Point point = new Point { X = 3, Y = 4 };

            Assert.IsTrue(holder.Is(point));
            VerifyPoint(holder.As(point));
            VerifyPoint(holder.ThroughLocal(point));
            Assert.IsTrue(holder.DefaultLocal().GetType() == typeof(Point));
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void GenericClass_WithArrayArgument(bool throughGenericCollection)
        {
            EnumerateNumbers(throughGenericCollection);

            Holder<string[]> holder = new Holder<string[]>();
            string[] names = new string[] { "one" };

            Assert.IsTrue(holder.Is(names));
            Assert.AreSame(names, holder.As(names));
            Assert.AreSame(names, holder.ThroughLocal(names));
            Assert.IsNull(holder.DefaultLocal());
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void GenericMethod_WithNullableOfStruct(bool throughGenericCollection)
        {
            EnumerateNumbers(throughGenericCollection);

            Point point = new Point { X = 3, Y = 4 };

            Assert.IsTrue(IsNullableOf<Point>(point));
            Assert.IsFalse(IsNullableOf<Point>(5));
            Assert.IsFalse(IsNullableOf<Point>(null));

            Point? cast = CastToNullable<Point>(point);

            Assert.IsTrue(cast.HasValue);
            VerifyPoint(cast.Value);
            Assert.IsFalse(CastToNullable<Point>(null).HasValue);
            Assert.ThrowsException(typeof(InvalidCastException), () => CastToNullable<Point>(5));

            Point? local = ThroughNullableLocal<Point>(point);

            Assert.IsTrue(local.HasValue);
            VerifyPoint(local.Value);
            Assert.IsFalse(ThroughNullableLocal<Point>(null).HasValue);
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void GenericMethod_CalledFromGenericMethod(bool throughGenericCollection)
        {
            EnumerateNumbers(throughGenericCollection);

            Item item = new Item();
            Point point = new Point { X = 3, Y = 4 };
            string[] names = new string[] { "one" };

            Assert.IsTrue(OuterIsOf<Item>(item));
            Assert.AreSame(item, OuterCastTo<Item>(item));
            Assert.AreSame(item, OuterThroughLocal<Item>(item));

            Assert.IsTrue(OuterIsOf<Point>(point));
            VerifyPoint(OuterCastTo<Point>(point));
            VerifyPoint(OuterThroughLocal<Point>(point));

            Assert.IsTrue(OuterIsOf<string[]>(names));
            Assert.AreSame(names, OuterCastTo<string[]>(names));
            Assert.AreSame(names, OuterThroughLocal<string[]>(names));

            Assert.IsFalse(OuterIsOf<Item>(5));
            Assert.ThrowsException(typeof(InvalidCastException), () => OuterCastTo<Item>(5));
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void GenericMethod_CalledFromEqualsReachedByArrayContains(bool throughGenericCollection)
        {
            EnumerateNumbers(throughGenericCollection);

            Probe probe = new Probe();
            ICollection<Probe> probes = new Probe[] { probe };

            Assert.IsTrue(probes.Contains(new Probe()));
            Assert.AreEqual(1, probe.Calls);
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void GenericMethod_ReturnsCaughtExceptionAsTypeArgument(bool throughGenericCollection)
        {
            EnumerateNumbers(throughGenericCollection);

            ArgumentException thrown = new ArgumentException();

            ArgumentException caught = CaptureException<ArgumentException>(() => throw thrown);

            Assert.AreSame(thrown, caught);
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void GenericMethod_RejectsOtherTypes(bool throughGenericCollection)
        {
            EnumerateNumbers(throughGenericCollection);

            VerifyOtherTypesAreRejected();
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void GenericClass_RejectsOtherTypes(bool throughGenericCollection)
        {
            EnumerateNumbers(throughGenericCollection);

            Assert.IsFalse(new Holder<Item>().Is(5));
            Assert.IsFalse(new Holder<Item>().Is("text"));
            Assert.IsFalse(new Holder<Point>().Is(5));
            Assert.IsFalse(new Holder<string[]>().Is(5));
            Assert.ThrowsException(typeof(InvalidCastException), () => new Holder<Item>().As(5));
            Assert.ThrowsException(typeof(InvalidCastException), () => new Holder<Item>().As("text"));
            Assert.ThrowsException(typeof(InvalidCastException), () => new Holder<Point>().As(5));
            Assert.ThrowsException(typeof(InvalidCastException), () => new Holder<string[]>().As(5));
        }

        private static void EnumerateNumbers(bool throughGenericCollection)
        {
            int[] numbers = new int[] { 1, 2, 3 };
            int sum = 0;

            if (throughGenericCollection)
            {
                ICollection<int> collection = numbers;

                foreach (int number in collection)
                {
                    sum += number;
                }
            }
            else
            {
                ICollection collection = numbers;
                IEnumerator enumerator = collection.GetEnumerator();

                while (enumerator.MoveNext())
                {
                    sum += (int)enumerator.Current;
                }
            }

            Assert.AreEqual(6, sum);
        }

        private static void VerifyClassArgument()
        {
            Item item = new Item();

            Assert.IsTrue(IsOf<Item>(item));
            Assert.AreSame(item, CastTo<Item>(item));
            Assert.AreSame(item, ThroughLocal<Item>(item));
            Assert.IsNull(DefaultLocal<Item>());
        }

        private static void VerifyStructArgument()
        {
            Point point = new Point { X = 3, Y = 4 };

            Assert.IsTrue(IsOf<Point>(point));
            VerifyPoint(CastTo<Point>(point));
            VerifyPoint(ThroughLocal<Point>(point));
            Assert.IsTrue(DefaultLocal<Point>().GetType() == typeof(Point));
        }

        private static void VerifyArrayArgument()
        {
            string[] names = new string[] { "one" };

            Assert.IsTrue(IsOf<string[]>(names));
            Assert.AreSame(names, CastTo<string[]>(names));
            Assert.AreSame(names, ThroughLocal<string[]>(names));
            Assert.IsNull(DefaultLocal<string[]>());
        }

        private static void VerifyOtherTypesAreRejected()
        {
            Assert.IsFalse(IsOf<Item>(5));
            Assert.IsFalse(IsOf<Item>("text"));
            Assert.IsFalse(IsOf<Point>(5));
            Assert.IsFalse(IsOf<string[]>(5));
            Assert.IsFalse(IsOf<ArgumentException>(new InvalidOperationException()));
            Assert.ThrowsException(typeof(InvalidCastException), () => CastTo<Item>(5));
            Assert.ThrowsException(typeof(InvalidCastException), () => CastTo<Item>("text"));
            Assert.ThrowsException(typeof(InvalidCastException), () => CastTo<Point>(5));
            Assert.ThrowsException(typeof(InvalidCastException), () => CastTo<string[]>(5));
            Assert.ThrowsException(typeof(InvalidCastException), () => CastTo<ArgumentException>(new InvalidOperationException()));
        }

        private static void VerifyPoint(Point point)
        {
            Assert.AreEqual(3, point.X);
            Assert.AreEqual(4, point.Y);
        }

        private static bool IsOf<T>(object value)
        {
            return value is T;
        }

        private static T CastTo<T>(object value)
        {
            return (T)value;
        }

        // The loops keep the local in Release builds.
        private static T ThroughLocal<T>(T value)
        {
            T local = default(T);

            for (int i = 0; i < 1; i++)
            {
                local = value;
            }

            return local;
        }

        private static object DefaultLocal<T>()
        {
            T local = default(T);
            object result = null;

            for (int i = 0; i < 1; i++)
            {
                result = local;
            }

            return result;
        }

        private static bool IsNullableOf<T>(object value) where T : struct
        {
            return value is T?;
        }

        private static T? CastToNullable<T>(object value) where T : struct
        {
            return (T?)value;
        }

        private static T? ThroughNullableLocal<T>(T? value) where T : struct
        {
            T? local = null;

            for (int i = 0; i < 1; i++)
            {
                local = value;
            }

            return local;
        }

        private static bool OuterIsOf<T>(object value)
        {
            return IsOf<T>(value);
        }

        private static T OuterCastTo<T>(object value)
        {
            return CastTo<T>(value);
        }

        private static T OuterThroughLocal<T>(T value)
        {
            return ThroughLocal<T>(value);
        }

        private static TException CaptureException<TException>(Action action) where TException : Exception
        {
            try
            {
                action();
            }
            catch (Exception exception)
            {
                Assert.IsTrue(exception.GetType() == typeof(TException));

                return (TException)exception;
            }

            return null;
        }
    }
}
