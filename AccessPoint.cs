using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityAccessSystem
{
    /// Абстрактний клас «точка доступу». Містить абстрактні властивості та методи,
    /// які обов'язково реалізують нащадки (Turnstile, ClassroomDoor, ServerRoomDoor),
    /// а також віртуальні та звичайні методи зі спільною реалізацією.
    public abstract class AccessPoint
    {
        private int _id;
        private string _location;

        public int Id
        {
            get => _id;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Ідентифікатор має бути додатним.");
                _id = value;
            }
        }

        public string Location
        {
            get => _location;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Розташування не може бути порожнім.", nameof(value));
                _location = value.Trim();
            }
        }

        public bool IsLocked { get; protected set; }

        public int PassCount { get; private set; } // Кількість успішних відкривань.

        // ---- абстрактні властивості ----
        public abstract string PointType { get; }
        public abstract int RequiredLevel { get; }

        // ---- абстрактний метод ----
        public abstract bool CanPass(AccessCard card);

        protected AccessPoint(int id, string location)
        {
            Id = id;
            Location = location;
            IsLocked = true;
        }

        // ---- віртуальні методи ----
        public virtual void Unlock()
        {
            IsLocked = false;
            PassCount++;
        }

        public virtual void Lock()
        {
            IsLocked = true;
        }

        // ---- звичайний метод ----
        public string ShowInfo()
            => $"[{PointType} №{Id}] {Location}; потрібний рівень: {RequiredLevel}; " +
               $"стан: {(IsLocked ? "закрито" : "відкрито")}; проходів: {PassCount}";

        // Допоміжний метод для нащадків
        protected bool HasEnoughLevel(AccessCard card)
            => card != null && card.IsActive && card.AccessLevel >= RequiredLevel;
    }
}