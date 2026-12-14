
using System;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace UniversityAccessSystem
{
    /// Головний клас системи. Реалізує кілька інтерфейсів:
    /// IAccessAuthorized, ILoggable та IEnumerable&lt;Person&gt; (множинна реалізація).
    public class UniversitySystem : IAccessAuthorized, ILoggable, IEnumerable<Person>
    {
        private string _universityName;
        private readonly List<string> _log = new List<string>();

        public string UniversityName
        {
            get => _universityName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Назва університету не може бути порожньою.", nameof(value));
                _universityName = value.Trim();
            }
        }

        //Усі точки доступу (поліморфна колекція базового типу).
        public List<AccessPoint> AccessPoints { get; set; }

        /// Тільки турнікети (вибірка з AccessPoints).
        public List<Turnstile> Turnstiles => AccessPoints.OfType<Turnstile>().ToList();

        public List<Person> RegisteredPersons { get; set; }

        public IReadOnlyList<string> EventLog => _log;

        public UniversitySystem(string universityName)
        {
            UniversityName = universityName;
            AccessPoints = new List<AccessPoint>();
            RegisteredPersons = new List<Person>();
        }

        public void AddAccessPoint(AccessPoint point)
        {
            if (point == null) throw new ArgumentNullException(nameof(point));
            if (AccessPoints.Any(p => p.Id == point.Id))
                throw new InvalidOperationException($"Точка доступу з ID {point.Id} вже існує.");
            AccessPoints.Add(point);
            LogEvent($"Додано точку доступу: {point.PointType} №{point.Id} ({point.Location})");
        }

        public void RegisterPerson(Person person)
        {
            if (person == null) throw new ArgumentNullException(nameof(person));
            if (FindByCard(person.Card.CardNumber) != null)
                throw new InvalidOperationException($"Картка {person.Card.CardNumber} вже зареєстрована.");
            RegisteredPersons.Add(person);
            LogEvent($"Зареєстровано: {person.GetRole()} {person.FullName}");
        }

        public Person FindByCard(string cardNumber)
        {
            if (string.IsNullOrWhiteSpace(cardNumber)) return null;
            return RegisteredPersons.FirstOrDefault(p =>
                string.Equals(p.Card.CardNumber, cardNumber.Trim(), StringComparison.OrdinalIgnoreCase)); // порівняння без урахування регістру
        }

        public AccessPoint FindAccessPoint(int id) => AccessPoints.FirstOrDefault(p => p.Id == id);

        public bool Authorize(string cardNumber)
        {
            Person person = FindByCard(cardNumber);
            bool result = person != null && person.Card.IsActive;
            LogEvent($"Авторизація картки {cardNumber}: {(result ? "дозволено" : "відмовлено")}");
            return result;
        }

        public bool AuthorizeAt(int accessPointId, string cardNumber)
        {
            AccessPoint point = FindAccessPoint(accessPointId);
            Person person = FindByCard(cardNumber);

            if (point == null || person == null)
            {
                LogEvent($"Спроба проходу: точку №{accessPointId} або картку {cardNumber} не знайдено");
                return false;
            }

            // Поліморфний виклик: реалізація CanPass залежить від конкретного типу точки
            bool allowed = point.CanPass(person.Card);
            if (allowed)
            {
                point.Unlock();
                LogEvent($"{person.FullName} пройшов: {point.PointType} №{point.Id}");
                point.Lock(); 
            }
            else
            {
                LogEvent($"{person.FullName} НЕ допущений: {point.PointType} №{point.Id}");
            }
            return allowed;
        }

        public void LogEvent(string message)
        {
            _log.Add($"{DateTime.Now:dd.MM.yyyy HH:mm:ss} | {message}");
        }

        // Реалізація IEnumerable<Person>
        public IEnumerator<Person> GetEnumerator() => RegisteredPersons.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}