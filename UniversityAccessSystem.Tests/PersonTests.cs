using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UniversityAccessSystem;

namespace UniversityAccessSystem.Tests
{
    [TestClass]
    public class PersonTests
    {
        [TestMethod]
        public void Constructor_ValidData_ShouldSetPropertiesAndCard()
        {
            var card = new AccessCard("CARD-201", CardType.Student);

            var person = new Person("Олена Коваленко", "Програмна інженерія", card);

            Assert.AreEqual("Олена Коваленко", person.FullName);
            Assert.AreEqual("Програмна інженерія", person.Department);
            Assert.AreSame(card, person.Card);
        }

        [TestMethod]
        public void Constructor_EmptyFullName_ShouldThrowArgumentException()
        {
            var card = new AccessCard("CARD-1", CardType.Student);

            TestHelper.AssertThrows<ArgumentException>(() => new Person("", "ПІ", card));
        }

        [TestMethod]
        public void Constructor_EmptyDepartment_ShouldThrowArgumentException()
        {
            var card = new AccessCard("CARD-1", CardType.Student);

            TestHelper.AssertThrows<ArgumentException>(() => new Person("Олена", "  ", card));
        }

        [TestMethod]
        public void Constructor_NullCard_ShouldThrowArgumentNullException()
        {
            TestHelper.AssertThrows<ArgumentNullException>(() => new Person("Олена", "ПІ", null));
        }

        [TestMethod]
        public void FullName_WithSpaces_ShouldBeTrimmed()
        {
            var person = new Person("  Олена  ", "ПІ", new AccessCard("CARD-1", CardType.Student));

            Assert.AreEqual("Олена", person.FullName);
        }

        [TestMethod]
        public void GetRole_BasePerson_ShouldReturnDefaultRole()
        {
            var person = new Person("Марія", "Адміністрація", new AccessCard("CARD-1", CardType.Admin));

            Assert.AreEqual("Особа", person.GetRole());
        }

        [TestMethod]
        public void GetInfo_ShouldContainNameDepartmentAndCardNumber()
        {
            var person = new Person("Марія Шевченко", "Адміністрація", new AccessCard("CARD-9", CardType.Admin));

            string info = person.GetInfo();

            StringAssert.Contains(info, "Марія Шевченко");
            StringAssert.Contains(info, "Адміністрація");
            StringAssert.Contains(info, "CARD-9");
        }

        [TestMethod]
        public void CompareTo_ByFullName_ShouldOrderAlphabetically()
        {
            var a = new Person("Анна", "ПІ", new AccessCard("C-1", CardType.Student));
            var b = new Person("Борис", "ПІ", new AccessCard("C-2", CardType.Student));

            Assert.IsTrue(a.CompareTo(b) < 0);
            Assert.IsTrue(b.CompareTo(a) > 0);
            Assert.AreEqual(0, a.CompareTo(new Person("анна", "ІТ", new AccessCard("C-3", CardType.Guest))));
        }

        [TestMethod]
        public void CompareTo_Null_ShouldReturnPositive()
        {
            var person = new Person("Анна", "ПІ", new AccessCard("C-1", CardType.Student));

            Assert.IsTrue(person.CompareTo(null) > 0);
        }

        [TestMethod]
        public void Sort_ListOfPersons_ShouldUseIComparable()
        {
            var list = new List<Person>
            {
                new Person("Василь", "ПІ", new AccessCard("C-1", CardType.Student)),
                new Person("Анна", "ПІ", new AccessCard("C-2", CardType.Student)),
                new Person("Борис", "ПІ", new AccessCard("C-3", CardType.Student))
            };

            list.Sort();

            Assert.AreEqual("Анна", list[0].FullName);
            Assert.AreEqual("Борис", list[1].FullName);
            Assert.AreEqual("Василь", list[2].FullName);
        }
    }
}