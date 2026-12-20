using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UniversityAccessSystem;

namespace UniversityAccessSystem.Tests
{
    [TestClass]
    public class AccessPointPolymorphismTests
    {
        [TestMethod]
        public void CanPass_StudentCardOnDifferentPoints_ShouldGiveDifferentResults()
        {
            List<AccessPoint> points = new List<AccessPoint>
            {
                new Turnstile(1, "Головний корпус"),
                new ClassroomDoor(2, "Корпус", "305"),
                new ServerRoomDoor(3, "Підвал")
            };
            var student = new AccessCard("S", CardType.Student);

            var results = points.Select(p => p.CanPass(student)).ToList();

            CollectionAssert.AreEqual(new List<bool> { true, true, false }, results);
        }

        [TestMethod]
        public void Unlock_ThroughBaseReference_ShouldCallOverrideOnServerRoom()
        {
            AccessPoint point = new ServerRoomDoor(3, "Підвал");

            point.Unlock();

            Assert.AreEqual(1, ((ServerRoomDoor)point).OpenAlerts);
        }

        [TestMethod]
        public void PointType_ThroughBaseReference_ShouldReturnConcreteType()
        {
            var types = new List<AccessPoint>
            {
                new Turnstile(1, "К"),
                new ClassroomDoor(2, "К", "1"),
                new ServerRoomDoor(3, "К")
            }.Select(p => p.PointType).ToList();

            CollectionAssert.AreEqual(
                new List<string> { "Турнікет", "Двері аудиторії", "Серверна" }, types);
        }
    }
}