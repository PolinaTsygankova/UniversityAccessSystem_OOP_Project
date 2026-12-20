using Microsoft.VisualStudio.TestTools.UnitTesting;
using UniversityAccessSystem;

namespace UniversityAccessSystem.Tests
{
    [TestClass]
    public class ServerRoomDoorTests
    {
        [TestMethod]
        public void Constructor_ValidData_ShouldStartLockedWithZeroAlerts()
        {
            var door = new ServerRoomDoor(9, "Підвал");

            Assert.IsTrue(door.IsLocked);
            Assert.AreEqual(0, door.OpenAlerts);
            Assert.AreEqual(0, door.PassCount);
        }

        [TestMethod]
        public void PointTypeAndRequiredLevel_ShouldBeServerRoomValues()
        {
            var door = new ServerRoomDoor(9, "Підвал");

            Assert.AreEqual("Серверна", door.PointType);
            Assert.AreEqual(4, door.RequiredLevel);
        }

        [TestMethod]
        public void CanPass_OnlyActiveAdmin_ShouldReturnTrue()
        {
            var door = new ServerRoomDoor(9, "Підвал");

            Assert.IsTrue(door.CanPass(new AccessCard("A", CardType.Admin)));
            Assert.IsFalse(door.CanPass(new AccessCard("T", CardType.Teacher)));
            Assert.IsFalse(door.CanPass(new AccessCard("S", CardType.Student)));
            Assert.IsFalse(door.CanPass(new AccessCard("G", CardType.Guest)));
        }

        [TestMethod]
        public void CanPass_BlockedAdmin_ShouldReturnFalse()
        {
            var door = new ServerRoomDoor(9, "Підвал");
            var card = new AccessCard("A", CardType.Admin);
            card.BlockCard();

            Assert.IsFalse(door.CanPass(card));
            Assert.IsFalse(door.CanPass(null));
        }

        [TestMethod]
        public void Unlock_ShouldUnlockAndIncreaseOpenAlertsAndPassCount()
        {
            var door = new ServerRoomDoor(9, "Підвал");

            door.Unlock();

            Assert.IsFalse(door.IsLocked);
            Assert.AreEqual(1, door.OpenAlerts);
            Assert.AreEqual(1, door.PassCount);
        }
    }
}