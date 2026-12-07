using Microsoft.VisualStudio.TestTools.UnitTesting;
using UniversityAccessSystem;

namespace UniversityAccessSystem.Tests
{
    [TestClass]
    public class UniversitySystemTests
    {
        [TestMethod]
        public void Authorize_ValidCardNumber_ShouldReturnTrueOrFalse()
        {
            // Arrange (Підготовка)
            var universitySystem = new UniversitySystem("ХАІ");
            string testCardNum = "CARD-12345";

            // Act & Assert (Дія та перевірка)
            bool result = universitySystem.Authorize(testCardNum);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void LogEvent_ValidMessage_ShouldNotThrowNullReference()
        {
            // Arrange
            var universitySystem = new UniversitySystem("ХАІ");
            string message = "Студент пройшов через турнікет №1";

            // Act & Assert
            universitySystem.LogEvent(message);
        }

        [TestMethod]
        public void AccessCard_BlockCard_ShouldChangeStatus()
        {
            // Arrange
            var card = new AccessCard("CARD-999", CardType.Student);

            // Act
            card.BlockCard();

            // Assert
            Assert.IsFalse(card.IsActive);
        }
    }

    [TestClass]
    public class AccessCardTests
    {
        [TestMethod]
        public void Constructor_ValidData_ShouldInitializeCardAsActive()
        {
            // Arrange & Act
            var card = new AccessCard("CARD-101", CardType.Student);

            // Assert
            Assert.AreEqual("CARD-101", card.CardNumber);
            Assert.AreEqual(CardType.Student, card.Type);
            Assert.IsTrue(card.IsActive);
        }

        [TestMethod]
        public void BlockCard_WhenCalled_ShouldDeactivateCard()
        {
            // Arrange
            var card = new AccessCard("CARD-102", CardType.Teacher);

            // Act
            card.BlockCard();

            // Assert
            Assert.IsFalse(card.IsActive);
        }
    }

    [TestClass]
    public class PersonTests
    {
        [TestMethod]
        public void Constructor_ValidData_ShouldSetPropertiesAndCard()
        {
            // Arrange
            var card = new AccessCard("CARD-201", CardType.Student);

            // Act
            var person = new Person("Олена Коваленко", "Програмна інженерія", card);

            // Assert
            Assert.AreEqual("Олена Коваленко", person.FullName);
            Assert.AreEqual("Програмна інженерія", person.Department);
            Assert.AreSame(card, person.Card);
        }
    }

    [TestClass]
    public class TurnstileTests
    {
        [TestMethod]
        public void Constructor_ValidData_ShouldInitializeTurnstileAsLocked()
        {
            // Arrange & Act
            var turnstile = new Turnstile(1, "Головний корпус");

            // Assert
            Assert.AreEqual(1, turnstile.TurnstileId);
            Assert.AreEqual("Головний корпус", turnstile.Location);
            Assert.IsTrue(turnstile.IsLocked);
        }

        [TestMethod]
        public void Unlock_WhenCalled_ShouldUnlockTurnstile()
        {
            // Arrange
            var turnstile = new Turnstile(2, "Лабораторний корпус");

            // Act
            turnstile.Unlock();

            // Assert
            Assert.IsFalse(turnstile.IsLocked);
        }
    }
}