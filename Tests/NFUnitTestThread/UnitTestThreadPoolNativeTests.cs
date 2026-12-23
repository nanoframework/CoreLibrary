// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Threading;
using nanoFramework.TestFramework;

namespace NFUnitTestThread
{
    [TestClass]
    class UnitTestThreadPoolNativeTests
    {
        delegate void Work(object state);

        class Counter
        {
            public int Count;
            public ManualResetEvent Done = new ManualResetEvent(false);
            public int Target;
            public bool ValidatePayload;
            public int InvalidPayloads;

            public void Run(object state)
            {
                if (ValidatePayload && !IsValidPayload(state))
                {
                    Interlocked.Increment(ref InvalidPayloads);
                }

                if (Interlocked.Increment(ref Count) == Target)
                {
                    Done.Set();
                }
            }
        }

        static int s_sum;

        static bool WaitFor(int what, int expected)
        {
            for (int i = 0; i < 200; i++)
            {
                if (ThreadPoolNative.GetInfo(what) == expected)
                {
                    return true;
                }

                Thread.Sleep(10);
            }

            return false;
        }

        static byte[] CreatePayload()
        {
            byte[] payload = new byte[16];

            for (int i = 0; i < payload.Length; i++)
            {
                payload[i] = (byte)(0xA0 + i);
            }

            return payload;
        }

        static bool IsValidPayload(object state)
        {
            byte[] payload = state as byte[];

            if (payload == null || payload.Length != 16)
            {
                return false;
            }

            for (int i = 0; i < payload.Length; i++)
            {
                if (payload[i] != (byte)(0xA0 + i))
                {
                    return false;
                }
            }

            return true;
        }

        static void Churn()
        {
            for (int i = 0; i < 3; i++)
            {
                object[] garbage = new object[40];

                for (int j = 0; j < garbage.Length; j++)
                {
                    garbage[j] = new byte[64];
                }
            }

            GC.Collect();
        }

        [TestMethod]
        public void RunsWorkItemWithState()
        {
            ManualResetEvent done = new ManualResetEvent(false);
            object received = null;
            object state = new object();

            ThreadPoolNative.Enqueue(
                new Work(delegate (object s)
                {
                    received = s;
                    done.Set();
                }),
                state);

            Assert.IsTrue(done.WaitOne(10000, false));
            Assert.AreSame(state, received);
        }

        [TestMethod]
        public void RunsInstanceDelegateAndGrowsQueue()
        {
            Counter counter = new Counter();
            counter.Target = 100;

            for (int i = 0; i < counter.Target; i++)
            {
                ThreadPoolNative.Enqueue(new Work(counter.Run), null);
            }

            Assert.IsTrue(counter.Done.WaitOne(20000, false));
            Assert.AreEqual(100, counter.Count);
        }

        [TestMethod]
        public void QueuedItemsSurviveGarbageCollection()
        {
            int max = ThreadPoolNative.GetInfo(ThreadPoolNative.InfoMaxThreads);
            ManualResetEvent gate = new ManualResetEvent(false);
            int started = 0;
            Counter counter = new Counter();
            counter.Target = 20;
            counter.ValidatePayload = true;

            try
            {
                for (int i = 0; i < max; i++)
                {
                    ThreadPoolNative.Enqueue(
                        new Work(delegate (object s)
                        {
                            Interlocked.Increment(ref started);
                            gate.WaitOne(20000, false);
                        }),
                        null);
                }

                for (int i = 0; i < 100 && started < max; i++)
                {
                    Thread.Sleep(10);
                }

                Assert.AreEqual(max, started);

                for (int i = 0; i < counter.Target; i++)
                {
                    ThreadPoolNative.Enqueue(new Work(counter.Run), CreatePayload());
                }

                Churn();

                Assert.AreEqual(20, ThreadPoolNative.GetInfo(ThreadPoolNative.InfoPending));
            }
            finally
            {
                gate.Set();
            }

            Assert.IsTrue(counter.Done.WaitOne(20000, false));
            Assert.AreEqual(20, counter.Count);
            Assert.AreEqual(0, counter.InvalidPayloads);
            Assert.AreEqual(0, ThreadPoolNative.GetInfo(ThreadPoolNative.InfoPending));
        }

        [TestMethod]
        public void NeverExceedsMaxThreads()
        {
            int max = ThreadPoolNative.GetInfo(ThreadPoolNative.InfoMaxThreads);
            ManualResetEvent gate = new ManualResetEvent(false);

            try
            {
                for (int i = 0; i < max + 3; i++)
                {
                    ThreadPoolNative.Enqueue(new Work(delegate (object s) { gate.WaitOne(20000, false); }), null);
                }

                Assert.IsTrue(WaitFor(ThreadPoolNative.InfoBusyThreads, max));

                Thread.Sleep(100);

                Assert.AreEqual(max, ThreadPoolNative.GetInfo(ThreadPoolNative.InfoBusyThreads));
                Assert.IsTrue(ThreadPoolNative.GetInfo(ThreadPoolNative.InfoThreadCount) <= max);
            }
            finally
            {
                gate.Set();
            }

            Assert.IsTrue(WaitFor(ThreadPoolNative.InfoPending, 0));
            Assert.IsTrue(WaitFor(ThreadPoolNative.InfoBusyThreads, 0));
        }

