// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Threading;
using nanoFramework.TestFramework;

namespace NFUnitTestThread
{
    [TestClass]
    class UnitTestObjectSignalTests
    {
        class Plain
        {
            public int Value = 3;
        }

        class Generic<T>
        {
            public T Item;
            public T[] Items = new T[2];
        }

        struct Pair<T>
        {
            public T First;
            public T Second;
        }

        static object s_target;
        static bool s_waitResult;

        static void Churn()
        {
            for (int i = 0; i < 3; i++)
            {
                object[] garbage = new object[40];

                for (int j = 0; j < garbage.Length; j++)
                {
                    garbage[j] = new byte[64];
                }

                garbage = null;

                GC.Collect();
            }
        }

        [TestMethod]
        public void WaitObject_Times_Out_Test()
        {
            object target = new Plain();

            long start = DateTime.UtcNow.Ticks;
            bool signaled = WaitHandle.WaitObject(target, 100);
            long elapsed = (DateTime.UtcNow.Ticks - start) / TimeSpan.TicksPerMillisecond;

            Assert.IsFalse(signaled);
            Assert.IsTrue(elapsed >= 80, "elapsed " + elapsed);
        }

        [TestMethod]
        public void WaitObject_Zero_Timeout_Test()
        {
            object target = new Plain();

            Assert.IsFalse(WaitHandle.WaitObject(target, 0));

            WaitHandle.SignalObject(target);
            Assert.IsTrue(WaitHandle.WaitObject(target, 0));
        }

        [TestMethod]
        public void Signal_Stays_Set_Until_Reset_Test()
        {
            object target = new Plain();

            WaitHandle.SignalObject(target);

            Assert.IsTrue(WaitHandle.WaitObject(target, 0));
            Assert.IsTrue(WaitHandle.WaitObject(target, 0));
            Assert.IsTrue(WaitHandle.WaitObject(target, Timeout.Infinite));

            WaitHandle.ResetObject(target);

            Assert.IsFalse(WaitHandle.WaitObject(target, 10));
        }

        static void SignalLater()
        {
            Thread.Sleep(100);
            WaitHandle.SignalObject(s_target);
        }

        [TestMethod]
        public void Signal_From_Another_Thread_Wakes_The_Waiter_Test()
        {
            s_target = new Plain();

            Thread thread = new Thread(SignalLater);
            thread.Start();

            long start = DateTime.UtcNow.Ticks;
            bool signaled = WaitHandle.WaitObject(s_target, 5000);
            long elapsed = (DateTime.UtcNow.Ticks - start) / TimeSpan.TicksPerMillisecond;

            thread.Join();

            Assert.IsTrue(signaled);
            Assert.IsTrue(elapsed < 3000, "elapsed " + elapsed);
        }

        static void WaitInfinite()
        {
            s_waitResult = WaitHandle.WaitObject(s_target, Timeout.Infinite);
        }

        [TestMethod]
        public void Signal_Wakes_All_Waiters_Test()
        {
            s_target = new Plain();
            s_waitResult = false;

            Thread first = new Thread(WaitInfinite);
            Thread second = new Thread(WaitInfinite);

            first.Start();
            second.Start();
            Thread.Sleep(50);

            WaitHandle.SignalObject(s_target);

            Assert.IsTrue(first.Join(2000));
            Assert.IsTrue(second.Join(2000));
            Assert.IsTrue(s_waitResult);
        }

        [TestMethod]
        public void Waiting_Object_Survives_GC_And_Compaction_Test()
        {
            s_target = new Plain();
            s_waitResult = false;

            Thread waiter = new Thread(WaitInfinite);
            waiter.Start();
            Thread.Sleep(50);

            Churn();

            WaitHandle.SignalObject(s_target);

            Assert.IsTrue(waiter.Join(2000));
            Assert.IsTrue(s_waitResult);
        }

