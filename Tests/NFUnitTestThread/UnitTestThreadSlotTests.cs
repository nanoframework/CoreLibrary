// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Threading;
using nanoFramework.TestFramework;

namespace NFUnitTestThread
{
    [TestClass]
    class UnitTestThreadSlotTests
    {
        class Marker
        {
            public int Id;
            public Marker Next;
        }

        static object s_seenByWorker;
        static object s_workerAfterMain;
        static int s_timerRuns;
        static object s_firstRunSlot;
        static object s_secondRunSlot;
        static Marker s_workerList;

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
        public void ThreadSlot_Default_Is_Null_Test()
        {
            Thread.ThreadSlot = null;
            Assert.IsNull(Thread.ThreadSlot);
        }

        [TestMethod]
        public void ThreadSlot_Set_Get_Test()
        {
            Marker marker = new Marker { Id = 1 };

            Thread.ThreadSlot = marker;

            try
            {
                Assert.AreSame(marker, Thread.ThreadSlot);
            }
            finally
            {
                Thread.ThreadSlot = null;
            }
        }

        static void Worker()
        {
            s_seenByWorker = Thread.ThreadSlot;
            Thread.ThreadSlot = "worker";
            Thread.Sleep(50);
            s_workerAfterMain = Thread.ThreadSlot;
        }

        [TestMethod]
        public void ThreadSlot_Is_Per_Thread_Test()
        {
            s_seenByWorker = "unset";
            s_workerAfterMain = null;

            Thread.ThreadSlot = "main";

            try
            {
                Thread worker = new Thread(Worker);
                worker.Start();

                Thread.Sleep(10);
                Assert.AreEqual("main", (string)Thread.ThreadSlot);

                Thread.ThreadSlot = "main2";
                worker.Join();

                Assert.IsNull(s_seenByWorker);
                Assert.AreEqual("worker", (string)s_workerAfterMain);
                Assert.AreEqual("main2", (string)Thread.ThreadSlot);
            }
            finally
            {
                Thread.ThreadSlot = null;
            }
        }

        [TestMethod]
        public void ThreadSlot_Survives_GC_And_Compaction_Test()
        {
            Marker head = new Marker { Id = 100 };
            Marker tail = head;

            for (int i = 1; i < 20; i++)
            {
                tail.Next = new Marker { Id = 100 + i };
                tail = tail.Next;
            }

            // only the slot references the list from here on
            Thread.ThreadSlot = head;
            head = null;
            tail = null;

            try
            {
                for (int round = 0; round < 3; round++)
                {
                    Churn();

                    Marker slot = (Marker)Thread.ThreadSlot;

                    for (int i = 0; i < 20; i++)
                    {
                        Assert.IsNotNull(slot);
                        Assert.AreEqual(100 + i, slot.Id);
                        slot = slot.Next;
                    }

                    Assert.IsNull(slot);
                }
            }
            finally
            {
                Thread.ThreadSlot = null;
            }
        }

        static void WorkerWithGC()
        {
            Marker marker = new Marker { Id = 7 };
            marker.Next = new Marker { Id = 8 };

            Thread.ThreadSlot = marker;
            marker = null;

            // the thread is waiting while the main thread collects
            Thread.Sleep(300);

            s_workerList = (Marker)Thread.ThreadSlot;
        }

        [TestMethod]
        public void ThreadSlot_Of_A_Waiting_Thread_Survives_GC_Test()
        {
            s_workerList = null;

            Thread worker = new Thread(WorkerWithGC);
            worker.Start();

            Thread.Sleep(50);

            Churn();

            worker.Join();

            Assert.IsNotNull(s_workerList);
            Assert.AreEqual(7, s_workerList.Id);
            Assert.AreEqual(8, s_workerList.Next.Id);
        }

        static void OnTimer(object state)
        {
            int run = Interlocked.Increment(ref s_timerRuns);

            if (run == 1)
            {
                s_firstRunSlot = Thread.ThreadSlot;
                Thread.ThreadSlot = "timer";
            }
            else if (run == 2)
            {
                s_secondRunSlot = Thread.ThreadSlot;
            }
        }

        [TestMethod]
        public void ThreadSlot_Is_Cleared_When_A_System_Thread_Is_Reused_Test()
        {
            s_timerRuns = 0;
            s_firstRunSlot = "unset";
            s_secondRunSlot = "unset";

            Timer timer = new Timer(OnTimer, null, 10, 40);

            try
            {
                for (int i = 0; i < 100 && s_timerRuns < 2; i++)
                {
                    Thread.Sleep(20);
                }
            }
            finally
            {
                timer.Dispose();
            }

            Assert.IsTrue(s_timerRuns >= 2);
            Assert.IsNull(s_firstRunSlot);
            Assert.IsNull(s_secondRunSlot);
        }
    }
}
