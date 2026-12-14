using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UniversityAccessSystem;

namespace UniversityAccessSystem.Tests
{
    [TestClass]
    public class CardTypeTests
    {
        [TestMethod]
        public void Enum_ShouldContainFourValues()
        {
            var values = Enum.GetValues(typeof(CardType));

            Assert.AreEqual(4, values.Length);
            Assert.IsTrue(Enum.IsDefined(typeof(CardType), CardType.Student));
            Assert.IsTrue(Enum.IsDefined(typeof(CardType), CardType.Teacher));
            Assert.IsTrue(Enum.IsDefined(typeof(CardType), CardType.Admin));
            Assert.IsTrue(Enum.IsDefined(typeof(CardType), CardType.Guest));
        }
    }
}