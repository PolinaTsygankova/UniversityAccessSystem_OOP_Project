using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityAccessSystem
{
    // Картка доступу. Реалізує стандартний інтерфейс .NET ICloneable.
   
    public class AccessCard : ICloneable
    {
        private string _cardNumber;
        private CardType _type;

        public string CardNumber
        {
            get => _cardNumber;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Номер картки не може бути порожнім.", nameof(value));
                _cardNumber = value.Trim();
            }
        }

        public CardType Type
        {
            get => _type;
            set
            {
                if (!Enum.IsDefined(typeof(CardType), value))
                    throw new ArgumentException("Невідомий тип картки.", nameof(value));
                _type = value;
            }
        }

        public bool IsActive { get; set; }

        //Рівень доступу, що залежить від типу картки (Guest=1 ... Admin=4).
        public int AccessLevel
        {
            get
            {
                switch (Type)
                {
                    case CardType.Guest: return 1;
                    case CardType.Student: return 2;
                    case CardType.Teacher: return 3;
                    case CardType.Admin: return 4;
                    default: return 0;
                }
            }
        }

        public AccessCard(string cardNumber, CardType type)
        {
            CardNumber = cardNumber;
            Type = type;
            IsActive = true;
        }

        public void BlockCard()
        {
            IsActive = false;
        }

        // Реалізація ICloneable
        public object Clone()
        {
            var copy = new AccessCard(CardNumber, Type);
            copy.IsActive = IsActive;
            return copy;
        }

        public override string ToString()
            => $"{CardNumber} ({Type}, {(IsActive ? "активна" : "заблокована")})";
    }
}