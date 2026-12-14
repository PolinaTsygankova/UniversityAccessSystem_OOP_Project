//using System;
//using System.Collections.Generic;
//using System.Linq;
//using Microsoft.VisualStudio.TestTools.UnitTesting;
//using UniversityAccessSystem;

//namespace UniversityAccessSystem.Tests
//{
//    internal static class TestHelper
//    {
//        public static void AssertThrows<T>(Action action) where T : Exception
//        {
//            try
//            {
//                action();
//            }
//            catch (Exception ex)
//            {
//                if (ex is T) return;
//                Assert.Fail($"Очікувався {typeof(T).Name}, але отримано {ex.GetType().Name}.");
//            }
//            Assert.Fail($"Очікувався {typeof(T).Name}, але виняток не було згенеровано.");
//        }
//    }

//    // =====================================================================
//    //                          UniversitySystem
//    // =====================================================================
//    [TestClass]
//    public class UniversitySystemTests
//    {
//        [TestMethod]
//        public void Authorize_ValidCardNumber_ShouldReturnTrueOrFalse()
//        {
//            // Arrange (Підготовка)
//            var universitySystem = new UniversitySystem("ХАІ");
//            string testCardNum = "CARD-12345";

//            // Act & Assert (Дія та перевірка)
//            bool result = universitySystem.Authorize(testCardNum);

//            Assert.IsFalse(result);
//        }

//        [TestMethod]
//        public void LogEvent_ValidMessage_ShouldNotThrowNullReference()
//        {
//            // Arrange
//            var universitySystem = new UniversitySystem("ХАІ");
//            string message = "Студент пройшов через турнікет №1";

//            // Act & Assert
//            universitySystem.LogEvent(message);
//        }

//        [TestMethod]
//        public void AccessCard_BlockCard_ShouldChangeStatus()
//        {
//            // Arrange
//            var card = new AccessCard("CARD-999", CardType.Student);

//            // Act
//            card.BlockCard();

//            // Assert
//            Assert.IsFalse(card.IsActive);
//        }

//        [TestMethod]
//        public void Constructor_ValidName_ShouldSetNameAndEmptyCollections()
//        {
//            var system = new UniversitySystem("ХАІ");

//            Assert.AreEqual("ХАІ", system.UniversityName);
//            Assert.AreEqual(0, system.RegisteredPersons.Count);
//            Assert.AreEqual(0, system.AccessPoints.Count);
//            Assert.AreEqual(0, system.Turnstiles.Count);
//        }

//        [TestMethod]
//        public void Constructor_EmptyName_ShouldThrowArgumentException()
//        {
//            TestHelper.AssertThrows<ArgumentException>(() => new UniversitySystem(""));
//        }

//        [TestMethod]
//        public void RegisterPerson_ValidPerson_ShouldAddToList()
//        {
//            var system = new UniversitySystem("ХАІ");
//            var person = new Person("Олена Коваленко", "ПІ", new AccessCard("CARD-1", CardType.Student));

//            system.RegisterPerson(person);

//            Assert.AreEqual(1, system.RegisteredPersons.Count);
//            Assert.AreSame(person, system.RegisteredPersons[0]);
//        }

//        [TestMethod]
//        public void RegisterPerson_Null_ShouldThrowArgumentNullException()
//        {
//            var system = new UniversitySystem("ХАІ");

//            TestHelper.AssertThrows<ArgumentNullException>(() => system.RegisterPerson(null));
//        }

//        [TestMethod]
//        public void RegisterPerson_DuplicateCardNumber_ShouldThrowInvalidOperationException()
//        {
//            var system = new UniversitySystem("ХАІ");
//            system.RegisterPerson(new Person("Перший", "ПІ", new AccessCard("CARD-1", CardType.Student)));
//            var second = new Person("Другий", "ПІ", new AccessCard("CARD-1", CardType.Teacher));

//            TestHelper.AssertThrows<InvalidOperationException>(() => system.RegisterPerson(second));
//        }

//        [TestMethod]
//        public void FindByCard_ExistingCard_ShouldReturnPerson()
//        {
//            var system = new UniversitySystem("ХАІ");
//            var person = new Person("Олена Коваленко", "ПІ", new AccessCard("CARD-1", CardType.Student));
//            system.RegisterPerson(person);

