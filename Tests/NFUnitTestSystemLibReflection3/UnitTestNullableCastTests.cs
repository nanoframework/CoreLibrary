// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using nanoFramework.TestFramework;

namespace NFUnitTestSystemLib
{
    // Expected values are the rules for boxed values and nullable types, checked on .NET 10.
    [TestClass]
    public class UnitTestNullableCastTests
    {
        public struct Point
        {
            public int X;
            public string Name;
        }

        public struct Pair<T>
        {
            public T Value;
        }

        public enum Color
        {
            Red,
            Green
        }

        public class Holder<T>
        {
            public bool Is(object value)
            {
                return value is T;
            }

            public T Cast(object value)
            {
                return (T)value;
            }

            public object Box(T value)
            {
                return value;
            }
        }

        [TestMethod]
        public void BoxedStruct_IsItsNullable()
        {
            object boxed = NewPoint();

            Assert.IsTrue(boxed is Point?);

            Point? point = (Point?)boxed;

            Assert.IsTrue(point.HasValue);
            Assert.AreEqual(3, point.Value.X);
            Assert.AreEqual("p", point.Value.Name);
            Assert.IsTrue((boxed as Point?).HasValue);

            Point copy = point.Value;
            copy.X = 10;

            Assert.AreEqual(10, copy.X);
            Assert.AreEqual(3, ((Point)boxed).X);
        }

        [TestMethod]
        public void BoxedValue_OfAnotherType_IsNotTheNullable()
        {
            object seven = 7;
            object text = "text";

            Assert.IsFalse(seven is Point?);
            Assert.IsFalse((seven as Point?).HasValue);
            Assert.IsFalse(seven is long?);
            Assert.IsFalse(text is int?);
            Assert.ThrowsException(typeof(InvalidCastException), () => Assert.IsTrue(((Point?)seven).HasValue));
            Assert.ThrowsException(typeof(InvalidCastException), () => Assert.IsTrue(((long?)seven).HasValue));
            Assert.ThrowsException(typeof(InvalidCastException), () => Assert.IsTrue(((int?)text).HasValue));
        }

        [TestMethod]
        public void BoxedPrimitive_IsItsNullable()
        {
            object seven = 7;

            Assert.IsTrue(seven is int?);
            Assert.AreEqual(7, ((int?)seven).Value);
        }

        [TestMethod]
        public void BoxedEnum_IsNotTheNullableOfItsUnderlyingType()
        {
            object color = Color.Green;
            object one = 1;

            Assert.IsTrue(color is Color?);
            Assert.AreEqual((int)Color.Green, (int)((Color?)color).Value);
            Assert.IsFalse(color is int?);
            Assert.IsFalse(one is Color?);
            Assert.ThrowsException(typeof(InvalidCastException), () => Assert.IsTrue(((int?)color).HasValue));
            Assert.ThrowsException(typeof(InvalidCastException), () => Assert.IsTrue(((Color?)one).HasValue));
        }

        [TestMethod]
        public void Null_UnboxesToANullableWithoutValue()
        {
            object value = null;

            Assert.IsFalse(value is int?);
            Assert.IsFalse(value is Point?);
            Assert.IsFalse(((int?)value).HasValue);
            Assert.IsFalse(((Point?)value).HasValue);
            Assert.IsFalse((value as int?).HasValue);
        }

        [TestMethod]
        public void NullableOfMethodTypeParameter_IsChecked()
        {
            object point = NewPoint();
            object seven = 7;

            Assert.IsTrue(IsNullableOf<Point>(point));
            Assert.IsTrue(IsNullableOf<int>(seven));
            Assert.IsFalse(IsNullableOf<int>(point));
            Assert.IsFalse(IsNullableOf<Point>(seven));
            Assert.IsFalse(IsNullableOf<int>(null));
            Assert.AreEqual(3, CastToNullable<Point>(point).Value.X);
            Assert.AreEqual(7, CastToNullable<int>(seven).Value);
            Assert.IsFalse(CastToNullable<int>(null).HasValue);
            Assert.IsFalse(CastToNullable<Point>(null).HasValue);
            Assert.AreEqual(7, AsNullable<int>(seven).Value);
            Assert.IsFalse(AsNullable<int>(point).HasValue);
            Assert.ThrowsException(typeof(InvalidCastException), () => CastToNullable<Point>(7));
        }

