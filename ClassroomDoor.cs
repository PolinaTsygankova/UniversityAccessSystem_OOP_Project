using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityAccessSystem
{
    //Двері аудиторії: тільки студенти, викладачі й адміністрація.
    public class ClassroomDoor : AccessPoint
    {
        public string RoomNumber { get; set; }

        public override string PointType => "Двері аудиторії";
        public override int RequiredLevel => 2;

        public ClassroomDoor(int id, string location, string roomNumber)
            : base(id, location)
        {
            RoomNumber = roomNumber;
        }

        public override bool CanPass(AccessCard card) => HasEnoughLevel(card);
    }
}