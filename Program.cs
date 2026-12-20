using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityAccessSystem
{
    internal class Program
    {
        private static UniversitySystem _system;
        private static Action<string> _notifyConsole;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            //Console.InputEncoding = Encoding.UTF8;

            _system = new UniversitySystem("ХАІ");
            SubscribeToEvents();
            SeedData();

            bool running = true;
            while (running)
            {
                PrintMenu();
                switch (ReadLine("Ваш вибір: "))
                {
                    case "1": ShowAccessPoints(); break;
                    case "2": RegisterPerson(); break;
                    case "3": ShowPersons(); break;
                    case "4": CheckCard(); break;
                    case "5": PassThrough(); break;
                    case "6": BlockCard(); break;
                    case "7": ShowLog(); break;
                    case "8": DemoPolymorphism(); break;
                    case "9": DemoClone(); break;
                    case "10": DemoDelegatesAndEvents(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Невірний пункт меню."); break;
                }
                if (running)
                {
                    Console.WriteLine("\nНатисніть Enter, щоб продовжити...");
                    Console.ReadLine();
                }
            }
            Console.WriteLine("Роботу завершено.");
        }

        // ---------- підписка на події ----------
        private static void SubscribeToEvents()
        {
            // Стандартний делегат Action<string> для виводу сповіщень
            _notifyConsole = msg => Console.WriteLine($"[Сповіщення] {msg}");

            // Підписка на подію на базі власного делегата AccessDecisionHandler
            _system.AccessEvaluated += OnAccessEvaluated;

            // Підписка на подію блокування картки (Action<AccessCard, Person?>)
            _system.CardBlocked += OnCardBlocked;
        }

        private static void OnAccessEvaluated(string cardNumber, int? accessPointId, bool granted, string reason)
        {
            string target = accessPointId.HasValue ? $"точка №{accessPointId.Value}" : "загальна перевірка";
            string status = granted ? "ДОЗВОЛЕНО" : "ВІДМОВЛЕНО";
            _notifyConsole?.Invoke($"Картка {cardNumber} ({target}) -> {status} ({reason}).");
        }

        private static void OnCardBlocked(AccessCard card, Person? owner)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ПОДІЯ] Картку {card.CardNumber} заблоковано! Власник: {owner?.FullName ?? "невідомий"}.");
            Console.ResetColor();
        }

        private static void PrintMenu()
        {
            Console.Clear();
            Console.WriteLine($"=== Система контролю доступу: {_system.UniversityName} ===");
            Console.WriteLine("1. Показати точки доступу");
            Console.WriteLine("2. Зареєструвати особу");
            Console.WriteLine("3. Показати зареєстрованих (сортування за ПІБ)");
            Console.WriteLine("4. Перевірити картку (авторизація)");
            Console.WriteLine("5. Пройти через точку доступу");
            Console.WriteLine("6. Заблокувати картку");
            Console.WriteLine("7. Журнал подій");
            Console.WriteLine("8. Демонстрація поліморфізму");
            Console.WriteLine("9. Клонування картки (ICloneable)");
            Console.WriteLine("10. Демонстрація делегатів і подій");
            Console.WriteLine("0. Вихід");
        }

        private static void SeedData()
        {
            _system.AddAccessPoint(new Turnstile(1, "Головний корпус"));
            _system.AddAccessPoint(new Turnstile(2, "Лабораторний корпус"));
            _system.AddAccessPoint(new ClassroomDoor(3, "Головний корпус, 3 поверх", "305"));
            _system.AddAccessPoint(new ServerRoomDoor(4, "Лабораторний корпус, підвал"));

            _system.RegisterPerson(new Student("Олена Коваленко", "Програмна інженерія",
                new AccessCard("CARD-101", CardType.Student), "621п"));
            _system.RegisterPerson(new Teacher("Іван Петренко", "Програмна інженерія",
                new AccessCard("CARD-102", CardType.Teacher), "доцент"));
            _system.RegisterPerson(new Person("Марія Шевченко", "Адміністрація",
                new AccessCard("CARD-103", CardType.Admin)));
            _system.RegisterPerson(new Person("Андрій Гість", "Зовнішній відвідувач",
                new AccessCard("CARD-104", CardType.Guest)));
        }

        private static void ShowAccessPoints()
        {
            Console.WriteLine("Точки доступу:");
            foreach (AccessPoint p in _system.AccessPoints)
                Console.WriteLine("  " + p.ShowInfo());
        }

        private static void RegisterPerson()
        {
            Console.WriteLine("Тип особи: 1 - студент, 2 - викладач, 3 - працівник/гість");
            string kind = ReadLine("Вибір: ");

            string name = ReadLine("ПІБ: ");
            string dept = ReadLine("Факультет: ");
            string number = ReadLine("Номер картки: ");

            try
            {
                Person person;
                switch (kind)
                {
                    case "1":
                        person = new Student(name, dept,
                            new AccessCard(number, CardType.Student), ReadLine("Група: "));
                        break;
                    case "2":
                        person = new Teacher(name, dept,
                            new AccessCard(number, CardType.Teacher), ReadLine("Посада: "));
                        break;
                    case "3":
                        CardType type = ReadLine("Тип картки (A - Admin, G - Guest): ")
                            .ToUpper() == "A" ? CardType.Admin : CardType.Guest;
                        person = new Person(name, dept, new AccessCard(number, type));
                        break;
                    default:
                        Console.WriteLine("Невірний тип особи.");
                        return;
                }
                _system.RegisterPerson(person);
                Console.WriteLine("Особу зареєстровано.");
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }
        }

        private static void ShowPersons()
        {
            var sorted = new List<Person>(_system); 
            sorted.Sort();                          
            Console.WriteLine("Зареєстровані особи:");
            foreach (Person p in sorted)
                Console.WriteLine("  " + p.GetInfo()); 
        }

        private static void CheckCard()
        {
            string number = ReadLine("Номер картки: ");
            bool ok = _system.Authorize(number);
            Console.WriteLine(ok ? "Доступ дозволено." : "Доступ заборонено.");
        }

        private static void PassThrough()
        {
            ShowAccessPoints();
            if (!int.TryParse(ReadLine("ID точки доступу: "), out int id))
            {
                Console.WriteLine("ID має бути числом.");
                return;
            }
            string number = ReadLine("Номер картки: ");
            bool ok = _system.AuthorizeAt(id, number);
            Console.WriteLine(ok ? "Прохід дозволено." : "Прохід заборонено.");
        }

        private static void BlockCard()
        {
            string number = ReadLine("Номер картки: ");
            bool blocked = _system.BlockCard(number);
            Console.WriteLine(blocked ? "Картку заблоковано." : "Картку не знайдено.");
        }

        private static void ShowLog()
        {
            Console.WriteLine("Журнал подій:");
            if (_system.EventLog.Count == 0) Console.WriteLine("  (порожньо)");
            foreach (string line in _system.EventLog)
                Console.WriteLine("  " + line);
        }

        private static void DemoPolymorphism()
        {
            Console.WriteLine("--- Абстрактний клас AccessPoint ---");
            var card = new AccessCard("DEMO-1", CardType.Student);
            foreach (AccessPoint p in _system.AccessPoints)
                Console.WriteLine($"{p.PointType} №{p.Id}: студент {(p.CanPass(card) ? "проходить" : "не проходить")}");

            Console.WriteLine("\n--- Віртуальний метод GetRole() ---");
            foreach (Person person in _system)
                Console.WriteLine($"{person.FullName} -> {person.GetRole()}");

            Console.WriteLine("\n--- Змінні типу інтерфейс ---");
            IAccessAuthorized auth = _system;
            ILoggable logger = _system;
            logger.LogEvent("Демонстрація роботи через інтерфейс ILoggable");
            Console.WriteLine("Через IAccessAuthorized, CARD-101: " + auth.Authorize("CARD-101"));
            Console.WriteLine("Через IAccessAuthorized, CARD-000: " + auth.Authorize("CARD-000"));
        }

        private static void DemoClone()
        {
            Person person = _system.FindByCard(ReadLine("Номер картки: "));
            if (person == null)
            {
                Console.WriteLine("Картку не знайдено.");
                return;
            }
            var copy = (AccessCard)person.Card.Clone();
            Console.WriteLine("Оригінал: " + person.Card);
            Console.WriteLine("Копія:    " + copy);
            Console.WriteLine("Це той самий об'єкт? " + ReferenceEquals(person.Card, copy));
        }

        private static void DemoDelegatesAndEvents()
        {
            Console.WriteLine("--- Делегат Predicate<Person>: активні картки ---");
            Predicate<Person> activeCardPredicate = p => p.Card.IsActive;
            List<Person> activePersons = _system.FindPersonsBy(activeCardPredicate);
            foreach (Person person in activePersons)
                Console.WriteLine("  " + person.GetInfo());

            Console.WriteLine("\n--- Делегат Func<AccessCard, AccessPoint, bool>: додаткове правило ---");
            _system.CustomAccessCheck = (card, point) => card.Type != CardType.Guest || point is Turnstile;
            _system.AuthorizeAt(1, "CARD-104"); // гість на турнікеті -> дозволено
            _system.AuthorizeAt(3, "CARD-104"); // гість на дверях аудиторії -> відмовлено
            _system.CustomAccessCheck = null;
        }

        private static string ReadLine(string prompt)
        {
            Console.Write(prompt);
            return (Console.ReadLine() ?? string.Empty).Trim();
        }
    }
}