        [TestMethod]
        public void MethodTypeParameter_BoundToNullable_IsChecked()
        {
            object seven = 7;

            Assert.IsTrue(IsOf<int?>(seven));
            Assert.IsFalse(IsOf<int?>("text"));
            Assert.IsFalse(IsOf<int?>(null));
            Assert.IsTrue(IsOf<Point?>(NewPoint()));
            Assert.AreEqual(7, CastTo<int?>(seven).Value);
            Assert.IsFalse(CastTo<int?>(null).HasValue);
            Assert.AreEqual(3, CastTo<Point?>(NewPoint()).Value.X);
            Assert.ThrowsException(typeof(InvalidCastException), () => CastTo<int?>("text"));
            Assert.ThrowsException(typeof(InvalidCastException), () => CastTo<Point?>(7));
        }

        [TestMethod]
        public void Nullable_IsBoxedAsItsValueOrNull()
        {
            int? some = 5;
            int? none = null;
            object boxedSome = some;
            object boxedNone = none;

            Assert.IsTrue(boxedSome is int);
            Assert.AreEqual(5, (int)boxedSome);
            Assert.IsNull(boxedNone);
            Assert.IsNull(BoxNullable<int>(null));
            Assert.AreEqual(5, (int)BoxNullable<int>(5));
        }

        [TestMethod]
        public void MethodTypeParameter_BoundToNullable_IsBoxedAsItsValueOrNull()
        {
            object boxed = Box<int?>(5);

            Assert.IsTrue(boxed is int);
            Assert.AreEqual(5, (int)boxed);
            Assert.IsNull(Box<int?>(null));
            Assert.AreEqual(3, ((Point)Box<Point?>((Point?)(Point)NewPoint())).X);
        }

        [TestMethod]
        public void ClassTypeParameter_BoundToNullable_IsChecked()
        {
            Holder<int?> numbers = new Holder<int?>();
            Holder<Point?> points = new Holder<Point?>();

            Assert.IsTrue(numbers.Is(7));
            Assert.IsFalse(numbers.Is("text"));
            Assert.AreEqual(7, numbers.Cast(7).Value);
            Assert.IsFalse(numbers.Cast(null).HasValue);
            Assert.IsNull(numbers.Box(null));
            Assert.AreEqual(5, (int)numbers.Box(5));
            Assert.AreEqual(3, points.Cast(NewPoint()).Value.X);
            Assert.ThrowsException(typeof(InvalidCastException), () => points.Cast(7));
        }

        [TestMethod]
        public void BoxedGenericStruct_IsOnlyItsOwnNullable()
        {
            object boxed = new Pair<int> { Value = 4 };

            Assert.IsTrue(boxed is Pair<int>?);
            Assert.IsFalse(boxed is Pair<string>?);
            Assert.AreEqual(4, ((Pair<int>?)boxed).Value.Value);
            Assert.IsTrue(IsNullableOf<Pair<int>>(boxed));
            Assert.IsFalse(IsNullableOf<Pair<string>>(boxed));
            Assert.ThrowsException(typeof(InvalidCastException), () => Assert.IsTrue(((Pair<string>?)boxed).HasValue));
        }

        [TestMethod]
        public void Array_IsNotANullable()
        {
            object numbers = new int[1];

            Assert.IsFalse(numbers is int?);
            Assert.ThrowsException(typeof(InvalidCastException), () => Assert.IsTrue(((int?)numbers).HasValue));
        }

        [TestMethod]
        public void CreateInstance_OfANullable_HasNoValue()
        {
            Assert.IsFalse(Activator.CreateInstance<int?>().HasValue);
        }

        [TestMethod]
        public void RepeatedUnboxing_KeepsTheValues()
        {
            object point = NewPoint();

            for (int i = 0; i < 200; i++)
            {
                Point? unboxed = (Point?)point;

                Assert.AreEqual(3, unboxed.Value.X);
                Assert.AreEqual("p", unboxed.Value.Name);
                Assert.AreEqual(i, ((int?)(object)i).Value);
            }
        }

        private static object NewPoint()
        {
            return new Point { X = 3, Name = "p" };
        }

        private static T CastTo<T>(object value)
        {
            return (T)value;
        }

        private static bool IsOf<T>(object value)
        {
            return value is T;
        }

        private static object Box<T>(T value)
        {
            return value;
        }

        private static bool IsNullableOf<T>(object value) where T : struct
        {
            return value is T?;
        }

        private static T? CastToNullable<T>(object value) where T : struct
        {
            return (T?)value;
        }

        private static T? AsNullable<T>(object value) where T : struct
        {
            return value as T?;
        }

        private static object BoxNullable<T>(T? value) where T : struct
        {
            return value;
        }
    }
}
