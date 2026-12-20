using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UniversityAccessSystem.Tests
{
    [TestClass]
    public class TestHelperTests
    {
        [TestMethod]
        public void AssertThrows_WrongExceptionType_ShouldFail()
        {
            Assert.ThrowsExactly<AssertFailedException>(() =>
                TestHelper.AssertThrows<InvalidOperationException>(() =>
                    throw new ArgumentException("Інший виняток")));
        }

        [TestMethod]
        public void AssertThrows_NoExceptionThrown_ShouldFail()
        {
            Assert.ThrowsExactly<AssertFailedException>(() =>
                TestHelper.AssertThrows<ArgumentException>(() => { }));
        }

        [TestMethod]
        public void AssertThrows_ExpectedExceptionThrown_ShouldPass()
        {
            TestHelper.AssertThrows<ArgumentNullException>(() =>
                throw new ArgumentNullException(nameof(TestHelper)));
        }
    }
}