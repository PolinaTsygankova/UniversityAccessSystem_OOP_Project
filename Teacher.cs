using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityAccessSystem
{
    public class Teacher : Person
    {
        public string Position { get; set; }

        public Teacher(string fullName, string department, AccessCard card, string position)
            : base(fullName, department, card)
        {
            Position = position;
        }

        public override string GetRole() => "Викладач";

        public override string GetInfo() => base.GetInfo() + $", посада: {Position}";
    }
}