//            Assert.AreSame(person, system.FindByCard("CARD-1"));
//        }

//        [TestMethod]
//        public void FindByCard_DifferentCaseAndSpaces_ShouldStillFindPerson()
//        {
//            var system = new UniversitySystem("ХАІ");
//            var person = new Person("Олена Коваленко", "ПІ", new AccessCard("CARD-1", CardType.Student));
//            system.RegisterPerson(person);

//            Assert.AreSame(person, system.FindByCard("  card-1 "));
//        }

//        [TestMethod]
//        public void FindByCard_UnknownOrEmpty_ShouldReturnNull()
//        {
//            var system = new UniversitySystem("ХАІ");

//            Assert.IsNull(system.FindByCard("UNKNOWN"));
//            Assert.IsNull(system.FindByCard(""));
//            Assert.IsNull(system.FindByCard(null));
//        }

//        [TestMethod]
//        public void Authorize_RegisteredActiveCard_ShouldReturnTrue()
//        {
//            var system = new UniversitySystem("ХАІ");
//            system.RegisterPerson(new Person("Олена", "ПІ", new AccessCard("CARD-1", CardType.Student)));

//            Assert.IsTrue(system.Authorize("CARD-1"));
//        }

//        [TestMethod]
//        public void Authorize_BlockedCard_ShouldReturnFalse()
//        {
//            var system = new UniversitySystem("ХАІ");
//            var card = new AccessCard("CARD-1", CardType.Student);
//            system.RegisterPerson(new Person("Олена", "ПІ", card));
//            card.BlockCard();

//            Assert.IsFalse(system.Authorize("CARD-1"));
//        }

//        [TestMethod]
//        public void AddAccessPoint_ValidPoint_ShouldAddToList()
//        {
//            var system = new UniversitySystem("ХАІ");
//            var turnstile = new Turnstile(1, "Головний корпус");

//            system.AddAccessPoint(turnstile);

//            Assert.AreEqual(1, system.AccessPoints.Count);
//            Assert.AreSame(turnstile, system.FindAccessPoint(1));
//        }

//        [TestMethod]
//        public void AddAccessPoint_DuplicateId_ShouldThrowInvalidOperationException()
//        {
//            var system = new UniversitySystem("ХАІ");
//            system.AddAccessPoint(new Turnstile(1, "Головний корпус"));

//            TestHelper.AssertThrows<InvalidOperationException>(
//                () => system.AddAccessPoint(new ClassroomDoor(1, "Корпус 2", "101")));
//        }

//        [TestMethod]
//        public void AddAccessPoint_Null_ShouldThrowArgumentNullException()
//        {
//            var system = new UniversitySystem("ХАІ");

//            TestHelper.AssertThrows<ArgumentNullException>(() => system.AddAccessPoint(null));
//        }

//        [TestMethod]
//        public void FindAccessPoint_UnknownId_ShouldReturnNull()
//        {
//            var system = new UniversitySystem("ХАІ");

//            Assert.IsNull(system.FindAccessPoint(999));
//        }

//        [TestMethod]
//        public void Turnstiles_MixedAccessPoints_ShouldReturnOnlyTurnstiles()
//        {
//            var system = new UniversitySystem("ХАІ");
//            system.AddAccessPoint(new Turnstile(1, "Головний корпус"));
//            system.AddAccessPoint(new ClassroomDoor(2, "Корпус 1", "305"));
//            system.AddAccessPoint(new Turnstile(3, "Лабораторний корпус"));

//            Assert.AreEqual(3, system.AccessPoints.Count);
//            Assert.AreEqual(2, system.Turnstiles.Count);
//        }

//        [TestMethod]
//        public void AuthorizeAt_AllowedCard_ShouldReturnTrueAndRelockPoint()
//        {
//            var system = new UniversitySystem("ХАІ");
//            var turnstile = new Turnstile(1, "Головний корпус");
//            system.AddAccessPoint(turnstile);
//            system.RegisterPerson(new Person("Олена", "ПІ", new AccessCard("CARD-1", CardType.Student)));

//            bool result = system.AuthorizeAt(1, "CARD-1");

//            Assert.IsTrue(result);
//            Assert.AreEqual(1, turnstile.PassCount);
//            Assert.IsTrue(turnstile.IsLocked); // після проходу точка знову закрита
//        }

