//
// Copyright (c) .NET Foundation and Contributors
// See LICENSE file in the project root for full license information.
//

using nanoFramework.TestFramework;
using System;

namespace NFUnitTestException
{
    class ArgA { }

    class ArgB { }

    class GenericException<T> : Exception { }

    class GenericBaseException<T> : Exception { }

    class DerivedFromClosedException : GenericBaseException<ArgA> { }

    class CatchOnlyException<T> : Exception { }

    [TestClass]
    public class UnitTestGenericCatchTests
    {
        static string Match(Exception e)
        {
            try
            {
                throw e;
            }
            catch (GenericException<ArgA>)
            {
                return "A";
            }
            catch (GenericException<int>)
            {
                return "int";
            }
            catch (GenericBaseException<ArgB>)
            {
                return "BaseB";
            }
            catch (GenericBaseException<ArgA>)
            {
                return "BaseA";
            }
            catch (CatchOnlyException<ArgB>)
            {
                return "CatchOnly";
            }
            catch (Exception)
            {
                return "other";
            }
        }

        static string CatchParameter<T>(Exception e) where T : Exception
        {
            try
            {
                throw e;
            }
            catch (T)
            {
                return "T";
            }
            catch (Exception)
            {
                return "other";
            }
        }

        static string CatchGenericOfParameter<T>(Exception e)
        {
            try
            {
                throw e;
            }
            catch (GenericException<T>)
            {
                return "T";
            }
            catch (Exception)
            {
                return "other";
            }
        }

        [TestMethod]
        public void CatchMatchesTheExactInstantiation()
        {
            Assert.AreEqual("A", Match(new GenericException<ArgA>()));
            Assert.AreEqual("other", Match(new GenericException<ArgB>()));
            Assert.AreEqual("int", Match(new GenericException<int>()));
            Assert.AreEqual("other", Match(new GenericException<uint>()));
        }

        [TestMethod]
        public void CatchMatchesAGenericBaseClass()
        {
            Assert.AreEqual("BaseA", Match(new DerivedFromClosedException()));
            Assert.AreEqual("BaseB", Match(new GenericBaseException<ArgB>()));
        }

        [TestMethod]
        public void CatchOfATypeParameter()
        {
            Assert.AreEqual("T", CatchParameter<GenericException<ArgA>>(new GenericException<ArgA>()));
            Assert.AreEqual("other", CatchParameter<GenericException<ArgA>>(new GenericException<ArgB>()));
            Assert.AreEqual("T", CatchGenericOfParameter<ArgB>(new GenericException<ArgB>()));
            Assert.AreEqual("other", CatchGenericOfParameter<ArgB>(new GenericException<ArgA>()));
        }

        [TestMethod]
        public void RethrowRunsFinallyOnceAndSkipsOtherInstantiations()
        {
            string log = "";

            try
            {
                try
                {
                    throw new GenericException<ArgA>();
                }
                catch (GenericException<ArgA>)
                {
                    log += "inner,";
                    throw;
                }
                finally
                {
                    log += "finally,";

                    // guards against an endless loop
                    Assert.IsTrue(log.Length < 32);
                }
            }
            catch (GenericException<ArgB>)
            {
                log += "B";
            }
            catch (GenericException<ArgA>)
            {
                log += "A";
            }

            Assert.AreEqual("inner,finally,A", log);
        }
    }
}
