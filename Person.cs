using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityAccessSystem
{
    /// Особа, якій видано картку. Реалізує IComparable&lt;Person&gt; (порівняння за ПІБ).
    /// Має віртуальні методи, які перевизначають класи-нащадки Student і Teacher.
    public class Person : IComparable<Person>
    {
        private string _fullName;
        private string _department;
        private AccessCard _card;

        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("ПІБ не може бути порожнім.", nameof(value));
                _fullName = value.Trim();
            }
        }

        public string Department
        {
            get => _department;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Факультет не може бути порожнім.", nameof(value));
                _department = value.Trim();
            }
        }

        public AccessCard Card
        {
            get => _card;
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(value), "Картка не може бути null.");
                _card = value;
            }
        }

        public Person(string fullName, string department, AccessCard card)
        {
            FullName = fullName;
            Department = department;
            Card = card;
        }

        // Віртуальні методи – можуть бути перевизначені в нащадках (поліморфізм)
        public virtual string GetRole() => "Особа";

        public virtual string GetInfo()
            => $"{GetRole()}: {FullName}, {Department}, картка {Card}";

        // Реалізація IComparable<Person>
        public int CompareTo(Person other)
        {
            if (other is null) return 1;
            return string.Compare(FullName, other.FullName, StringComparison.CurrentCultureIgnoreCase);
        }

        public override string ToString() => GetInfo();
    }
}