//        [TestMethod]
//        public void AuthorizeAt_InsufficientLevel_ShouldReturnFalse()
//        {
//            var system = new UniversitySystem("ХАІ");
//            var server = new ServerRoomDoor(1, "Підвал");
//            system.AddAccessPoint(server);
//            system.RegisterPerson(new Person("Олена", "ПІ", new AccessCard("CARD-1", CardType.Student)));

//            Assert.IsFalse(system.AuthorizeAt(1, "CARD-1"));
//            Assert.AreEqual(0, server.PassCount);
//        }

//        [TestMethod]
//        public void AuthorizeAt_BlockedCard_ShouldReturnFalse()
//        {
//            var system = new UniversitySystem("ХАІ");
//            var card = new AccessCard("CARD-1", CardType.Admin);
//            system.AddAccessPoint(new Turnstile(1, "Головний корпус"));
//            system.RegisterPerson(new Person("Марія", "Адміністрація", card));
//            card.BlockCard();

//            Assert.IsFalse(system.AuthorizeAt(1, "CARD-1"));
//        }

//        [TestMethod]
//        public void AuthorizeAt_UnknownPointOrCard_ShouldReturnFalse()
//        {
//            var system = new UniversitySystem("ХАІ");
//            system.AddAccessPoint(new Turnstile(1, "Головний корпус"));
//            system.RegisterPerson(new Person("Олена", "ПІ", new AccessCard("CARD-1", CardType.Student)));

//            Assert.IsFalse(system.AuthorizeAt(99, "CARD-1"));   // невідома точка
//            Assert.IsFalse(system.AuthorizeAt(1, "NO-CARD"));   // невідома картка
//        }

//        [TestMethod]
//        public void LogEvent_Message_ShouldBeAddedToEventLog()
//        {
//            var system = new UniversitySystem("ХАІ");
//            int before = system.EventLog.Count;

//            system.LogEvent("Тестова подія");

//            Assert.AreEqual(before + 1, system.EventLog.Count);
//            StringAssert.Contains(system.EventLog.Last(), "Тестова подія");
//        }

//        [TestMethod]
//        public void RegisterPerson_ShouldWriteRecordToEventLog()
//        {
//            var system = new UniversitySystem("ХАІ");
//            int before = system.EventLog.Count;

//            system.RegisterPerson(new Person("Олена", "ПІ", new AccessCard("CARD-1", CardType.Student)));

//            Assert.IsTrue(system.EventLog.Count > before);
//        }

//        [TestMethod]
//        public void Enumeration_ShouldIterateOverRegisteredPersons()
//        {
//            var system = new UniversitySystem("ХАІ");
//            system.RegisterPerson(new Person("А", "ПІ", new AccessCard("C-1", CardType.Student)));
//            system.RegisterPerson(new Person("Б", "ПІ", new AccessCard("C-2", CardType.Teacher)));

//            int count = 0;
//            foreach (Person p in system) count++;

//            Assert.AreEqual(2, count);
//        }

//        [TestMethod]
//        public void InterfaceVariables_ShouldWorkPolymorphically()
//        {
//            var system = new UniversitySystem("ХАІ");
//            system.RegisterPerson(new Person("Олена", "ПІ", new AccessCard("CARD-1", CardType.Student)));

//            IAccessAuthorized auth = system;
//            ILoggable logger = system;
//            logger.LogEvent("Через інтерфейс");

//            Assert.IsTrue(auth.Authorize("CARD-1"));
//            Assert.IsFalse(auth.Authorize("CARD-2"));
//            Assert.IsTrue(system.EventLog.Any(e => e.Contains("Через інтерфейс")));
//        }
//    }

//    // =====================================================================
//    //                              AccessCard
//    // =====================================================================
//    [TestClass]
//    public class AccessCardTests
//    {
//        [TestMethod]
//        public void Constructor_ValidData_ShouldInitializeCardAsActive()
//        {
//            // Arrange & Act
//            var card = new AccessCard("CARD-101", CardType.Student);

//            // Assert
//            Assert.AreEqual("CARD-101", card.CardNumber);
//            Assert.AreEqual(CardType.Student, card.Type);
//            Assert.IsTrue(card.IsActive);
//        }

