using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UniversityAccessSystem
{
    internal class Program
    {
        private static UniversitySystem _system;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            _system = new UniversitySystem("ХАІ");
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

        // ---------- меню ----------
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
            Console.WriteLine("0. Вихід");
        }

        // ---------- початкові дані ----------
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

        // ---------- пункти меню ----------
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
            var sorted = new List<Person>(_system); // IEnumerable<Person>
            sorted.Sort();                          // IComparable<Person>
            Console.WriteLine("Зареєстровані особи:");
            foreach (Person p in sorted)
                Console.WriteLine("  " + p.GetInfo()); // віртуальний метод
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
            Person person = _system.FindByCard(ReadLine("Номер картки: "));
            if (person == null)
            {
                Console.WriteLine("Картку не знайдено.");
                return;
            }
            person.Card.BlockCard();
            _system.LogEvent($"Заблоковано картку {person.Card.CardNumber} ({person.FullName})");
            Console.WriteLine("Картку заблоковано.");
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
            // 1) Віртуальні/абстрактні методи: змінна базового типу AccessPoint
            Console.WriteLine("--- Абстрактний клас AccessPoint ---");
            var card = new AccessCard("DEMO-1", CardType.Student);
            foreach (AccessPoint p in _system.AccessPoints)
                Console.WriteLine($"{p.PointType} №{p.Id}: студент {(p.CanPass(card) ? "проходить" : "не проходить")}");

            // 2) Віртуальні методи Person
            Console.WriteLine("\n--- Віртуальний метод GetRole() ---");
            foreach (Person person in _system)
                Console.WriteLine($"{person.FullName} -> {person.GetRole()}");

            // 3) Змінні типу інтерфейс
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

        private static string ReadLine(string prompt)
        {
            Console.Write(prompt);
            return (Console.ReadLine() ?? string.Empty).Trim();
        }
    }
}