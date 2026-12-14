using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityAccessSystem
{
    //Серверна: тільки адміністратори. Перевизначає Unlock() та веде лічильник тривог.
    public class ServerRoomDoor : AccessPoint
    {
        public int OpenAlerts { get; private set; }

        public override string PointType => "Серверна";
        public override int RequiredLevel => 4;

        public ServerRoomDoor(int id, string location) : base(id, location)
        {
        }

        public override bool CanPass(AccessCard card)
            => HasEnoughLevel(card) && card.Type == CardType.Admin;

        // Перевизначення віртуального методу
        public override void Unlock()
        {
            base.Unlock();
            OpenAlerts++; // кожне відкриття серверної фіксується окремо
        }
    }
}