//        [TestMethod]
//        public void BlockCard_WhenCalled_ShouldDeactivateCard()
//        {
//            // Arrange
//            var card = new AccessCard("CARD-102", CardType.Teacher);

//            // Act
//            card.BlockCard();

//            // Assert
//            Assert.IsFalse(card.IsActive);
//        }

//        [TestMethod]
//        public void Constructor_EmptyOrNullNumber_ShouldThrowArgumentException()
//        {
//            TestHelper.AssertThrows<ArgumentException>(() => new AccessCard("", CardType.Student));
//            TestHelper.AssertThrows<ArgumentException>(() => new AccessCard("   ", CardType.Student));
//            TestHelper.AssertThrows<ArgumentException>(() => new AccessCard(null, CardType.Student));
//        }

//        [TestMethod]
//        public void CardNumber_WithSpaces_ShouldBeTrimmed()
//        {
//            var card = new AccessCard("  CARD-1  ", CardType.Guest);

//            Assert.AreEqual("CARD-1", card.CardNumber);
//        }

//        [TestMethod]
//        public void Type_UndefinedEnumValue_ShouldThrowArgumentException()
//        {
//            TestHelper.AssertThrows<ArgumentException>(() => new AccessCard("CARD-1", (CardType)99));
//        }

//        [TestMethod]
//        public void AccessLevel_ForEachCardType_ShouldMatchHierarchy()
//        {
//            Assert.AreEqual(1, new AccessCard("A", CardType.Guest).AccessLevel);
//            Assert.AreEqual(2, new AccessCard("B", CardType.Student).AccessLevel);
//            Assert.AreEqual(3, new AccessCard("C", CardType.Teacher).AccessLevel);
//            Assert.AreEqual(4, new AccessCard("D", CardType.Admin).AccessLevel);
//        }

//        [TestMethod]
//        public void Clone_ShouldReturnIndependentCopyWithSameData()
//        {
//            var original = new AccessCard("CARD-5", CardType.Teacher);

//            var copy = (AccessCard)original.Clone();

//            Assert.AreNotSame(original, copy);
//            Assert.AreEqual(original.CardNumber, copy.CardNumber);
//            Assert.AreEqual(original.Type, copy.Type);
//            Assert.AreEqual(original.IsActive, copy.IsActive);
//        }

//        [TestMethod]
//        public void Clone_ChangingCopy_ShouldNotAffectOriginal()
//        {
//            var original = new AccessCard("CARD-5", CardType.Teacher);
//            var copy = (AccessCard)original.Clone();

//            copy.BlockCard();

//            Assert.IsTrue(original.IsActive);
//            Assert.IsFalse(copy.IsActive);
//        }

//        [TestMethod]
//        public void Clone_BlockedCard_ShouldPreserveBlockedState()
//        {
//            var original = new AccessCard("CARD-6", CardType.Student);
//            original.BlockCard();

//            var copy = (AccessCard)original.Clone();

//            Assert.IsFalse(copy.IsActive);
//        }

//        [TestMethod]
//        public void ToString_ShouldContainCardNumberAndType()
//        {
//            var card = new AccessCard("CARD-7", CardType.Admin);

//            string text = card.ToString();

//            StringAssert.Contains(text, "CARD-7");
//            StringAssert.Contains(text, "Admin");
//        }
//    }

//    // =====================================================================
//    //                       Person, Student, Teacher
//    // =====================================================================
//    [TestClass]
//    public class PersonTests
//    {
//        [TestMethod]
//        public void Constructor_ValidData_ShouldSetPropertiesAndCard()
//        {
//            // Arrange
//            var card = new AccessCard("CARD-201", CardType.Student);

//            // Act
//            var person = new Person("Олена Коваленко", "Програмна інженерія", card);

//            // Assert
//            Assert.AreEqual("Олена Коваленко", person.FullName);
//            Assert.AreEqual("Програмна інженерія", person.Department);
//            Assert.AreSame(card, person.Card);
//        }

//        [TestMethod]
//        public void Constructor_EmptyFullName_ShouldThrowArgumentException()
//        {
//            var card = new AccessCard("CARD-1", CardType.Student);

//            TestHelper.AssertThrows<ArgumentException>(() => new Person("", "ПІ", card));
//        }

