# HotelApplicationMVC

[Українська](#українська) | [English](#english)

## Українська

### Опис проєкту

HotelApplicationMVC — вебзастосунок для управління готелем та бронювання номерів, розроблений у межах курсової роботи на третьому курсі.

Метою розроблення є практичне застосування принципів об'єктно-орієнтованого програмування, проєктування архітектури вебзастосунків, роботи з базами даних та автоматизованого тестування програмного забезпечення.

### Функціональні можливості

- Реєстрація та авторизація користувачів.
- Розмежування прав доступу (адміністратор та користувач).
- Перегляд, пошук і фільтрація готельних номерів.
- Бронювання номерів та перевірка їх доступності.
- Розрахунок вартості проживання і додаткових послуг.
- Управління особистим профілем та історією бронювань.
- Формування квитанцій.
- Управління номерами, гостями, послугами та бронюваннями.
- Перегляд статистичних показників на панелі адміністратора.

### Використані технології

- C#
- .NET 9
- ASP.NET Core MVC
- Entity Framework Core
- SQLite
- ASP.NET Core Identity
- AutoMapper
- FluentValidation
- Bootstrap
- NUnit
- Selenium WebDriver

### Архітектура та принципи проєктування

Вебзастосунок побудовано на основі архітектурного патерну MVC із застосуванням таких підходів:

- Об'єктно-орієнтоване програмування (ООП).
- Repository Pattern.
- Dependency Injection.
- Узагальнені класи та інтерфейси (Generics).
- DTO та ViewModel.
- Асинхронне програмування (async/await).
- Розділення відповідальності між компонентами.

### Структура проєкту

| Компонент | Призначення |
|---|---|
| Controllers | Обробка запитів і логіка вебзастосунку |
| Models | Сутності, DTO та ViewModel |
| Views | Інтерфейс користувача |
| Repositories | Доступ до даних |
| Data | Контекст і конфігурація бази даних |
| Validation | Валідація вхідних даних |
| Migrations | Керування структурою бази даних |
| TestHotelApplication | Автоматизовані UI-тести |

### Тестування

Окремий проєкт TestHotelApplication містить 37 автоматизованих тестових сценаріїв, реалізованих за допомогою NUnit та Selenium WebDriver.

Тестові сценарії охоплюють авторизацію, реєстрацію, бронювання номерів, валідацію даних, роботу особистого кабінету та функціональність адміністратора.

### Запуск проєкту

Для запуску необхідно встановити .NET 9 SDK.

```bash
git clone https://github.com/TeppeiJR/HotelApplicationMVC.git
cd HotelApplicationMVC/HotelApplication
dotnet restore
dotnet run --launch-profile https
```

---

## English

### Project Description

HotelApplicationMVC is a web application for hotel management and room booking, developed as a third-year university course project.

The purpose of the project is to gain practical experience in object-oriented programming, web application architecture, database management and automated software testing.

### Features

- User registration and authentication.
- Role-based access control (Admin and User).
- Room browsing, searching and filtering.
- Room booking and availability validation.
- Calculation of accommodation and additional service costs.
- Personal profile and booking history management.
- Booking receipt generation.
- Management of rooms, guests, services and bookings.
- Statistical overview through the administrative dashboard.

### Technology Stack

- C#
- .NET 9
- ASP.NET Core MVC
- Entity Framework Core
- SQLite
- ASP.NET Core Identity
- AutoMapper
- FluentValidation
- Bootstrap
- NUnit
- Selenium WebDriver

### Architecture and Design Principles

The web application follows the MVC architectural pattern and uses the following development approaches:

- Object-oriented programming (OOP).
- Repository Pattern.
- Dependency Injection.
- Generic classes and interfaces (Generics).
- DTOs and ViewModels.
- Asynchronous programming (async/await).
- Separation of concerns between components.

### Project Structure

| Component | Purpose |
|---|---|
| Controllers | Request handling and application logic |
| Models | Entities, DTOs and ViewModels |
| Views | User interface |
| Repositories | Data access |
| Data | Database context and configuration |
| Validation | Input data validation |
| Migrations | Database schema management |
| TestHotelApplication | Automated UI tests |

### Testing

The separate TestHotelApplication project contains 37 automated test scenarios implemented using NUnit and Selenium WebDriver.

The test scenarios cover authentication, registration, room booking, data validation, personal account management and administrative functionality.

### Getting Started

.NET 9 SDK is required to run the project.

```bash
git clone https://github.com/TeppeiJR/HotelApplicationMVC.git
cd HotelApplicationMVC/HotelApplication
dotnet restore
dotnet run --launch-profile https
```