        [TestMethod]
        public void LoweredLimitCountsAllBusyWorkers()
        {
            int max = ThreadPoolNative.GetInfo(ThreadPoolNative.InfoMaxThreads);

            if (max < 2)
            {
                return;
            }

            ManualResetEvent first = new ManualResetEvent(false);
            ManualResetEvent second = new ManualResetEvent(false);
            ManualResetEvent ran = new ManualResetEvent(false);

            try
            {
                ThreadPoolNative.Enqueue(new Work(delegate (object s) { first.WaitOne(20000, false); }), null);
                ThreadPoolNative.Enqueue(new Work(delegate (object s) { second.WaitOne(20000, false); }), null);

                Assert.IsTrue(WaitFor(ThreadPoolNative.InfoBusyThreads, 2));
                Assert.IsTrue(ThreadPoolNative.SetMaxThreads(1));

                ThreadPoolNative.Enqueue(new Work(delegate (object s) { ran.Set(); }), null);

                first.Set();
                Assert.IsTrue(WaitFor(ThreadPoolNative.InfoBusyThreads, 1));

                Assert.IsFalse(ran.WaitOne(300, false));

                second.Set();

                Assert.IsTrue(ran.WaitOne(10000, false));
            }
            finally
            {
                first.Set();
                second.Set();
                ThreadPoolNative.SetMaxThreads(max);
            }

            Assert.IsTrue(WaitFor(ThreadPoolNative.InfoBusyThreads, 0));
        }

        [TestMethod]
        public void WorkerSurvivesUnhandledException()
        {
            ManualResetEvent done = new ManualResetEvent(false);
            int max = ThreadPoolNative.GetInfo(ThreadPoolNative.InfoMaxThreads);

            for (int i = 0; i < max + 2; i++)
            {
                ThreadPoolNative.Enqueue(new Work(delegate (object s) { throw new InvalidOperationException(); }), null);
            }

            ThreadPoolNative.Enqueue(new Work(delegate (object s) { done.Set(); }), null);

            Assert.IsTrue(done.WaitOne(10000, false));
        }

        [TestMethod]
        public void CompletedCountAdvances()
        {
            long before = ThreadPoolNative.GetInfo(ThreadPoolNative.InfoCompleted);
            Counter counter = new Counter();
            counter.Target = 5;

            for (int i = 0; i < counter.Target; i++)
            {
                ThreadPoolNative.Enqueue(new Work(counter.Run), null);
            }

            Assert.IsTrue(counter.Done.WaitOne(10000, false));

            long completed = ThreadPoolNative.GetInfo(ThreadPoolNative.InfoCompleted);

            for (int i = 0; i < 100 && completed - before < 5; i++)
            {
                Thread.Sleep(10);
                completed = ThreadPoolNative.GetInfo(ThreadPoolNative.InfoCompleted);
            }

            Assert.IsTrue(completed - before >= 5);
        }

        [TestMethod]
        public void LocksHeldByWorkerAreReleased()
        {
            object resource = new object();
            ManualResetEvent done = new ManualResetEvent(false);

            ThreadPoolNative.Enqueue(
                new Work(delegate (object s)
                {
                    Monitor.Enter(resource);
                    done.Set();
                }),
                null);

            Assert.IsTrue(done.WaitOne(10000, false));

            ManualResetEvent acquired = new ManualResetEvent(false);

            new Thread(() =>
            {
                lock (resource)
                {
                    acquired.Set();
                }
            }).Start();

            Assert.IsTrue(acquired.WaitOne(10000, false));
        }

        [TestMethod]
        public void SetMaxThreadsValidatesRange()
        {
            int max = ThreadPoolNative.GetInfo(ThreadPoolNative.InfoMaxThreads);

            try
            {
                Assert.IsFalse(ThreadPoolNative.SetMaxThreads(0));
                Assert.IsFalse(ThreadPoolNative.SetMaxThreads(-1));
                Assert.IsFalse(ThreadPoolNative.SetMaxThreads(1000));
                Assert.IsTrue(ThreadPoolNative.SetMaxThreads(1));
                Assert.AreEqual(1, ThreadPoolNative.GetInfo(ThreadPoolNative.InfoMaxThreads));
            }
            finally
            {
                ThreadPoolNative.SetMaxThreads(max);
            }

            Assert.AreEqual(max, ThreadPoolNative.GetInfo(ThreadPoolNative.InfoMaxThreads));
        }

        [TestMethod]
        public void RejectsInvalidCallbacks()
        {
            Assert.ThrowsException(typeof(ArgumentNullException), () => ThreadPoolNative.Enqueue(null, null));
            Assert.ThrowsException(typeof(ArgumentException), () => ThreadPoolNative.Enqueue(new object(), null));
        }
    }
}