//        [TestMethod]
//        public void Constructor_EmptyDepartment_ShouldThrowArgumentException()
//        {
//            var card = new AccessCard("CARD-1", CardType.Student);

//            TestHelper.AssertThrows<ArgumentException>(() => new Person("Олена", "  ", card));
//        }

//        [TestMethod]
//        public void Constructor_NullCard_ShouldThrowArgumentNullException()
//        {
//            TestHelper.AssertThrows<ArgumentNullException>(() => new Person("Олена", "ПІ", null));
//        }

//        [TestMethod]
//        public void FullName_WithSpaces_ShouldBeTrimmed()
//        {
//            var person = new Person("  Олена  ", "ПІ", new AccessCard("CARD-1", CardType.Student));

//            Assert.AreEqual("Олена", person.FullName);
//        }

//        [TestMethod]
//        public void GetRole_BasePerson_ShouldReturnDefaultRole()
//        {
//            var person = new Person("Марія", "Адміністрація", new AccessCard("CARD-1", CardType.Admin));

//            Assert.AreEqual("Особа", person.GetRole());
//        }

//        [TestMethod]
//        public void GetInfo_ShouldContainNameDepartmentAndCardNumber()
//        {
//            var person = new Person("Марія Шевченко", "Адміністрація", new AccessCard("CARD-9", CardType.Admin));

//            string info = person.GetInfo();

//            StringAssert.Contains(info, "Марія Шевченко");
//            StringAssert.Contains(info, "Адміністрація");
//            StringAssert.Contains(info, "CARD-9");
//        }

//        [TestMethod]
//        public void CompareTo_ByFullName_ShouldOrderAlphabetically()
//        {
//            var a = new Person("Анна", "ПІ", new AccessCard("C-1", CardType.Student));
//            var b = new Person("Борис", "ПІ", new AccessCard("C-2", CardType.Student));

//            Assert.IsTrue(a.CompareTo(b) < 0);
//            Assert.IsTrue(b.CompareTo(a) > 0);
//            Assert.AreEqual(0, a.CompareTo(new Person("анна", "ІТ", new AccessCard("C-3", CardType.Guest))));
//        }

//        [TestMethod]
//        public void CompareTo_Null_ShouldReturnPositive()
//        {
//            var person = new Person("Анна", "ПІ", new AccessCard("C-1", CardType.Student));

//            Assert.IsTrue(person.CompareTo(null) > 0);
//        }

//        [TestMethod]
//        public void Sort_ListOfPersons_ShouldUseIComparable()
//        {
//            var list = new List<Person>
//            {
//                new Person("Василь", "ПІ", new AccessCard("C-1", CardType.Student)),
//                new Person("Анна", "ПІ", new AccessCard("C-2", CardType.Student)),
//                new Person("Борис", "ПІ", new AccessCard("C-3", CardType.Student))
//            };

//            list.Sort();

//            Assert.AreEqual("Анна", list[0].FullName);
//            Assert.AreEqual("Борис", list[1].FullName);
//            Assert.AreEqual("Василь", list[2].FullName);
//        }
//    }

//    [TestClass]
//    public class StudentTests
//    {
//        [TestMethod]
//        public void Constructor_ValidData_ShouldSetGroupAndBaseProperties()
//        {
//            var card = new AccessCard("CARD-1", CardType.Student);

//            var student = new Student("Олена Коваленко", "ПІ", card, "621п");

//            Assert.AreEqual("621п", student.Group);
//            Assert.AreEqual("Олена Коваленко", student.FullName);
//            Assert.AreSame(card, student.Card);
//        }

//        [TestMethod]
//        public void GetRole_ShouldReturnStudent()
//        {
//            var student = new Student("Олена", "ПІ", new AccessCard("CARD-1", CardType.Student), "621п");

//            Assert.AreEqual("Студент", student.GetRole());
//        }

//        [TestMethod]
//        public void GetInfo_ShouldContainGroup()
//        {
//            var student = new Student("Олена", "ПІ", new AccessCard("CARD-1", CardType.Student), "621п");

//            StringAssert.Contains(student.GetInfo(), "621п");
//        }

//        [TestMethod]
//        public void Polymorphism_PersonVariable_ShouldCallStudentOverride()
//        {
//            Person person = new Student("Олена", "ПІ", new AccessCard("CARD-1", CardType.Student), "621п");

