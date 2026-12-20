using System;
using System.Linq;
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
            var universitySystem = new UniversitySystem("ХАІ");
            string testCardNum = "CARD-12345";

            bool result = universitySystem.Authorize(testCardNum);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void LogEvent_ValidMessage_ShouldNotThrowNullReference()
        {
            var universitySystem = new UniversitySystem("ХАІ");
            string message = "Студент пройшов через турнікет №1";

            universitySystem.LogEvent(message);
        }

        [TestMethod]
        public void AccessCard_BlockCard_ShouldChangeStatus()
        {
            var card = new AccessCard("CARD-999", CardType.Student);

            card.BlockCard();

            Assert.IsFalse(card.IsActive);
        }

        [TestMethod]
        public void Constructor_ValidName_ShouldSetNameAndEmptyCollections()
        {
            var system = new UniversitySystem("ХАІ");

            Assert.AreEqual("ХАІ", system.UniversityName);
            Assert.AreEqual(0, system.RegisteredPersons.Count);
            Assert.AreEqual(0, system.AccessPoints.Count);
            Assert.AreEqual(0, system.Turnstiles.Count);
        }

        [TestMethod]
        public void Constructor_EmptyName_ShouldThrowArgumentException()
        {
            TestHelper.AssertThrows<ArgumentException>(() => new UniversitySystem(""));
        }

        [TestMethod]
        public void RegisterPerson_ValidPerson_ShouldAddToList()
        {
            var system = new UniversitySystem("ХАІ");
            var person = new Person("Олена Коваленко", "ПІ", new AccessCard("CARD-1", CardType.Student));

            system.RegisterPerson(person);

            Assert.AreEqual(1, system.RegisteredPersons.Count);
            Assert.AreSame(person, system.RegisteredPersons[0]);
        }

        [TestMethod]
        public void RegisterPerson_Null_ShouldThrowArgumentNullException()
        {
            var system = new UniversitySystem("ХАІ");

            TestHelper.AssertThrows<ArgumentNullException>(() => system.RegisterPerson(null));
        }

        [TestMethod]
        public void RegisterPerson_DuplicateCardNumber_ShouldThrowInvalidOperationException()
        {
            var system = new UniversitySystem("ХАІ");
            system.RegisterPerson(new Person("Перший", "ПІ", new AccessCard("CARD-1", CardType.Student)));
            var second = new Person("Другий", "ПІ", new AccessCard("CARD-1", CardType.Teacher));

            TestHelper.AssertThrows<InvalidOperationException>(() => system.RegisterPerson(second));
        }

        [TestMethod]
        public void FindByCard_ExistingCard_ShouldReturnPerson()
        {
            var system = new UniversitySystem("ХАІ");
            var person = new Person("Олена Коваленко", "ПІ", new AccessCard("CARD-1", CardType.Student));
            system.RegisterPerson(person);

            Assert.AreSame(person, system.FindByCard("CARD-1"));
        }

        [TestMethod]
        public void FindByCard_DifferentCaseAndSpaces_ShouldStillFindPerson()
        {
            var system = new UniversitySystem("ХАІ");
            var person = new Person("Олена Коваленко", "ПІ", new AccessCard("CARD-1", CardType.Student));
            system.RegisterPerson(person);

            Assert.AreSame(person, system.FindByCard("  card-1 "));
        }

        [TestMethod]
        public void FindByCard_UnknownOrEmpty_ShouldReturnNull()
        {
            var system = new UniversitySystem("ХАІ");

            Assert.IsNull(system.FindByCard("UNKNOWN"));
            Assert.IsNull(system.FindByCard(""));
            Assert.IsNull(system.FindByCard(null));
        }

        [TestMethod]
        public void Authorize_RegisteredActiveCard_ShouldReturnTrue()
        {
            var system = new UniversitySystem("ХАІ");
            system.RegisterPerson(new Person("Олена", "ПІ", new AccessCard("CARD-1", CardType.Student)));

            Assert.IsTrue(system.Authorize("CARD-1"));
        }

        [TestMethod]
        public void Authorize_BlockedCard_ShouldReturnFalse()
        {
            var system = new UniversitySystem("ХАІ");
            var card = new AccessCard("CARD-1", CardType.Student);
            system.RegisterPerson(new Person("Олена", "ПІ", card));
            card.BlockCard();

            Assert.IsFalse(system.Authorize("CARD-1"));
        }

        [TestMethod]
        public void AddAccessPoint_ValidPoint_ShouldAddToList()
        {
            var system = new UniversitySystem("ХАІ");
            var turnstile = new Turnstile(1, "Головний корпус");

            system.AddAccessPoint(turnstile);

            Assert.AreEqual(1, system.AccessPoints.Count);
            Assert.AreSame(turnstile, system.FindAccessPoint(1));
        }

        [TestMethod]
        public void AddAccessPoint_DuplicateId_ShouldThrowInvalidOperationException()
        {
            var system = new UniversitySystem("ХАІ");
            system.AddAccessPoint(new Turnstile(1, "Головний корпус"));

            TestHelper.AssertThrows<InvalidOperationException>(
                () => system.AddAccessPoint(new ClassroomDoor(1, "Корпус 2", "101")));
        }

        [TestMethod]
        public void AddAccessPoint_Null_ShouldThrowArgumentNullException()
        {
            var system = new UniversitySystem("ХАІ");

            TestHelper.AssertThrows<ArgumentNullException>(() => system.AddAccessPoint(null));
        }

        [TestMethod]
        public void FindAccessPoint_UnknownId_ShouldReturnNull()
        {
            var system = new UniversitySystem("ХАІ");

            Assert.IsNull(system.FindAccessPoint(999));
        }

        [TestMethod]
        public void Turnstiles_MixedAccessPoints_ShouldReturnOnlyTurnstiles()
        {
            var system = new UniversitySystem("ХАІ");
            system.AddAccessPoint(new Turnstile(1, "Головний корпус"));
            system.AddAccessPoint(new ClassroomDoor(2, "Корпус 1", "305"));
            system.AddAccessPoint(new Turnstile(3, "Лабораторний корпус"));

            Assert.AreEqual(3, system.AccessPoints.Count);
            Assert.AreEqual(2, system.Turnstiles.Count);
        }

        [TestMethod]
        public void AuthorizeAt_AllowedCard_ShouldReturnTrueAndRelockPoint()
        {
            var system = new UniversitySystem("ХАІ");
            var turnstile = new Turnstile(1, "Головний корпус");
            system.AddAccessPoint(turnstile);
            system.RegisterPerson(new Person("Олена", "ПІ", new AccessCard("CARD-1", CardType.Student)));

            bool result = system.AuthorizeAt(1, "CARD-1");

            Assert.IsTrue(result);
            Assert.AreEqual(1, turnstile.PassCount);
            Assert.IsTrue(turnstile.IsLocked);
        }

        [TestMethod]
        public void AuthorizeAt_InsufficientLevel_ShouldReturnFalse()
        {
            var system = new UniversitySystem("ХАІ");
            var server = new ServerRoomDoor(1, "Підвал");
            system.AddAccessPoint(server);
            system.RegisterPerson(new Person("Олена", "ПІ", new AccessCard("CARD-1", CardType.Student)));

            Assert.IsFalse(system.AuthorizeAt(1, "CARD-1"));
            Assert.AreEqual(0, server.PassCount);
        }

        [TestMethod]
        public void AuthorizeAt_BlockedCard_ShouldReturnFalse()
        {
            var system = new UniversitySystem("ХАІ");
            var card = new AccessCard("CARD-1", CardType.Admin);
            system.AddAccessPoint(new Turnstile(1, "Головний корпус"));
            system.RegisterPerson(new Person("Марія", "Адміністрація", card));
            card.BlockCard();

            Assert.IsFalse(system.AuthorizeAt(1, "CARD-1"));
        }

        [TestMethod]
        public void AuthorizeAt_UnknownPointOrCard_ShouldReturnFalse()
        {
            var system = new UniversitySystem("ХАІ");
            system.AddAccessPoint(new Turnstile(1, "Головний корпус"));
            system.RegisterPerson(new Person("Олена", "ПІ", new AccessCard("CARD-1", CardType.Student)));

            Assert.IsFalse(system.AuthorizeAt(99, "CARD-1"));
            Assert.IsFalse(system.AuthorizeAt(1, "NO-CARD"));
        }

        [TestMethod]
        public void LogEvent_Message_ShouldBeAddedToEventLog()
        {
            var system = new UniversitySystem("ХАІ");
            int before = system.EventLog.Count;

            system.LogEvent("Тестова подія");

            Assert.AreEqual(before + 1, system.EventLog.Count);
            StringAssert.Contains(system.EventLog.Last(), "Тестова подія");
        }

        [TestMethod]
        public void RegisterPerson_ShouldWriteRecordToEventLog()
        {
            var system = new UniversitySystem("ХАІ");
            int before = system.EventLog.Count;

            system.RegisterPerson(new Person("Олена", "ПІ", new AccessCard("CARD-1", CardType.Student)));

            Assert.IsTrue(system.EventLog.Count > before);
        }

        [TestMethod]
        public void Enumeration_ShouldIterateOverRegisteredPersons()
        {
            var system = new UniversitySystem("ХАІ");
            system.RegisterPerson(new Person("А", "ПІ", new AccessCard("C-1", CardType.Student)));
            system.RegisterPerson(new Person("Б", "ПІ", new AccessCard("C-2", CardType.Teacher)));

            int count = 0;
            foreach (Person p in system) count++;

            Assert.AreEqual(2, count);
        }

        [TestMethod]
        public void InterfaceVariables_ShouldWorkPolymorphically()
        {
            var system = new UniversitySystem("ХАІ");
            system.RegisterPerson(new Person("Олена", "ПІ", new AccessCard("CARD-1", CardType.Student)));

            IAccessAuthorized auth = system;
            ILoggable logger = system;
            logger.LogEvent("Через інтерфейс");

            Assert.IsTrue(auth.Authorize("CARD-1"));
            Assert.IsFalse(auth.Authorize("CARD-2"));
            Assert.IsTrue(system.EventLog.Any(e => e.Contains("Через інтерфейс")));
        }

        [TestMethod]
        public void Authorize_RaisesAccessEvaluatedEvent_WithExpectedArguments()
        {
            var system = new UniversitySystem("ХАІ");
            var card = new AccessCard("CARD-101", CardType.Student);
            system.RegisterPerson(new Student("Олена Коваленко", "ПІ", card, "621п"));

            string? capturedCard = null;
            int? capturedPointId = 99;
            bool? capturedGranted = null;
            string? capturedReason = null;
            int eventCount = 0;

            system.AccessEvaluated += (cardNum, pointId, granted, reason) =>
            {
                eventCount++;
                capturedCard = cardNum;
                capturedPointId = pointId;
                capturedGranted = granted;
                capturedReason = reason;
            };

            bool result = system.Authorize("CARD-101");

            Assert.IsTrue(result);
            Assert.AreEqual(1, eventCount);
            Assert.AreEqual("CARD-101", capturedCard);
            Assert.IsNull(capturedPointId);
            Assert.IsTrue(capturedGranted);
            Assert.IsNotNull(capturedReason);
        }

        [TestMethod]
        public void AuthorizeAt_RaisesAccessEvaluatedEvent_ForAllowedAndDeniedAccess()
        {
            var system = new UniversitySystem("ХАІ");
            system.AddAccessPoint(new ClassroomDoor(3, "3 поверх", "305"));
            system.RegisterPerson(new Student("Олена Коваленко", "ПІ",
                new AccessCard("CARD-101", CardType.Student), "621п"));
            system.RegisterPerson(new Person("Андрій Гість", "Зовнішній",
                new AccessCard("CARD-104", CardType.Guest)));

            var decisions = new List<(string Card, int? PointId, bool Granted)>();
            system.AccessEvaluated += (cardNum, pointId, granted, _) =>
                decisions.Add((cardNum, pointId, granted));

            bool allowed = system.AuthorizeAt(3, "CARD-101");
            bool denied = system.AuthorizeAt(3, "CARD-104");

            Assert.IsTrue(allowed);
            Assert.IsFalse(denied);
            Assert.AreEqual(2, decisions.Count);
            Assert.AreEqual(("CARD-101", 3, true), decisions[0]);
            Assert.AreEqual(("CARD-104", 3, false), decisions[1]);
        }

        [TestMethod]
        public void BlockCard_RaisesCardBlockedEvent_AndDeactivatesCard()
        {
            var system = new UniversitySystem("ХАІ");
            var card = new AccessCard("CARD-101", CardType.Student);
            system.RegisterPerson(new Student("Олена Коваленко", "ПІ", card, "621п"));

            AccessCard? blockedCard = null;
            Person? owner = null;
            int eventCount = 0;

            system.CardBlocked += (c, p) =>
            {
                eventCount++;
                blockedCard = c;
                owner = p;
            };

            bool blocked = system.BlockCard("CARD-101");

            Assert.IsTrue(blocked);
            Assert.AreEqual(1, eventCount);
            Assert.IsNotNull(blockedCard);
            Assert.IsFalse(blockedCard!.IsActive);
            Assert.IsNotNull(owner);
            Assert.AreEqual("Олена Коваленко", owner!.FullName);
        }

        [TestMethod]
        public void FindPersonsBy_UsesPredicateDelegate_ToFilterRegisteredPersons()
        {
            var system = new UniversitySystem("ХАІ");
            system.RegisterPerson(new Student("Олена Коваленко", "ПІ",
                new AccessCard("CARD-101", CardType.Student), "621п"));
            system.RegisterPerson(new Person("Андрій Гість", "Зовнішній",
                new AccessCard("CARD-104", CardType.Guest)));
            system.BlockCard("CARD-104");

            Predicate<Person> hasActiveCard = p => p.Card.IsActive;
            List<Person> activePersons = system.FindPersonsBy(hasActiveCard);

            Assert.AreEqual(1, activePersons.Count);
            Assert.AreEqual("Олена Коваленко", activePersons[0].FullName);
        }

        [TestMethod]
        public void AuthorizeAt_UsesCustomAccessCheckFuncDelegate_WhenConfigured()
        {
            var system = new UniversitySystem("ХАІ");
            system.AddAccessPoint(new Turnstile(1, "Головний корпус"));
            system.RegisterPerson(new Student("Олена Коваленко", "ПІ",
                new AccessCard("CARD-101", CardType.Student), "621п"));

            system.CustomAccessCheck = (card, point) => point.Id != 1;

            bool result = system.AuthorizeAt(1, "CARD-101");

            Assert.IsFalse(result);
        }
    }
}