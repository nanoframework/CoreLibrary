// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Threading;
using nanoFramework.TestFramework;

namespace NFUnitTestThread
{
    [TestClass]
    class UnitTestInterlockedReferenceTests
    {
        class Counter
        {
            public readonly int Value;

            public Counter(int value)
            {
                Value = value;
            }
        }

        class Holder
        {
            public object Field;
            public string Text;
        }

        static object s_static;
        static Counter s_counter = new Counter(0);

        [TestMethod]
        public void Exchange_Object_Local_Test()
        {
            object location = "first";
            object value = new object();

            object original = Interlocked.Exchange(ref location, value);

            Assert.AreSame("first", original);
            Assert.AreSame(value, location);
        }

        [TestMethod]
        public void Exchange_Object_Null_Test()
        {
            object location = null;
            object value = new object();

            Assert.IsNull(Interlocked.Exchange(ref location, value));
            Assert.AreSame(value, location);

            Assert.AreSame(value, Interlocked.Exchange(ref location, null));
            Assert.IsNull(location);
        }

        [TestMethod]
        public void Exchange_Object_Field_Static_Array_Test()
        {
            Holder holder = new Holder();
            object a = new object();
            object b = new object();
            object c = new object();

            Assert.IsNull(Interlocked.Exchange(ref holder.Field, a));
            Assert.AreSame(a, holder.Field);

            Assert.IsNull(Interlocked.Exchange(ref s_static, b));
            Assert.AreSame(b, s_static);

            object[] array = new object[2];
            Assert.IsNull(Interlocked.Exchange(ref array[1], c));
            Assert.IsNull(array[0]);
            Assert.AreSame(c, array[1]);
        }

        [TestMethod]
        public void Exchange_Object_Boxed_Value_Is_Not_Unboxed_Test()
        {
            object boxed = 42;
            object other = 7;

            object original = Interlocked.Exchange(ref boxed, other);

            Assert.AreEqual(42, (int)original);
            Assert.AreSame(other, boxed);
        }

        [TestMethod]
        public void CompareExchange_Object_Match_Test()
        {
            object comparand = new object();
            object location = comparand;
            object value = new object();

            object original = Interlocked.CompareExchange(ref location, value, comparand);

            Assert.AreSame(comparand, original);
            Assert.AreSame(value, location);
        }

        [TestMethod]
        public void CompareExchange_Object_No_Match_Test()
        {
            object current = new object();
            object location = current;
            object value = new object();

            object original = Interlocked.CompareExchange(ref location, value, new object());

            Assert.AreSame(current, original);
            Assert.AreSame(current, location);
        }

        [TestMethod]
        public void CompareExchange_Object_Uses_Reference_Identity_Test()
        {
            object location = 5;
            object value = new object();

            // equal boxed values are different references
            object original = Interlocked.CompareExchange(ref location, value, 5);

            Assert.AreEqual(5, (int)original);
            Assert.AreNotSame(value, location);

            object comparand = new string('a', 3);
            location = new string('a', 3);

            Interlocked.CompareExchange(ref location, value, comparand);
            Assert.AreNotSame(value, location);
        }

        [TestMethod]
        public void CompareExchange_Object_Null_Comparand_Test()
        {
            object location = null;
            object value = new object();

            Assert.IsNull(Interlocked.CompareExchange(ref location, value, null));
            Assert.AreSame(value, location);

            Assert.AreSame(value, Interlocked.CompareExchange(ref location, new object(), null));
            Assert.AreSame(value, location);
        }

        [TestMethod]
        public void CompareExchange_Object_Type_Comparand_Test()
        {
            object location = typeof(int);
            object value = new object();

            Interlocked.CompareExchange(ref location, value, typeof(int));
            Assert.AreSame(value, location);
        }

        [TestMethod]
        public void Generic_Exchange_And_CompareExchange_Test()
        {
            Holder holder = new Holder();
            string first = new string('x', 2);
            string second = new string('y', 2);

            Assert.IsNull(Interlocked.Exchange(ref holder.Text, first));
            Assert.AreSame(first, holder.Text);

            Assert.AreSame(first, Interlocked.CompareExchange(ref holder.Text, second, new string('x', 2)));
            Assert.AreSame(first, holder.Text);

            Assert.AreSame(first, Interlocked.CompareExchange(ref holder.Text, second, first));
            Assert.AreSame(second, holder.Text);

            Counter counter = new Counter(1);
            Counter other = new Counter(2);

            Assert.AreEqual(1, Interlocked.Exchange(ref counter, other).Value);
            Assert.AreSame(other, counter);
            Assert.AreEqual(2, counter.Value);
        }

        [TestMethod]
        public void Generic_Array_Element_Test()
        {
            Counter[] array = new Counter[2];
            Counter value = new Counter(9);

            Assert.IsNull(Interlocked.CompareExchange(ref array[1], value, null));
            Assert.IsNull(array[0]);
            Assert.AreSame(value, array[1]);
        }

        static void Increment()
        {
            for (int i = 0; i < 200; i++)
            {
                Counter current;
                Counter next;

                do
                {
                    current = s_counter;
                    next = new Counter(current.Value + 1);
                }
                while (!ReferenceEquals(Interlocked.CompareExchange(ref s_counter, next, current), current));

                if ((i & 15) == 0)
                {
                    Thread.Sleep(0);
                }
            }
        }

        [TestMethod]
        public void CompareExchange_Contention_Test()
        {
            s_counter = new Counter(0);

            Thread[] threads = new Thread[4];

            for (int i = 0; i < threads.Length; i++)
            {
                threads[i] = new Thread(Increment);
                threads[i].Start();
            }

            for (int i = 0; i < threads.Length; i++)
            {
                threads[i].Join();
            }

            Assert.AreEqual(4 * 200, s_counter.Value);
        }

        static object s_winner;
        static int s_winners;

        static void Claim()
        {
            if (Interlocked.CompareExchange(ref s_winner, Thread.CurrentThread, null) == null)
            {
                Interlocked.Increment(ref s_winners);
            }
        }

        [TestMethod]
        public void CompareExchange_Single_Winner_Test()
        {
            s_winner = null;
            s_winners = 0;

            Thread[] threads = new Thread[4];

            for (int i = 0; i < threads.Length; i++)
            {
                threads[i] = new Thread(Claim);
                threads[i].Start();
            }

            for (int i = 0; i < threads.Length; i++)
            {
                threads[i].Join();
            }

            Assert.AreEqual(1, s_winners);
            Assert.IsNotNull(s_winner);
        }
    }
}
