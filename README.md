# University Access System - Part C

Навчальний консольний C# застосунок (.NET / Visual Studio), виконаний у межах практичної роботи з об'єктно-орієнтованого програмування (частина С — «Делегати. Події»). Предметна область — **система контролю доступу в університеті** (керування картками доступу, особами, точками доступу, авторизація, журналювання подій, підключувані правила перевірки та сповіщення про події).

## ⚡ Що реалізовано в проєкті

- **Делегати (`UniversitySystem`, `Program`):**
  - власний делегат `AccessDecisionHandler(string cardNumber, int? accessPointId, bool granted, string reason)` — передає результат перевірки доступу (картка, точка, рішення, причина);
  - стандартний делегат `Action<AccessCard, Person?>` — основа для події `CardBlocked` (передає заблоковану картку та її власника);
  - стандартний делегат `Action<string>` — поле `_notifyConsole` у `Program` для виведення сповіщень у консоль;
  - стандартний делегат `Predicate<Person>` — параметр методу `FindPersonsBy(match)` для фільтрації зареєстрованих осіб (зокрема відбір активних карток);
  - стандартний делегат `Func<AccessCard, AccessPoint, bool>` — властивість `CustomAccessCheck`, що задає додаткове правило допуску через точку доступу в `AuthorizeAt`.
- **Події (`UniversitySystem`, `Program`):**
  - `AccessEvaluated` (`AccessDecisionHandler`) — виникає після кожної перевірки в `Authorize` та `AuthorizeAt`; обробник `OnAccessEvaluated` виводить `«[Сповіщення] …»` через `_notifyConsole`;
  - `CardBlocked` (`Action<AccessCard, Person?>`) — виникає після успішного блокування картки в `BlockCard`; обробник `OnCardBlocked` виводить червоне повідомлення `«[ПОДІЯ] …»`.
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
  - реалізація інтерфейсів `IAccessAuthorized` (`Authorize`, `AuthorizeAt`), `ILoggable` (`LogEvent`), ітерація по зареєстрованих особах (`IEnumerable<Person>`), пошук за карткою й точкою доступу, ведення журналу подій;
  - інтерактивне меню в `Program.cs` (пункти 1–10) із переглядом точок доступу, реєстрацією осіб, сортованим списком, перевіркою картки, проходом через точки доступу, блокуванням карток, журналом подій, демонстрацією поліморфізму, клонуванням карток та демонстрацією делегатів і подій.
- **Модульне тестування (`UniversityAccessSystem.Tests` / MSTest):**
  - **87 unit-тестів** (`87/87 Passed`), включно з тестами подій `AccessEvaluated` і `CardBlocked` та делегатів `Predicate<Person>` і `Func<AccessCard, AccessPoint, bool>`; покриття коду — **97,9%** блоків / **96,8%** рядків загалом (`UniversitySystemTests` — **98,6%** / **98,2%**).

## 🛠 Технологічний стек

- **Мова програмування:** C# (.NET)
- **Фреймворк тестування:** MSTest
- **Архітектура:** ООП, наслідування та поліморфізм, абстрактні класи й інтерфейси (`IAccessAuthorized`, `ILoggable`, `ICloneable`, `IComparable<T>`, `IEnumerable<T>`), делегати та події, модульне тестування
- **Тип додатка:** Console Application + Unit Test Project

## 🚀 Швидкий запуск

1. Клонуйте репозиторій та перейдіть на гілку роботи:

```bash
git clone -b Part_C [https://github.com/PolinaTsygankova/UniversityAccessSystem_OOP_Project.git](https://github.com/PolinaTsygankova/UniversityAccessSystem_OOP_Project.git)
cd UniversityAccessSystem_OOP_Project
