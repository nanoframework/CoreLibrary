//
// Copyright (c) .NET Foundation and Contributors
// See LICENSE file in the project root for full license information.
//

using System;
using System.Reflection;
using nanoFramework.TestFramework;

namespace NFUnitTestSystemLib
{
    [TestClass]
    class UnitTestGetTypeOnReflectionTests
    {
        private const string RuntimeTypeName = "System.RuntimeType";

        [TestMethod]
        public void GetType_OnType_ReturnsRuntimeType()
        {
            Type[] types = new Type[]
            {
                typeof(int),
                typeof(string),
                typeof(object),
                typeof(void),
                typeof(Type),
                typeof(Sample),
                typeof(SampleStruct),
                typeof(SampleEnum),
                typeof(ISample),
                typeof(SampleDelegate),
                typeof(int[]),
                typeof(Sample[][]),
                typeof(SampleGeneric<int>),
                typeof(SampleGeneric<>),
                typeof(SampleGeneric<>).GetGenericArguments()[0],
                typeof(int?),
                typeof(Sample).BaseType,
                typeof(Sample).MakeArrayType(),
                Type.GetType("System.Int32"),
                new Sample().GetType()
            };

            for (int i = 0; i < types.Length; i++)
            {
                Assert.AreEqual(RuntimeTypeName, types[i].GetType().FullName, $"Type at index {i}");
            }
        }

        [TestMethod]
        public void GetType_OnType_IsTheSameRuntimeType()
        {
            Type runtimeType = typeof(int).GetType();

            Assert.AreEqual(runtimeType, typeof(string).GetType());
            Assert.AreEqual(runtimeType, runtimeType.GetType());
            Assert.AreNotEqual(typeof(int), runtimeType);
            Assert.IsTrue(typeof(Type).IsInstanceOfType(runtimeType));
            Assert.IsTrue(typeof(Type).IsAssignableFrom(runtimeType));
            Assert.IsFalse(runtimeType.IsValueType);
        }

        [TestMethod]
        public void GetType_OnReflectionObjects()
        {
            Assert.AreEqual("System.Reflection.Assembly", Assembly.GetExecutingAssembly().GetType().FullName);
            Assert.AreEqual("System.Reflection.RuntimeMethodInfo", GetSampleMethod().GetType().FullName);
            Assert.AreEqual("System.Reflection.RuntimeConstructorInfo", GetSampleConstructor().GetType().FullName);
            Assert.AreEqual("System.Reflection.RuntimeFieldInfo", GetSampleField().GetType().FullName);
        }

        [TestMethod]
        public void ToString_OnMembers_DoesNotThrow()
        {
            Assert.IsNotNull(GetSampleMethod().ToString());
            Assert.IsNotNull(GetSampleConstructor().ToString());
            Assert.IsNotNull(GetSampleField().ToString());
        }

        [TestMethod]
        public void MemberLookup_WithTheTypeOfAType_FindsTypeParameter()
        {
            object argument = typeof(int);
            Type[] parameterTypes = new Type[] { argument.GetType() };

            Assert.IsNotNull(typeof(Sample).GetMethod("TakesType", parameterTypes));
            Assert.IsNotNull(typeof(Sample).GetConstructor(parameterTypes));
        }

        [TestMethod]
        public void GetType_OnValues_IsNotChanged()
        {
            object boxed = 1;

            Assert.AreEqual(typeof(int), boxed.GetType());
            Assert.AreEqual(typeof(Type[]), new Type[1].GetType());
            Assert.AreEqual(typeof(SampleGeneric<int>), new SampleGeneric<int>().GetType());
        }

        private static MethodInfo GetSampleMethod() => typeof(Sample).GetMethod("TakesType");

        private static ConstructorInfo GetSampleConstructor() => typeof(Sample).GetConstructor(new Type[0]);

        private static FieldInfo GetSampleField() => typeof(Sample).GetField("Field");

        public class Sample
        {
            public int Field;

            public Sample()
            {
            }

            public Sample(Type type)
            {
            }

            public void TakesType(Type type)
            {
            }
        }

        public struct SampleStruct
        {
        }

        public enum SampleEnum
        {
            None
        }

        public interface ISample
        {
        }

        public delegate void SampleDelegate();

        public class SampleGeneric<T>
        {
        }
    }
}
