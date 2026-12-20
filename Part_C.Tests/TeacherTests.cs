using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UniversityAccessSystem;

namespace UniversityAccessSystem.Tests
{
    [TestClass]
    public class TeacherTests
    {
        [TestMethod]
        public void Constructor_ValidData_ShouldSetPositionAndBaseProperties()
        {
            var card = new AccessCard("CARD-2", CardType.Teacher);

            var teacher = new Teacher("Іван Петренко", "ПІ", card, "доцент");

            Assert.AreEqual("доцент", teacher.Position);
            Assert.AreEqual("Іван Петренко", teacher.FullName);
            Assert.AreSame(card, teacher.Card);
        }

        [TestMethod]
        public void GetRole_ShouldReturnTeacher()
        {
            var teacher = new Teacher("Іван", "ПІ", new AccessCard("CARD-2", CardType.Teacher), "доцент");

            Assert.AreEqual("Викладач", teacher.GetRole());
        }

        [TestMethod]
        public void GetInfo_ShouldContainPosition()
        {
            var teacher = new Teacher("Іван", "ПІ", new AccessCard("CARD-2", CardType.Teacher), "доцент");

            StringAssert.Contains(teacher.GetInfo(), "доцент");
        }

        [TestMethod]
        public void Polymorphism_ListOfPersons_ShouldReturnDifferentRoles()
        {
            var people = new List<Person>
            {
                new Person("А", "ПІ", new AccessCard("C-1", CardType.Guest)),
                new Student("Б", "ПІ", new AccessCard("C-2", CardType.Student), "621п"),
                new Teacher("В", "ПІ", new AccessCard("C-3", CardType.Teacher), "доцент")
            };

            var roles = people.Select(p => p.GetRole()).ToList();

            CollectionAssert.AreEqual(new List<string> { "Особа", "Студент", "Викладач" }, roles);
        }
    }
}