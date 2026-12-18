// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using nanoFramework.TestFramework;

namespace NFUnitTestStruct
{
    [TestClass]
    class UnitTestGenericStructLocalTests
    {
        struct Holder<T>
        {
            public object Owner;
            public int Count;

            public Holder(object owner)
            {
                Owner = owner;
                Count = 1;
            }
        }

        struct Awaiter<T>
        {
            public Source<T> Source;
        }

        class Source<T>
        {
            public T Value;

            public Awaiter<T> FromInitializer()
            {
                return new Awaiter<T> { Source = this };
            }

            public Awaiter<T> FromDefault()
            {
                Awaiter<T> awaiter = default(Awaiter<T>);
                awaiter.Source = this;
                return awaiter;
            }

            public Awaiter<T> FromNew()
            {
                Awaiter<T> awaiter = new Awaiter<T>();
                awaiter.Source = this;
                return awaiter;
            }

            public Holder<T> FromConstructor()
            {
                return new Holder<T>(this);
            }

            public Holder<T> FromOwnType()
            {
                Holder<T> holder = new Holder<T>();
                holder.Count = 5;
                return holder;
            }
        }

        [TestMethod]
        public void Local_Of_Another_Generic_Struct_In_A_Generic_Class_Test()
        {
            Source<int> ints = new Source<int>();
            Source<string> strings = new Source<string>();

            Assert.AreSame(ints, ints.FromInitializer().Source);
            Assert.AreSame(ints, ints.FromDefault().Source);
            Assert.AreSame(ints, ints.FromNew().Source);
            Assert.AreSame(strings, strings.FromInitializer().Source);
            Assert.AreSame(strings, strings.FromDefault().Source);
            Assert.AreSame(strings, strings.FromNew().Source);
        }

        struct Cell<T>
        {
            public T Value;

            public Cell<string> OfString(string text)
            {
                Cell<string> cell = default(Cell<string>);
                cell.Value = text;
                return cell;
            }
        }

        [TestMethod]
        public void Local_Of_The_Same_Struct_With_Other_Arguments_Test()
        {
            Cell<int> ints = new Cell<int>();

            Cell<string> result = ints.OfString("text");

            Assert.AreEqual("text", result.Value);
            Assert.AreEqual(typeof(Cell<string>), ((object)result).GetType());
        }

        [TestMethod]
        public void Local_Of_A_Generic_Struct_Over_The_Class_Parameter_Test()
        {
            Source<long> longs = new Source<long>();

            Assert.AreSame(longs, longs.FromConstructor().Owner);
            Assert.AreEqual(1, longs.FromConstructor().Count);
            Assert.AreEqual(5, longs.FromOwnType().Count);
        }
    }
}
