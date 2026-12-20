using Microsoft.VisualStudio.TestTools.UnitTesting;
using UniversityAccessSystem;

namespace UniversityAccessSystem.Tests
{
    [TestClass]
    public class StudentTests
    {
        [TestMethod]
        public void Constructor_ValidData_ShouldSetGroupAndBaseProperties()
        {
            var card = new AccessCard("CARD-1", CardType.Student);

            var student = new Student("Олена Коваленко", "ПІ", card, "621п");

            Assert.AreEqual("621п", student.Group);
            Assert.AreEqual("Олена Коваленко", student.FullName);
            Assert.AreSame(card, student.Card);
        }

        [TestMethod]
        public void GetRole_ShouldReturnStudent()
        {
            var student = new Student("Олена", "ПІ", new AccessCard("CARD-1", CardType.Student), "621п");

            Assert.AreEqual("Студент", student.GetRole());
        }

        [TestMethod]
        public void GetInfo_ShouldContainGroup()
        {
            var student = new Student("Олена", "ПІ", new AccessCard("CARD-1", CardType.Student), "621п");

            StringAssert.Contains(student.GetInfo(), "621п");
        }

        [TestMethod]
        public void Polymorphism_PersonVariable_ShouldCallStudentOverride()
        {
            Person person = new Student("Олена", "ПІ", new AccessCard("CARD-1", CardType.Student), "621п");

            Assert.AreEqual("Студент", person.GetRole());
            StringAssert.Contains(person.GetInfo(), "621п");
            Assert.IsInstanceOfType(person, typeof(Person));
        }
    }
}