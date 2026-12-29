// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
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

        interface IStep
        {
            void Step();
        }

        struct Probe<T> : IStep
        {
            public string Seen;
            public Type SeenType;

            public Probe(int unused)
            {
                Seen = null;
                SeenType = null;
            }

            public void Step()
            {
                Seen = typeof(T).Name;
                SeenType = typeof(T);
            }
        }

        struct Pair<A, B> : IStep
        {
            public string Seen;

            public void Step()
            {
                Seen = typeof(A).Name + "," + typeof(B).Name;
            }
        }

        struct Builder<T>
        {
            public T Result;
            public bool Completed;

            public void SetResult(T result)
            {
                Result = result;
                Completed = true;
            }
        }

        struct StateMachine<T> : IStep
        {
            public int State;
            public T Input;
            public Builder<T> Builder;

            public void Step()
            {
                T local = Input;

                try
                {
                    State = 1;
                    Builder.SetResult(local);
                }
                finally
                {
                    State = 2;
                }
            }
        }

        static void Start<TStep>(ref TStep step) where TStep : IStep
        {
            step.Step();
        }

        static string Local<T>()
        {
            Probe<T> probe = default(Probe<T>);
            Start(ref probe);
            return probe.Seen;
        }

        static string Constructed<T>()
        {
            Probe<T> probe = new Probe<T>(1);
            Start(ref probe);
            return probe.Seen;
        }

        static string Boxed<T>()
        {
            Probe<T> probe = default(Probe<T>);
            object boxed = probe;
            ((IStep)boxed).Step();
            return ((Probe<T>)boxed).Seen;
        }

        static string Swapped<A, B>()
        {
            Pair<B, A> pair = default(Pair<B, A>);
            Start(ref pair);
            return pair.Seen;
        }

        static Type Nested<T>()
        {
            Probe<Probe<T>> probe = default(Probe<Probe<T>>);
            Start(ref probe);
            return probe.SeenType;
        }

        static T Run<T>(T value)
        {
            StateMachine<T> machine = default(StateMachine<T>);
            machine.Input = value;
            Start(ref machine);

            return machine.Builder.Completed && machine.State == 2 ? machine.Builder.Result : default(T);
        }

        string Instance<T>()
        {
            Probe<T> probe = default(Probe<T>);
            Start(ref probe);
            return probe.Seen;
        }

        [TestMethod]
        public void Local_Of_A_Generic_Struct_In_A_Generic_Method_Test()
        {
            Assert.AreEqual("String", Local<string>());
            Assert.AreEqual("Int32", Local<int>());
            Assert.AreEqual("String", Instance<string>());
            Assert.AreEqual("Int32", Constructed<int>());
            Assert.AreEqual("String", Boxed<string>());
        }

        [TestMethod]
        public void Local_Of_A_Generic_Struct_With_Swapped_Method_Arguments_Test()
        {
            Assert.AreEqual("Int32,String", Swapped<string, int>());
            Assert.AreEqual("String,Int32", Swapped<int, string>());
        }

        [TestMethod]
        public void Local_Of_A_Generic_Struct_Over_A_Generic_Struct_Test()
        {
            Assert.AreEqual(typeof(Probe<string>), Nested<string>());
            Assert.AreEqual(typeof(Probe<int>), Nested<int>());
            Assert.AreNotEqual(typeof(Probe<string>), Nested<int>());
        }

        [TestMethod]
        public void Generic_Struct_State_Machine_Test()
        {
            Assert.AreEqual("text", Run("text"));
            Assert.AreEqual(7, Run(7));
            Assert.AreEqual(1234567890123L, Run(1234567890123L));
        }
    }
}
