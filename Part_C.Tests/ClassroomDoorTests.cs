using Microsoft.VisualStudio.TestTools.UnitTesting;
using UniversityAccessSystem;

namespace UniversityAccessSystem.Tests
{
    [TestClass]
    public class ClassroomDoorTests
    {
        [TestMethod]
        public void Constructor_ValidData_ShouldSetPropertiesAndLockDoor()
        {
            var door = new ClassroomDoor(5, "Головний корпус, 3 поверх", "305");

            Assert.AreEqual(5, door.Id);
            Assert.AreEqual("305", door.RoomNumber);
            Assert.AreEqual("Головний корпус, 3 поверх", door.Location);
            Assert.IsTrue(door.IsLocked);
        }

        [TestMethod]
        public void PointTypeAndRequiredLevel_ShouldBeClassroomValues()
        {
            var door = new ClassroomDoor(5, "Корпус", "305");

            Assert.AreEqual("Двері аудиторії", door.PointType);
            Assert.AreEqual(2, door.RequiredLevel);
        }

        [TestMethod]
        public void CanPass_GuestCard_ShouldReturnFalse()
        {
            var door = new ClassroomDoor(5, "Корпус", "305");

            Assert.IsFalse(door.CanPass(new AccessCard("G", CardType.Guest)));
        }

        [TestMethod]
        public void CanPass_StudentTeacherAdmin_ShouldReturnTrue()
        {
            var door = new ClassroomDoor(5, "Корпус", "305");

            Assert.IsTrue(door.CanPass(new AccessCard("S", CardType.Student)));
            Assert.IsTrue(door.CanPass(new AccessCard("T", CardType.Teacher)));
            Assert.IsTrue(door.CanPass(new AccessCard("A", CardType.Admin)));
        }

        [TestMethod]
        public void CanPass_BlockedStudentCard_ShouldReturnFalse()
        {
            var door = new ClassroomDoor(5, "Корпус", "305");
            var card = new AccessCard("S", CardType.Student);
            card.BlockCard();

            Assert.IsFalse(door.CanPass(card));
        }
    }
}