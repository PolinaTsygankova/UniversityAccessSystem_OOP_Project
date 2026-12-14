# University Access System - Part B

Навчальний консольний C# застосунок (.NET / Visual Studio), виконаний у межах практичної роботи з об'єктно-орієнтованого програмування. Предметна область — **система контролю доступу в університеті** (керування картками доступу, особами, точками доступу, авторизація та журналювання подій).

## ⚡ Що реалізовано в проєкті

- **Модель карток і ролей (`CardType`, `AccessCard`):**
  - перелік типів картки `CardType` (`Student`, `Teacher`, `Admin`, `Guest`) та ієрархія рівнів доступу `AccessLevel`;
  - валідація номера картки й типу при встановленні властивостей, блокування картки (`BlockCard()`) та клонування через інтерфейс `ICloneable`.
- **Ієрархія осіб (`Person`, `Student`, `Teacher`):**
  - базовий клас `Person` із валідацією ПІБ, факультету та картки, віртуальними методами `GetRole()` / `GetInfo()` та реалізацією `IComparable<Person>` (сортування за ПІБ);
  - похідні класи `Student` (властивість `Group`) та `Teacher` (властивість `Position`) із перевизначенням ролі та опису.
- **Ієрархія точок доступу (`AccessPoint`, `Turnstile`, `ClassroomDoor`, `ServerRoomDoor`):**
  - абстрактний клас `AccessPoint` із керуванням станом (`IsLocked`, `PassCount`), методами `Unlock()`, `Lock()`, `ShowInfo()` та абстрактними елементами `PointType`, `RequiredLevel`, `CanPass(AccessCard)`;
  - спеціалізовані точки доступу `Turnstile` (рівень 1), `ClassroomDoor` (рівень 2, `RoomNumber`) та `ServerRoomDoor` (рівень 4, лише `Admin`, лічильник тривог `OpenAlerts` при `Unlock()`).
- **Центральна система та консольне меню (`UniversitySystem`, `IAccessAuthorized`, `ILoggable`, `Program`):**
  - реалізація інтерфейсів `IAccessAuthorized` (`Authorize`, `AuthorizeAt`) та `ILoggable` (`LogEvent`), ітерація по зареєстрованих особах (`IEnumerable<Person>`), пошук за карткою та точкою доступу, ведення журналу подій;
  - інтерактивне меню в `Program.cs` із переглядом точок доступу, реєстрацією осіб, сортованим списком, перевіркою картки, проходом через точки доступу, блокуванням карток, журналом подій, демонстрацією поліморфізму та клонування карток.
- **Модульне тестування (`UniversityAccessSystem.Tests` / MSTest):**
  - модульні тести, рознесені по окремих файлах для кожного класу з аналізом покриття коду у Visual Studio.

## 🛠 Технологічний стек

- **Мова програмування:** C# (.NET)
- **Фреймворк тестування:** MSTest
- **Архітектура:** ООП, наслідування та поліморфізм, абстрактні класи й інтерфейси (`IAccessAuthorized`, `ILoggable`, `ICloneable`, `IComparable<T>`, `IEnumerable<T>`), модульне тестування
- **Тип додатка:** Console Application + Unit Test Project

## 🚀 Швидкий запуск

1. Клонуйте репозиторій та перейдіть на гілку роботи:
   ```bash
   git clone [https://github.com/PolinaTsygankova/OOP_Labs.git](https://github.com/PolinaTsygankova/OOP_Labs.git)
   cd OOP_Labs