//            Assert.AreEqual("Студент", person.GetRole());
//            StringAssert.Contains(person.GetInfo(), "621п");
//            Assert.IsInstanceOfType(person, typeof(Person));
//        }
//    }

//    [TestClass]
//    public class TeacherTests
//    {
//        [TestMethod]
//        public void Constructor_ValidData_ShouldSetPositionAndBaseProperties()
//        {
//            var card = new AccessCard("CARD-2", CardType.Teacher);

//            var teacher = new Teacher("Іван Петренко", "ПІ", card, "доцент");

//            Assert.AreEqual("доцент", teacher.Position);
//            Assert.AreEqual("Іван Петренко", teacher.FullName);
//            Assert.AreSame(card, teacher.Card);
//        }

//        [TestMethod]
//        public void GetRole_ShouldReturnTeacher()
//        {
//            var teacher = new Teacher("Іван", "ПІ", new AccessCard("CARD-2", CardType.Teacher), "доцент");

//            Assert.AreEqual("Викладач", teacher.GetRole());
//        }

//        [TestMethod]
//        public void GetInfo_ShouldContainPosition()
//        {
//            var teacher = new Teacher("Іван", "ПІ", new AccessCard("CARD-2", CardType.Teacher), "доцент");

//            StringAssert.Contains(teacher.GetInfo(), "доцент");
//        }

//        [TestMethod]
//        public void Polymorphism_ListOfPersons_ShouldReturnDifferentRoles()
//        {
//            var people = new List<Person>
//            {
//                new Person("А", "ПІ", new AccessCard("C-1", CardType.Guest)),
//                new Student("Б", "ПІ", new AccessCard("C-2", CardType.Student), "621п"),
//                new Teacher("В", "ПІ", new AccessCard("C-3", CardType.Teacher), "доцент")
//            };

//            var roles = people.Select(p => p.GetRole()).ToList();

//            CollectionAssert.AreEqual(new List<string> { "Особа", "Студент", "Викладач" }, roles);
//        }
//    }

//    // =====================================================================
//    //          AccessPoint (абстрактний клас) та його нащадки
//    // =====================================================================
//    [TestClass]
//    public class TurnstileTests
//    {
//        [TestMethod]
//        public void Constructor_ValidData_ShouldInitializeTurnstileAsLocked()
//        {
//            // Arrange & Act
//            var turnstile = new Turnstile(1, "Головний корпус");

//            // Assert
//            Assert.AreEqual(1, turnstile.TurnstileId);
//            Assert.AreEqual("Головний корпус", turnstile.Location);
//            Assert.IsTrue(turnstile.IsLocked);
//        }

//        [TestMethod]
//        public void Unlock_WhenCalled_ShouldUnlockTurnstile()
//        {
//            // Arrange
//            var turnstile = new Turnstile(2, "Лабораторний корпус");

//            // Act
//            turnstile.Unlock();

//            // Assert
//            Assert.IsFalse(turnstile.IsLocked);
//        }

//        [TestMethod]
//        public void Lock_AfterUnlock_ShouldLockTurnstileAgain()
//        {
//            var turnstile = new Turnstile(3, "Корпус");
//            turnstile.Unlock();

//            turnstile.Lock();

//            Assert.IsTrue(turnstile.IsLocked);
//        }

//        [TestMethod]
//        public void Unlock_CalledTwice_ShouldIncreasePassCountTwice()
//        {
//            var turnstile = new Turnstile(4, "Корпус");

//            turnstile.Unlock();
//            turnstile.Unlock();

//            Assert.AreEqual(2, turnstile.PassCount);
//        }

//        [TestMethod]
//        public void Constructor_InvalidId_ShouldThrowArgumentOutOfRangeException()
//        {
//            TestHelper.AssertThrows<ArgumentOutOfRangeException>(() => new Turnstile(0, "Корпус"));
//            TestHelper.AssertThrows<ArgumentOutOfRangeException>(() => new Turnstile(-5, "Корпус"));
//        }

//        [TestMethod]
//        public void Constructor_EmptyLocation_ShouldThrowArgumentException()
//        {
//            TestHelper.AssertThrows<ArgumentException>(() => new Turnstile(1, ""));
//        }

