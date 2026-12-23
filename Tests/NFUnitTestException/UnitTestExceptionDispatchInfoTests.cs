// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using nanoFramework.TestFramework;

namespace NFUnitTestException
{
    [TestClass]
    class UnitTestExceptionDispatchInfoTests
    {
        const string Separator = "--- End of stack trace from previous location ---";

        static ExceptionDispatchInfo s_fromThread;

        static void ThrowFromDeep()
        {
            ThrowFromMiddle();
        }

        static void ThrowFromMiddle()
        {
            throw new InvalidOperationException("original");
        }

        static void RethrowFromOtherPlace(ExceptionDispatchInfo info)
        {
            info.Throw();
        }

        static ExceptionDispatchInfo CaptureThrown()
        {
            try
            {
                ThrowFromDeep();
            }
            catch (Exception ex)
            {
                return ExceptionDispatchInfo.Capture(ex);
            }

            return null;
        }

        static string RethrowTrace(ExceptionDispatchInfo info)
        {
            try
            {
                RethrowFromOtherPlace(info);
            }
            catch (Exception ex)
            {
                return ex.StackTrace;
            }

            return null;
        }

        static int CountOf(string text, string value)
        {
            int count = 0;
            int index = 0;

            while ((index = text.IndexOf(value, index)) >= 0)
            {
                count++;
                index += value.Length;
            }

            return count;
        }

        [TestMethod]
        public void Capture_Null_Throws_Test()
        {
            Assert.ThrowsException(typeof(ArgumentNullException), () => ExceptionDispatchInfo.Capture(null));
        }

        [TestMethod]
        public void SourceException_Is_The_Captured_Exception_Test()
        {
            Exception exception = new ArgumentException("source");

            ExceptionDispatchInfo info = ExceptionDispatchInfo.Capture(exception);

            Assert.AreSame(exception, info.SourceException);
        }

        [TestMethod]
        public void Throw_Rethrows_The_Same_Instance_Test()
        {
            ExceptionDispatchInfo info = CaptureThrown();
            Exception source = info.SourceException;

            Exception caught = null;

            try
            {
                info.Throw();
            }
            catch (InvalidOperationException ex)
            {
                caught = ex;
            }

            Assert.AreSame(source, caught);
            Assert.AreEqual("original", caught.Message);
        }

        [TestMethod]
        public void Throw_Keeps_The_Captured_Stack_Trace_And_Appends_The_Current_Frames_Test()
        {
            ExceptionDispatchInfo info = CaptureThrown();

            string original = info.SourceException.StackTrace;

            Assert.IsNotNull(original);
            Assert.Contains("ThrowFromMiddle", original);
            Assert.Contains("ThrowFromDeep", original);
            Assert.IsFalse(original.IndexOf(Separator) >= 0);

            string rethrown = RethrowTrace(info);

            Assert.IsNotNull(rethrown);
            Assert.StartsWith(original, rethrown);
            Assert.Contains(Separator, rethrown);

            string appended = rethrown.Substring(original.Length);

            Assert.Contains("RethrowFromOtherPlace", appended);
            Assert.Contains("RethrowTrace", appended);
        }

        [TestMethod]
        public void Throw_Frame_Is_Not_In_The_Trace_Test()
        {
            ExceptionDispatchInfo info = CaptureThrown();
            string original = info.SourceException.StackTrace;

            string appended = RethrowTrace(info).Substring(original.Length);

            Assert.IsFalse(appended.IndexOf("ExceptionDispatchInfo::Throw") >= 0);
        }

        [TestMethod]
        public void Throw_Twice_Does_Not_Accumulate_Test()
        {
            ExceptionDispatchInfo info = CaptureThrown();

            string first = RethrowTrace(info);
            string second = RethrowTrace(info);

            Assert.AreEqual(1, CountOf(first, Separator));
            Assert.AreEqual(1, CountOf(second, Separator));
            Assert.AreEqual(first, second);
        }

        [TestMethod]
        public void Throw_Uses_The_Trace_Of_The_Capture_Not_Of_A_Later_Throw_Test()
        {
            ExceptionDispatchInfo info = CaptureThrown();
            Exception source = info.SourceException;
            string original = source.StackTrace;

            try
            {
                throw source;
            }
            catch (Exception)
            {
            }

            Assert.IsTrue(source.StackTrace != original);

            Assert.StartsWith(original, RethrowTrace(info));
        }

        [TestMethod]
        public void Throw_Of_An_Exception_That_Was_Never_Thrown_Test()
        {
            ExceptionDispatchInfo info = ExceptionDispatchInfo.Capture(new NotSupportedException("never"));
            string trace = null;

            try
            {
                info.Throw();
            }
            catch (NotSupportedException ex)
            {
                trace = ex.StackTrace;
            }

            Assert.IsNotNull(trace);
            Assert.IsFalse(trace.IndexOf(Separator) >= 0);
            Assert.Contains("Throw_Of_An_Exception_That_Was_Never_Thrown_Test", trace);
        }

        static void ThrowOnThread()
        {
            try
            {
                ThrowFromDeep();
            }
            catch (Exception ex)
            {
                s_fromThread = ExceptionDispatchInfo.Capture(ex);
            }
        }

        [TestMethod]
        public void Throw_On_Another_Thread_Than_The_Capture_Test()
        {
            s_fromThread = null;

            Thread thread = new Thread(ThrowOnThread);
            thread.Start();
            thread.Join();

            string original = s_fromThread.SourceException.StackTrace;
            string rethrown = RethrowTrace(s_fromThread);

            Assert.StartsWith(original, rethrown);
            Assert.Contains(Separator, rethrown);
        }

        [TestMethod]
        public void Throw_Runs_Finally_And_Is_Caught_By_Type_Test()
        {
            ExceptionDispatchInfo info = CaptureThrown();
            bool finallyRan = false;
            bool caught = false;

            try
            {
                try
                {
                    info.Throw();
                }
                finally
                {
                    finallyRan = true;
                }
            }
            catch (InvalidOperationException)
            {
                caught = true;
            }

            Assert.IsTrue(finallyRan);
            Assert.IsTrue(caught);
        }
    }
}
