using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityAccessSystem
{
    public class Turnstile : AccessPoint
    {
        public int TurnstileId
        {
            get => Id;
            set => Id = value;
        }

        public override string PointType => "Турнікет";

        // Турнікет пропускає будь-яку активну картку (від Guest)
        public override int RequiredLevel => 1;

        public Turnstile(int turnstileId, string location)
            : base(turnstileId, location)
        {
        }

        public override bool CanPass(AccessCard card) => HasEnoughLevel(card); //делегує перевірку картки захищеному методу
    }
}