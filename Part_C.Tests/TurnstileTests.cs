using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UniversityAccessSystem;

namespace UniversityAccessSystem.Tests
{
    [TestClass]
    public class TurnstileTests
    {
        [TestMethod]
        public void Constructor_ValidData_ShouldInitializeTurnstileAsLocked()
        {
            var turnstile = new Turnstile(1, "Головний корпус");

            Assert.AreEqual(1, turnstile.TurnstileId);
            Assert.AreEqual("Головний корпус", turnstile.Location);
            Assert.IsTrue(turnstile.IsLocked);
        }

        [TestMethod]
        public void Unlock_WhenCalled_ShouldUnlockTurnstile()
        {
            var turnstile = new Turnstile(2, "Лабораторний корпус");

            turnstile.Unlock();

            Assert.IsFalse(turnstile.IsLocked);
        }

        [TestMethod]
        public void Lock_AfterUnlock_ShouldLockTurnstileAgain()
        {
            var turnstile = new Turnstile(3, "Корпус");
            turnstile.Unlock();

            turnstile.Lock();

            Assert.IsTrue(turnstile.IsLocked);
        }

        [TestMethod]
        public void Unlock_CalledTwice_ShouldIncreasePassCountTwice()
        {
            var turnstile = new Turnstile(4, "Корпус");

            turnstile.Unlock();
            turnstile.Unlock();

            Assert.AreEqual(2, turnstile.PassCount);
        }

        [TestMethod]
        public void Constructor_InvalidId_ShouldThrowArgumentOutOfRangeException()
        {
            TestHelper.AssertThrows<ArgumentOutOfRangeException>(() => new Turnstile(0, "Корпус"));
            TestHelper.AssertThrows<ArgumentOutOfRangeException>(() => new Turnstile(-5, "Корпус"));
        }

        [TestMethod]
        public void Constructor_EmptyLocation_ShouldThrowArgumentException()
        {
            TestHelper.AssertThrows<ArgumentException>(() => new Turnstile(1, ""));
        }

        [TestMethod]
        public void TurnstileId_Setter_ShouldChangeBaseId()
        {
            var turnstile = new Turnstile(1, "Корпус");

            turnstile.TurnstileId = 7;

            Assert.AreEqual(7, turnstile.Id);
        }

        [TestMethod]
        public void PointTypeAndRequiredLevel_ShouldBeTurnstileValues()
        {
            var turnstile = new Turnstile(1, "Корпус");

            Assert.AreEqual("Турнікет", turnstile.PointType);
            Assert.AreEqual(1, turnstile.RequiredLevel);
        }

        [TestMethod]
        public void CanPass_ActiveCardOfAnyType_ShouldReturnTrue()
        {
            var turnstile = new Turnstile(1, "Корпус");

            Assert.IsTrue(turnstile.CanPass(new AccessCard("A", CardType.Guest)));
            Assert.IsTrue(turnstile.CanPass(new AccessCard("B", CardType.Student)));
            Assert.IsTrue(turnstile.CanPass(new AccessCard("C", CardType.Teacher)));
            Assert.IsTrue(turnstile.CanPass(new AccessCard("D", CardType.Admin)));
        }

        [TestMethod]
        public void CanPass_BlockedCardOrNull_ShouldReturnFalse()
        {
            var turnstile = new Turnstile(1, "Корпус");
            var card = new AccessCard("A", CardType.Admin);
            card.BlockCard();

            Assert.IsFalse(turnstile.CanPass(card));
            Assert.IsFalse(turnstile.CanPass(null));
        }

        [TestMethod]
        public void ShowInfo_LockedAndUnlocked_ShouldReflectState()
        {
            var turnstile = new Turnstile(1, "Головний корпус");

            string locked = turnstile.ShowInfo();
            turnstile.Unlock();
            string unlocked = turnstile.ShowInfo();

            StringAssert.Contains(locked, "Головний корпус");
            StringAssert.Contains(locked, "закрито");
            StringAssert.Contains(unlocked, "відкрито");
        }
    }
}