//        [TestMethod]
//        public void TurnstileId_Setter_ShouldChangeBaseId()
//        {
//            var turnstile = new Turnstile(1, "Корпус");

//            turnstile.TurnstileId = 7;

//            Assert.AreEqual(7, turnstile.Id);
//        }

//        [TestMethod]
//        public void PointTypeAndRequiredLevel_ShouldBeTurnstileValues()
//        {
//            var turnstile = new Turnstile(1, "Корпус");

//            Assert.AreEqual("Турнікет", turnstile.PointType);
//            Assert.AreEqual(1, turnstile.RequiredLevel);
//        }

//        [TestMethod]
//        public void CanPass_ActiveCardOfAnyType_ShouldReturnTrue()
//        {
//            var turnstile = new Turnstile(1, "Корпус");

//            Assert.IsTrue(turnstile.CanPass(new AccessCard("A", CardType.Guest)));
//            Assert.IsTrue(turnstile.CanPass(new AccessCard("B", CardType.Student)));
//            Assert.IsTrue(turnstile.CanPass(new AccessCard("C", CardType.Teacher)));
//            Assert.IsTrue(turnstile.CanPass(new AccessCard("D", CardType.Admin)));
//        }

//        [TestMethod]
//        public void CanPass_BlockedCardOrNull_ShouldReturnFalse()
//        {
//            var turnstile = new Turnstile(1, "Корпус");
//            var card = new AccessCard("A", CardType.Admin);
//            card.BlockCard();

//            Assert.IsFalse(turnstile.CanPass(card));
//            Assert.IsFalse(turnstile.CanPass(null));
//        }

//        [TestMethod]
//        public void ShowInfo_LockedAndUnlocked_ShouldReflectState()
//        {
//            var turnstile = new Turnstile(1, "Головний корпус");

//            string locked = turnstile.ShowInfo();
//            turnstile.Unlock();
//            string unlocked = turnstile.ShowInfo();

//            StringAssert.Contains(locked, "Головний корпус");
//            StringAssert.Contains(locked, "закрито");
//            StringAssert.Contains(unlocked, "відкрито");
//        }
//    }

//    [TestClass]
//    public class ClassroomDoorTests
//    {
//        [TestMethod]
//        public void Constructor_ValidData_ShouldSetPropertiesAndLockDoor()
//        {
//            var door = new ClassroomDoor(5, "Головний корпус, 3 поверх", "305");

//            Assert.AreEqual(5, door.Id);
//            Assert.AreEqual("305", door.RoomNumber);
//            Assert.AreEqual("Головний корпус, 3 поверх", door.Location);
//            Assert.IsTrue(door.IsLocked);
//        }

//        [TestMethod]
//        public void PointTypeAndRequiredLevel_ShouldBeClassroomValues()
//        {
//            var door = new ClassroomDoor(5, "Корпус", "305");

//            Assert.AreEqual("Двері аудиторії", door.PointType);
//            Assert.AreEqual(2, door.RequiredLevel);
//        }

//        [TestMethod]
//        public void CanPass_GuestCard_ShouldReturnFalse()
//        {
//            var door = new ClassroomDoor(5, "Корпус", "305");

//            Assert.IsFalse(door.CanPass(new AccessCard("G", CardType.Guest)));
//        }

//        [TestMethod]
//        public void CanPass_StudentTeacherAdmin_ShouldReturnTrue()
//        {
//            var door = new ClassroomDoor(5, "Корпус", "305");

//            Assert.IsTrue(door.CanPass(new AccessCard("S", CardType.Student)));
//            Assert.IsTrue(door.CanPass(new AccessCard("T", CardType.Teacher)));
//            Assert.IsTrue(door.CanPass(new AccessCard("A", CardType.Admin)));
//        }

//        [TestMethod]
//        public void CanPass_BlockedStudentCard_ShouldReturnFalse()
//        {
//            var door = new ClassroomDoor(5, "Корпус", "305");
//            var card = new AccessCard("S", CardType.Student);
//            card.BlockCard();

//            Assert.IsFalse(door.CanPass(card));
//        }
//    }

//    [TestClass]
//    public class ServerRoomDoorTests
//    {
//        [TestMethod]
//        public void Constructor_ValidData_ShouldStartLockedWithZeroAlerts()
//        {
//            var door = new ServerRoomDoor(9, "Підвал");

