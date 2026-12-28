// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Collections;
using nanoFramework.TestFramework;

namespace NFUnitTestArray
{
    [TestClass]
    public class UnitTestArrayEnumeratorTests
    {
        [TestMethod]
        public void ArrayEnumerator_Current_BeforeMoveNext_Throws()
        {
            int[] array = new int[] { 1, 2 };
            IEnumerator enumerator = array.GetEnumerator();

            Assert.ThrowsException(typeof(InvalidOperationException), () => { Assert.IsNotNull(enumerator.Current); });
        }

        [TestMethod]
        public void ArrayEnumerator_Current_AfterEnd_Throws()
        {
            int[] array = new int[] { 1, 2 };
            IEnumerator enumerator = array.GetEnumerator();

            Assert.IsTrue(enumerator.MoveNext());
            Assert.IsTrue(enumerator.MoveNext());
            Assert.AreEqual(2, (int)enumerator.Current);
            Assert.IsFalse(enumerator.MoveNext());

            Assert.ThrowsException(typeof(InvalidOperationException), () => { Assert.IsNotNull(enumerator.Current); });
        }

        [TestMethod]
        public void ArrayEnumerator_Current_AfterReset_Throws()
        {
            string[] array = new string[] { "a", "b" };
            IEnumerator enumerator = array.GetEnumerator();

            Assert.IsTrue(enumerator.MoveNext());
            Assert.AreEqual("a", (string)enumerator.Current);

            enumerator.Reset();

            Assert.ThrowsException(typeof(InvalidOperationException), () => { Assert.IsNotNull(enumerator.Current); });

            Assert.IsTrue(enumerator.MoveNext());
            Assert.AreEqual("a", (string)enumerator.Current);
        }

        [TestMethod]
        public void ArrayEnumerator_EmptyArray_Current_Throws()
        {
            object[] array = new object[0];
            IEnumerator enumerator = array.GetEnumerator();

            Assert.IsFalse(enumerator.MoveNext());
            Assert.ThrowsException(typeof(InvalidOperationException), () => { Assert.IsNotNull(enumerator.Current); });
        }

        [TestMethod]
        public void ArrayEnumerator_EnumeratesAllElements()
        {
            int[] array = new int[] { 3, 5, 7 };

            // foreach over an array compiles to an indexed loop: go through IEnumerator to exercise Current
            IEnumerator enumerator = array.GetEnumerator();

            Assert.IsTrue(enumerator.MoveNext());
            Assert.AreEqual(3, (int)enumerator.Current);
            Assert.IsTrue(enumerator.MoveNext());
            Assert.AreEqual(5, (int)enumerator.Current);
            Assert.IsTrue(enumerator.MoveNext());
            Assert.AreEqual(7, (int)enumerator.Current);
            Assert.IsFalse(enumerator.MoveNext());
        }

        [TestMethod]
        public void ArrayListEnumerator_Current_OutOfRange_Throws()
        {
            ArrayList list = new ArrayList();
            list.Add(1);

            IEnumerator enumerator = list.GetEnumerator();

            Assert.ThrowsException(typeof(InvalidOperationException), () => { Assert.IsNotNull(enumerator.Current); });
            Assert.IsTrue(enumerator.MoveNext());
            Assert.AreEqual(1, (int)enumerator.Current);
            Assert.IsFalse(enumerator.MoveNext());
            Assert.ThrowsException(typeof(InvalidOperationException), () => { Assert.IsNotNull(enumerator.Current); });
        }
    }
}
