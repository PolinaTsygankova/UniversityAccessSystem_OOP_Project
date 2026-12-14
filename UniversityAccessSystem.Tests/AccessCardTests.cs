using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UniversityAccessSystem;

namespace UniversityAccessSystem.Tests
{
    [TestClass]
    public class AccessCardTests
    {
        [TestMethod]
        public void Constructor_ValidData_ShouldInitializeCardAsActive()
        {
            var card = new AccessCard("CARD-101", CardType.Student);

            Assert.AreEqual("CARD-101", card.CardNumber);
            Assert.AreEqual(CardType.Student, card.Type);
            Assert.IsTrue(card.IsActive);
        }

        [TestMethod]
        public void BlockCard_WhenCalled_ShouldDeactivateCard()
        {
            var card = new AccessCard("CARD-102", CardType.Teacher);

            card.BlockCard();

            Assert.IsFalse(card.IsActive);
        }

        [TestMethod]
        public void Constructor_EmptyOrNullNumber_ShouldThrowArgumentException()
        {
            TestHelper.AssertThrows<ArgumentException>(() => new AccessCard("", CardType.Student));
            TestHelper.AssertThrows<ArgumentException>(() => new AccessCard("   ", CardType.Student));
            TestHelper.AssertThrows<ArgumentException>(() => new AccessCard(null, CardType.Student));
        }

        [TestMethod]
        public void CardNumber_WithSpaces_ShouldBeTrimmed()
        {
            var card = new AccessCard("  CARD-1  ", CardType.Guest);

            Assert.AreEqual("CARD-1", card.CardNumber);
        }

        [TestMethod]
        public void Type_UndefinedEnumValue_ShouldThrowArgumentException()
        {
            TestHelper.AssertThrows<ArgumentException>(() => new AccessCard("CARD-1", (CardType)99));
        }

        [TestMethod]
        public void AccessLevel_ForEachCardType_ShouldMatchHierarchy()
        {
            Assert.AreEqual(1, new AccessCard("A", CardType.Guest).AccessLevel);
            Assert.AreEqual(2, new AccessCard("B", CardType.Student).AccessLevel);
            Assert.AreEqual(3, new AccessCard("C", CardType.Teacher).AccessLevel);
            Assert.AreEqual(4, new AccessCard("D", CardType.Admin).AccessLevel);
        }

        [TestMethod]
        public void Clone_ShouldReturnIndependentCopyWithSameData()
        {
            var original = new AccessCard("CARD-5", CardType.Teacher);

            var copy = (AccessCard)original.Clone();

            Assert.AreNotSame(original, copy);
            Assert.AreEqual(original.CardNumber, copy.CardNumber);
            Assert.AreEqual(original.Type, copy.Type);
            Assert.AreEqual(original.IsActive, copy.IsActive);
        }

        [TestMethod]
        public void Clone_ChangingCopy_ShouldNotAffectOriginal()
        {
            var original = new AccessCard("CARD-5", CardType.Teacher);
            var copy = (AccessCard)original.Clone();

            copy.BlockCard();

            Assert.IsTrue(original.IsActive);
            Assert.IsFalse(copy.IsActive);
        }

        [TestMethod]
        public void Clone_BlockedCard_ShouldPreserveBlockedState()
        {
            var original = new AccessCard("CARD-6", CardType.Student);
            original.BlockCard();

            var copy = (AccessCard)original.Clone();

            Assert.IsFalse(copy.IsActive);
        }

        [TestMethod]
        public void ToString_ShouldContainCardNumberAndType()
        {
            var card = new AccessCard("CARD-7", CardType.Admin);

            string text = card.ToString();

            StringAssert.Contains(text, "CARD-7");
            StringAssert.Contains(text, "Admin");
        }
    }
}