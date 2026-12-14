using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityAccessSystem
{
    public class Student : Person
    {
        public string Group { get; set; }

        public Student(string fullName, string department, AccessCard card, string group)
            : base(fullName, department, card)
        {
            Group = group;
        }

        public override string GetRole() => "Студент";

        public override string GetInfo() => base.GetInfo() + $", група {Group}";
    }
}