        [TestMethod]
        public void Signal_On_Generic_Instance_Test()
        {
            Generic<int> target = new Generic<int>();
            target.Item = 11;
            target.Items[1] = 22;

            Assert.IsFalse(WaitHandle.WaitObject(target, 10));

            WaitHandle.SignalObject(target);

            Assert.IsTrue(WaitHandle.WaitObject(target, 0));

            // the generic identity kept in the same header is untouched
            Assert.IsTrue(target is Generic<int>);
            Assert.IsFalse((object)target is Generic<string>);
            Assert.AreEqual(typeof(Generic<int>), target.GetType());
            Assert.AreNotEqual(typeof(Generic<string>), target.GetType());
            Assert.AreEqual(11, target.Item);
            Assert.AreEqual(22, target.Items[1]);

            WaitHandle.ResetObject(target);

            Assert.IsFalse(WaitHandle.WaitObject(target, 0));
            Assert.IsTrue(target is Generic<int>);
        }

        [TestMethod]
        public void Signal_On_Generic_Instance_Survives_GC_Test()
        {
            Generic<string> target = new Generic<string>();
            target.Item = "kept";

            WaitHandle.SignalObject(target);

            Churn();

            Assert.IsTrue(WaitHandle.WaitObject(target, 0));
            Assert.IsTrue(target is Generic<string>);
            Assert.AreEqual("kept", target.Item);
        }

        [TestMethod]
        public void Signal_Is_Kept_When_The_Reference_Is_Copied_Test()
        {
            Generic<int> target = new Generic<int>();
            WaitHandle.SignalObject(target);

            Generic<int>[] array = new Generic<int>[1];
            array[0] = target;

            Pair<Generic<int>> pair = new Pair<Generic<int>>();
            pair.First = target;
            pair.Second = array[0];

            object boxed = pair;
            Pair<Generic<int>> copy = (Pair<Generic<int>>)boxed;

            Assert.IsTrue(WaitHandle.WaitObject(copy.First, 0));
            Assert.IsTrue(WaitHandle.WaitObject(copy.Second, 0));
            Assert.IsTrue(WaitHandle.WaitObject(array[0], 0));
            Assert.AreSame(target, copy.First);
        }

        [TestMethod]
        public void Signal_On_Boxed_String_And_Array_Test()
        {
            object boxed = 5;
            WaitHandle.SignalObject(boxed);
            Assert.IsTrue(WaitHandle.WaitObject(boxed, 0));
            Assert.AreEqual(5, (int)boxed);

            string text = new string('s', 4);
            WaitHandle.SignalObject(text);
            Assert.IsTrue(WaitHandle.WaitObject(text, 0));
            Assert.AreEqual("ssss", text);

            int[] array = new int[3];
            WaitHandle.SignalObject(array);
            Assert.IsTrue(WaitHandle.WaitObject(array, 0));
            Assert.AreEqual(3, array.Length);
        }

        [TestMethod]
        public void Signal_Arguments_Are_Checked_Test()
        {
            Assert.ThrowsException(typeof(ArgumentNullException), () => WaitHandle.SignalObject(null));
            Assert.ThrowsException(typeof(ArgumentNullException), () => WaitHandle.ResetObject(null));
            Assert.ThrowsException(typeof(ArgumentNullException), () => WaitHandle.WaitObject(null, 0));
            Assert.ThrowsException(typeof(ArgumentOutOfRangeException), () => WaitHandle.WaitObject(new Plain(), -2));
            Assert.ThrowsException(typeof(NotSupportedException), () => WaitHandle.SignalObject(typeof(int)));
        }

        [TestMethod]
        public void Thread_Completion_Cannot_Be_Signaled_Test()
        {
            Thread worker = new Thread(() => Thread.Sleep(Timeout.Infinite));
            worker.Start();

            Assert.ThrowsException(typeof(NotSupportedException), () => WaitHandle.SignalObject(worker));
            Assert.ThrowsException(typeof(NotSupportedException), () => WaitHandle.ResetObject(worker));
            Assert.IsFalse(worker.Join(50));

            worker.Abort();
        }
    }
}
