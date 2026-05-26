# ГолосРСО — Система электронного голосования
### Республика Северная Осетия – Алания, г. Владикавказ

---

## Команда разработчиков
- **Неграш Никита** — Backend-разработчик
- **Дзагоев Марат** — Frontend-разработчик  
- **Тотоев Александр** — Fullstack / Тестирование

---

## Технологии
- ASP.NET Core 8 MVC (C#)
- Entity Framework Core + SQLite
- ASP.NET Core Identity
- Bootstrap 5

---

## Запуск проекта в Visual Studio 2022

### Шаг 1 — Открыть проект
```
File → Open → Project/Solution → VotingSystem.csproj
```

### Шаг 2 — Восстановить пакеты NuGet
```
Tools → NuGet Package Manager → Manage NuGet Packages for Solution
   → нажать Restore
```
или через Package Manager Console:
```powershell
Update-Package -reinstall
```

### Шаг 3 — Применить миграцию БД
В **Package Manager Console** (Tools → NuGet Package Manager → PMC):
```powershell
Add-Migration InitialCreate
Update-Database
```
> База данных SQLite (voting.db) создастся автоматически в папке проекта.
> Тестовые кандидаты загружаются при первом запуске через DbInitializer.

### Шаг 4 — Запустить приложение
Нажать **F5** или кнопку **Run (https)**

---

## Структура проекта
```
VotingSystem/
├── Controllers/
│   ├── HomeController.cs       # Главная, О системе
│   ├── CandidatesController.cs # Список, детали, голосование
│   └── AccountController.cs   # Регистрация, вход, выход
├── Models/
│   ├── Candidate.cs            # Кандидат
│   ├── Vote.cs                 # Голос
│   └── ApplicationUser.cs     # Пользователь (расширение Identity)
├── Data/
│   ├── ApplicationDbContext.cs # EF Core контекст
│   └── DbInitializer.cs       # Тестовые данные
├── ViewModels/
│   └── ViewModels.cs          # Register/Login/Vote ViewModels
├── Views/
│   ├── Home/       Index.cshtml, About.cshtml
│   ├── Candidates/ Index.cshtml, Details.cshtml, MyVote.cshtml
│   ├── Account/    Register.cshtml, Login.cshtml
│   └── Shared/     _Layout.cshtml
├── Program.cs
└── appsettings.json
```

---

## Функциональность

| Функция | Описание |
|---|---|
| Регистрация | Ввод ФИО, email, пароля, даты рождения (18+), района |
| Авторизация | Вход/выход с поддержкой "Запомнить меня" |
| Список кандидатов | Все кандидаты с рейтингом и прогресс-баром |
| Подробности | Биография, программа, кнопка голосования |
| Голосование | Однократное, защита от повторного |
| Мой голос | Личный кабинет с информацией о поданном голосе |
| Главная | Статистика (кандидаты, голоса, избиратели), топ-3 |
| О системе | Описание проекта, команда разработчиков |

---

## Разграничение данных

- Каждый пользователь может голосовать **только один раз**
- Пользователь видит **только свой голос** в личном кабинете
- Кнопка голосования скрыта для уже проголосовавших пользователей
- Общая статистика (рейтинг, количество голосов) **доступна всем**
- Без входа в систему голосование **недоступно**

---

## Хранение данных

Данные хранятся в **SQLite** базе данных `voting.db`:
- Таблица `AspNetUsers` — пользователи (Identity)
- Таблица `Candidates` — кандидаты  
- Таблица `Votes` — голоса (уникальный составной индекс UserId+CandidateId)