//            Assert.IsTrue(door.IsLocked);
//            Assert.AreEqual(0, door.OpenAlerts);
//            Assert.AreEqual(0, door.PassCount);
//        }

//        [TestMethod]
//        public void PointTypeAndRequiredLevel_ShouldBeServerRoomValues()
//        {
//            var door = new ServerRoomDoor(9, "Підвал");

//            Assert.AreEqual("Серверна", door.PointType);
//            Assert.AreEqual(4, door.RequiredLevel);
//        }

//        [TestMethod]
//        public void CanPass_OnlyActiveAdmin_ShouldReturnTrue()
//        {
//            var door = new ServerRoomDoor(9, "Підвал");

//            Assert.IsTrue(door.CanPass(new AccessCard("A", CardType.Admin)));
//            Assert.IsFalse(door.CanPass(new AccessCard("T", CardType.Teacher)));
//            Assert.IsFalse(door.CanPass(new AccessCard("S", CardType.Student)));
//            Assert.IsFalse(door.CanPass(new AccessCard("G", CardType.Guest)));
//        }

//        [TestMethod]
//        public void CanPass_BlockedAdmin_ShouldReturnFalse()
//        {
//            var door = new ServerRoomDoor(9, "Підвал");
//            var card = new AccessCard("A", CardType.Admin);
//            card.BlockCard();

//            Assert.IsFalse(door.CanPass(card));
//            Assert.IsFalse(door.CanPass(null));
//        }

//        [TestMethod]
//        public void Unlock_ShouldUnlockAndIncreaseOpenAlertsAndPassCount()
//        {
//            var door = new ServerRoomDoor(9, "Підвал");

//            door.Unlock();

//            Assert.IsFalse(door.IsLocked);
//            Assert.AreEqual(1, door.OpenAlerts);
//            Assert.AreEqual(1, door.PassCount);
//        }
//    }

//    [TestClass]
//    public class AccessPointPolymorphismTests
//    {
//        [TestMethod]
//        public void CanPass_StudentCardOnDifferentPoints_ShouldGiveDifferentResults()
//        {
//            // Один і той самий виклик через змінну базового типу – різна поведінка
//            List<AccessPoint> points = new List<AccessPoint>
//            {
//                new Turnstile(1, "Головний корпус"),
//                new ClassroomDoor(2, "Корпус", "305"),
//                new ServerRoomDoor(3, "Підвал")
//            };
//            var student = new AccessCard("S", CardType.Student);

//            var results = points.Select(p => p.CanPass(student)).ToList();

//            CollectionAssert.AreEqual(new List<bool> { true, true, false }, results);
//        }

//        [TestMethod]
//        public void Unlock_ThroughBaseReference_ShouldCallOverrideOnServerRoom()
//        {
//            AccessPoint point = new ServerRoomDoor(3, "Підвал");

//            point.Unlock();

//            Assert.AreEqual(1, ((ServerRoomDoor)point).OpenAlerts);
//        }

//        [TestMethod]
//        public void PointType_ThroughBaseReference_ShouldReturnConcreteType()
//        {
//            var types = new List<AccessPoint>
//            {
//                new Turnstile(1, "К"),
//                new ClassroomDoor(2, "К", "1"),
//                new ServerRoomDoor(3, "К")
//            }.Select(p => p.PointType).ToList();

//            CollectionAssert.AreEqual(
//                new List<string> { "Турнікет", "Двері аудиторії", "Серверна" }, types);
//        }
//    }

//    // =====================================================================
//    //                               CardType
//    // =====================================================================
//    [TestClass]
//    public class CardTypeTests
//    {
//        [TestMethod]
//        public void Enum_ShouldContainFourValues()
//        {
//            var values = Enum.GetValues(typeof(CardType));

//            Assert.AreEqual(4, values.Length);
//            Assert.IsTrue(Enum.IsDefined(typeof(CardType), CardType.Student));
//            Assert.IsTrue(Enum.IsDefined(typeof(CardType), CardType.Teacher));
//            Assert.IsTrue(Enum.IsDefined(typeof(CardType), CardType.Admin));
//            Assert.IsTrue(Enum.IsDefined(typeof(CardType), CardType.Guest));
//        }
//    }
//}