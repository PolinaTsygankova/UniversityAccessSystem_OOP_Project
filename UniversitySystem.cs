using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace UniversityAccessSystem
{
    public delegate void AccessDecisionHandler(string cardNumber, int? accessPointId, bool granted, string reason);

    public class UniversitySystem : IAccessAuthorized, ILoggable, IEnumerable<Person>
    {
        private string _universityName;
        private readonly List<string> _log = new List<string>();

        public event AccessDecisionHandler? AccessEvaluated;

        public event Action<AccessCard, Person?>? CardBlocked;

        public Func<AccessCard, AccessPoint, bool>? CustomAccessCheck { get; set; }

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

        // Усі точки доступу (поліморфна колекція базового типу).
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
                string.Equals(p.Card.CardNumber, cardNumber.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        // Використання стандартного делегата Predicate<Person>
        public List<Person> FindPersonsBy(Predicate<Person> match)
        {
            if (match == null) throw new ArgumentNullException(nameof(match));
            var result = new List<Person>();
            foreach (Person person in RegisteredPersons)
            {
                if (match(person))
                    result.Add(person);
            }
            return result;
        }

        public AccessPoint FindAccessPoint(int id) => AccessPoints.FirstOrDefault(p => p.Id == id);

        public bool Authorize(string cardNumber)
        {
            Person person = FindByCard(cardNumber);
            bool result = person != null && person.Card.IsActive;
            string reason = person == null
                ? "картку не знайдено"
                : (person.Card.IsActive ? "картка активна" : "картка заблокована");

            LogEvent($"Авторизація картки {cardNumber}: {(result ? "дозволено" : "відмовлено")}");
            AccessEvaluated?.Invoke(cardNumber, null, result, reason);
            return result;
        }

        public bool AuthorizeAt(int accessPointId, string cardNumber)
        {
            AccessPoint point = FindAccessPoint(accessPointId);
            Person person = FindByCard(cardNumber);

            if (point == null || person == null)
            {
                string missingReason = "точку доступу або картку не знайдено";
                LogEvent($"Спроба проходу: точку №{accessPointId} або картку {cardNumber} не знайдено");
                AccessEvaluated?.Invoke(cardNumber, accessPointId, false, missingReason);
                return false;
            }

            // Поліморфний виклик + опційний Func-делегат
            bool allowed = point.CanPass(person.Card);
            if (allowed && CustomAccessCheck != null)
            {
                allowed = CustomAccessCheck(person.Card, point);
            }

            if (allowed)
            {
                point.Unlock();
                LogEvent($"{person.FullName} пройшов: {point.PointType} №{point.Id}");
                point.Lock();
                AccessEvaluated?.Invoke(cardNumber, accessPointId, true, "доступ дозволено");
            }
            else
            {
                LogEvent($"{person.FullName} НЕ допущений: {point.PointType} №{point.Id}");
                AccessEvaluated?.Invoke(cardNumber, accessPointId, false, "недостатній рівень доступу або неактивна картка");
            }
            return allowed;
        }

        public bool BlockCard(string cardNumber)
        {
            Person person = FindByCard(cardNumber);
            if (person == null) return false;

            person.Card.BlockCard();
            LogEvent($"Заблоковано картку {person.Card.CardNumber} ({person.FullName})");
            CardBlocked?.Invoke(person.Card, person);
            return true;
        }

        public void LogEvent(string message)
        {
            _log.Add($"{DateTime.Now:dd.MM.yyyy HH:mm:ss} | {message}");
        }

        public IEnumerator<Person> GetEnumerator() => RegisteredPersons.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}