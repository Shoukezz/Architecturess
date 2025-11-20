# Library Management System - ASP.NET Core Web API

---

## Архітектура проєкту

### Clean Architecture (4 шари)

```
src/
├── Domain/              # Ядро бізнес-логіки (не залежить ні від чого)
├── Application/         # Сервіси, DTO, валідація (залежить від Domain)
├── Infrastructure/      # Репозиторії, БД, зовнішні сервіси (залежить від Domain та Application)
└── WebAPI/             # Контролери, endpoints (залежить від усіх шарів)
```

---

## Структура проєкту

### Domain Layer (`src/Domain/`)

**Відповідальність**: Бізнес-логіка, ValueObjects, Domain Events

#### Entities (`Domain/Entities/`)
- **`Author.cs`** - Автор книги з Rich Domain Model
  - `PersonName Name` - ValueObject для імені
  - `Biography`, `BirthDate`, `Age`
  - Factory Method: `Author.Create()`
  - Method: `UpdateBiography()`

- **`Book.cs`** - Книга з бізнес-логікою управління копіями
  - `ISBN ISBN` - ValueObject
  - `TotalCopies`, `AvailableCopies` - Rich Model поля
  - Factory Method: `Book.Create()`
  - Methods: `UpdateDetails()`, `BorrowCopy()`, `ReturnCopy()`

- **`Member.cs`** - Член бібліотеки
  - `PersonName Name`, `Email Email`, `PhoneNumber PhoneNumber` - ValueObjects
  - `IsActive`, `RegistrationDate`
  - Factory Method: `Member.Create()`
  - Methods: `Activate()`, `Deactivate()`, `UpdateContactInfo()`

- **`Loan.cs`** - Позика книги
  - `LoanPeriod Period` - ValueObject
  - `IsReturned`, `ReturnDate`
  - Factory Method: `Loan.Create()`
  - Methods: `Return()`, `IsOverdue()`, `DaysOverdue()`

#### Value Objects (`Domain/ValueObjects/`)
- **`ISBN.cs`** - Валідація та форматування ISBN
- **`Email.cs`** - Валідація email адрес
- **`PhoneNumber.cs`** - Валідація номерів телефону
- **`PersonName.cs`** - Ім'я та прізвище з методом `FullName`
- **`LoanPeriod.cs`** - Період позики з StartDate та EndDate

#### Domain Events (`Domain/Events/`)
- **`IDomainEvent.cs`** - Базовий інтерфейс для подій
- **`BookLoanedEvent.cs`** - Подія видачі книги
- **`BookReturnedEvent.cs`** - Подія повернення книги

#### Interfaces (`Domain/Interfaces/`)
- **`IRepository<T>.cs`** - Generic Repository pattern
- **`IAuthorRepository.cs`**, **`IBookRepository.cs`**, **`IMemberRepository.cs`**, **`ILoanRepository.cs`**
- **`IUnitOfWork.cs`** - Координація транзакцій між репозиторіями

#### Services (`Domain/Services/`)
- **`LoanDomainService.cs`** - Доменна бізнес-логіка для складних операцій з позиками

---

### Application Layer (`src/Application/`)

**Відповідальність**: Use Cases, DTO, AutoMapper, валідація, сервіси

#### DTOs (`Application/DTOs/`)

**Базові DTO:**
- **`AuthorDto.cs`** - DTO з `FullName`, `Age`, `BooksCount`
- **`BookDto.cs`** - DTO з `ISBN` (string), `AuthorName` (замість об'єкта)
- **`MemberDto.cs`** - DTO з `FullName`, `Email`, `PhoneNumber`
- **`LoanDto.cs`** - DTO з `BookTitle`, `MemberName`, `IsOverdue`

**Create/Update DTO підпапки:**
- `Author/CreateAuthorDto.cs`, `UpdateAuthorDto.cs`
- `Book/CreateBookDto.cs`, `UpdateBookDto.cs`
- `Member/CreateMemberDto.cs`, `UpdateMemberDto.cs`
- `Loan/CreateLoanDto.cs`

#### Services (`Application/Services/`)
- **`AuthorService.cs`** - CRUD операції з авторами
- **`BookService.cs`** - CRUD + кешування через Memcached
- **`MemberService.cs`** - Управління членами бібліотеки
- **`LoanService.cs`** - Базові операції з позиками
- **`BookLoanService.cs`** - SOLID: Окремий сервіс для складних операцій видачі/повернення книг через Unit of Work

#### Validators (`Application/Validators/`)
FluentValidation для всіх Create/Update DTO:
- **`CreateAuthorDtoValidator.cs`** - Валідація даних автора
- **`CreateBookDtoValidator.cs`** - Валідація книги (Title, ISBN, Year, TotalCopies)
- **`CreateMemberDtoValidator.cs`** - Валідація члена (FirstName, LastName, Email, Phone)
- **`CreateLoanDtoValidator.cs`** - Валідація позики
- **`UpdateAuthorDtoValidator.cs`**, **`UpdateBookDtoValidator.cs`**, **`UpdateMemberDtoValidator.cs`**

#### Mappings (`Application/Mappings/`)
- **`MappingProfile.cs`** - AutoMapper конфігурація для всіх Entity ↔ DTO
  - ValueObjects → Primitives (`ISBN.Value → string`)
  - Складні об'єкти → Flat DTO (`Author.Name.FullName → authorName`)
  - Factory Methods для створення Entity

#### Event Handlers (`Application/EventHandlers/`)
- **`BookLoanedEventHandler.cs`** - Обробка події видачі книги
- **`BookReturnedEventHandler.cs`** - Обробка події повернення

#### Interfaces (`Application/Interfaces/`)
- **`IAuthorService.cs`**, **`IBookService.cs`**, **`IMemberService.cs`**, **`ILoanService.cs`**
- **`ICustomLogger.cs`** - Абстракція для логування

---

### Infrastructure Layer (`src/Infrastructure/`)

**Відповідальність**: Реалізація репозиторіїв, БД, кешування, зовнішні сервіси

#### Data (`Infrastructure/Data/`)
- **`LibraryContext.cs`** - EF Core DbContext з In-Memory Database
  - DbSet для всіх Entity
  - ValueObject конфігурація (Owned Types)
  - Seed Data (початкові автори і книги)

- **`UnitOfWork.cs`** - Реалізація Unit of Work pattern
  - Координація транзакцій між репозиторіями
  - Метод `SaveChangesAsync()` для атомарного збереження

#### Repositories (`Infrastructure/Repositories/`)
- **`Repository<T>.cs`** - Generic Repository з базовими CRUD
- **`AuthorRepository.cs`** - Специфічні запити для авторів
- **`BookRepository.cs`** - Запити з фільтрацією та пошуком книг
- **`MemberRepository.cs`** - Запити для членів (`GetByEmailAsync`, `GetActiveMembersAsync`)
- **`LoanRepository.cs`** - Запити позик (`GetActiveLoansByMemberAsync`, `GetOverdueLoansAsync`)

#### Services (`Infrastructure/Services/`)
- **`ConsoleLogger.cs`** - Реалізація ICustomLogger з Singleton lifetime та унікальним InstanceId

#### Events (`Infrastructure/Events/`)
- **`DomainEventDispatcher.cs`** - Диспетчер для Domain Events

---

### WebAPI Layer (`src/WebAPI/`)

**Відповідальність**: HTTP endpoints, Swagger, DI конфігурація

#### Controllers (`WebAPI/Controllers/`)
- **`AuthorsController.cs`** - CRUD endpoints для авторів
  - `GET /api/Authors` - Список всіх авторів
  - `GET /api/Authors/{id}` - Автор за ID
  - `POST /api/Authors` - Створення автора
  - `PUT /api/Authors/{id}` - Оновлення автора
  - `DELETE /api/Authors/{id}` - Видалення автора

- **`BooksController.cs`** - CRUD + фільтрація книг
  - `GET /api/Books` - Список книг (з кешуванням через Memcached)
  - `GET /api/Books/{id}` - Книга за ID (з кешуванням)
  - `GET /api/Books/available` - Доступні книги
  - `POST /api/Books` - Створення книги
  - `PUT /api/Books/{id}` - Оновлення книги
  - `DELETE /api/Books/{id}` - Видалення книги

- **`MembersController.cs`** - Управління членами
  - `GET /api/Members` - Список членів
  - `GET /api/Members/{id}` - Член за ID
  - `GET /api/Members/by-email/{email}` - Пошук за email
  - `GET /api/Members/active` - Активні члени
  - `POST /api/Members` - Створення члена
  - `PUT /api/Members/{id}` - Оновлення члена
  - `DELETE /api/Members/{id}` - Видалення члена

- **`LoansController.cs`** - Операції з позиками
  - `GET /api/Loans` - Всі позики
  - `GET /api/Loans/active` - Активні позики
  - `POST /api/Loans/uow/loan-out` - **Unit of Work Demo**: Видача книги
  - `POST /api/Loans/uow/{loanId}/return` - **UoW Demo**: Повернення книги
  - `GET /api/Loans/uow/member/{memberId}/active` - **UoW Demo**: Активні позики члена
  - `GET /api/Loans/uow/overdue` - **UoW Demo**: Прострочені позики

#### Configuration (`WebAPI/`)
- **`Program.cs`** - Налаштування DI Container:
  - **Singleton**: `ICustomLogger` (ConsoleLogger)
  - **Scoped**: `IUnitOfWork`, repositories, services
  - **Transient**: validators
  - FluentValidation auto-validation
  - AutoMapper з `MappingProfile`
  - EnyimMemcached client для Memcached
  - Swagger з детальним описом

- **`appsettings.json`** - Конфігурація Memcached:
  ```json
  "enyimMemcached": {
    "Servers": [{"Address": "localhost", "Port": 11211}],
    "SocketPool": {...}
  }
  ```

---

## Тестування

### PowerShell скрипти

#### **`test-final-integration.ps1`**
E2E Integration тестування всіх компонентів:
- FluentValidation (невалідні дані → 400 Bad Request)
- AutoMapper (Entity → DTO з `authorName`, `fullName`)
- Generic Repository (CRUD операції)
- Unit of Work (транзакційність при видачі книги)
- SOLID (BookLoanService координує операції)
- DDD Rich Model (AvailableCopies змінюється автоматично)
- ValueObjects (ISBN як string у DTO)
- Memcached Caching (перевірка швидкості запитів)

#### **`final-exam.ps1`**
Фінальна перевірка всіх 8 практик + 8 лабораторних:
- Практика 1: ASP.NET Core API
- Лаба 1: Clean Architecture
- Практика 2: Entity Framework Core
- Лаба 2: Repository Pattern
- Практика 3: DDD (Rich Model & Factory)
- Лаба 3: Value Objects
- Практика 4: DI Container
- Лаба 4: SOLID
- Практика 5: Generic Repository
- Лаба 5: Unit of Work
- Практика 6: DTO
- Лаба 6: AutoMapper
- Практика 7: FluentValidation
- Лаба 7: Business Rules Validation
- Практика 8: Event Driven Design
- Лаба 8: Docker & Memcached Caching

#### **`start-app.ps1`**
Швидкий запуск API:
- Запускає `dotnet run` у фоновому режимі
- Відкриває Swagger у браузері
- Зупиняється при натисканні клавіші

#### **`restart-app.ps1`**
Повний перезапуск API:
- Зупиняє існуючі процеси на порту 5000
- Компілює проект (`dotnet build`)
- Запускає новий екземпляр API
- Перевіряє доступність

---

## Використані технології та патерни

### Архітектурні патерни
- **Clean Architecture** - 4 шари з чіткими залежностями
- **Domain-Driven Design (DDD)**:
  - Rich Domain Model (поведінка в Entity)
  - Value Objects (імутабельні об'єкти значень)
  - Factory Methods (контрольоване створення Entity)
  - Domain Events (події домену)
  - Domain Services (складна бізнес-логіка)

### Дизайн патерни
- **Repository Pattern** - Абстракція доступу до даних
- **Generic Repository** - Базовий репозиторій `Repository<T>`
- **Unit of Work** - Координація транзакцій між репозиторіями
- **Dependency Injection** - IoC Container з різними Lifetime:
  - Singleton (Logger)
  - Scoped (Repositories, Services, UnitOfWork)
  - Transient (Validators)
- **SOLID Principles**:
  - **S**RP: BookLoanService окремо від BookService
  - **O**CP: IRepository розширюється без модифікації
  - **L**SP: Всі repositories реалізують IRepository
  - **I**SP: Маленькі інтерфейси (IAuthorService, IBookService...)
  - **D**IP: Залежність від абстракцій (інтерфейсів)

### Бібліотеки та фреймворки
- **.NET 8.0** - ASP.NET Core Web API
- **Entity Framework Core** - In-Memory Database
- **AutoMapper 15.1.0** - Маппінг Entity ↔ DTO
- **FluentValidation 13+** - Декларативна валідація
- **EnyimMemcachedCore 3.4.5** - Memcached клієнт для розподіленого кешування
- **Swagger/OpenAPI** - Документація API

### Кешування
- **Memcached** (розподілене кешування):
  - Cache-Aside Pattern
  - TTL: 600 секунд (10 хвилин) для списків
  - TTL: 300 секунд (5 хвилин) для доступних книг
  - Graceful degradation при недоступності кешу
  - Інвалідація кешу при Create/Update/Delete

---

## Як запустити

### Вимоги
- .NET 8.0 SDK
- Docker Desktop (для Memcached) - опціонально

### Крок 1: Запуск Memcached (опціонально)
```powershell
docker run -d -p 11211:11211 --name memcached memcached:latest
```

### Крок 2: Запуск API
```powershell
.\start-app.ps1
```
Або вручну:
```powershell
cd src/WebAPI
dotnet run
```

### Крок 3: Запуск тестів
```powershell
.\test-final-integration.ps1
```

### Крок 4: Фінальна перевірка
```powershell
.\final-exam.ps1
```

---

## Endpoints

### Swagger UI
```
http://localhost:5000/swagger
```

### API Base URL
```
http://localhost:5000/api
```

### Приклади запитів

**Створення автора:**
```http
POST /api/Authors
Content-Type: application/json

{
  "firstName": "Тарас",
  "lastName": "Шевченко",
  "biography": "Український поет",
  "birthDate": "1814-03-09"
}
```

**Створення книги:**
```http
POST /api/Books
Content-Type: application/json

{
  "title": "Кобзар",
  "isbn": "978-966-03-4923-6",
  "authorId": 1,
  "publishedYear": 1840,
  "genre": "Поезія",
  "totalCopies": 10
}
```

**Видача книги (Unit of Work):**
```http
POST /api/Loans/uow/loan-out
Content-Type: application/json

{
  "bookId": 1,
  "memberId": 1,
  "dueDate": "2025-12-05T00:00:00"
}
```

---

## Основні переваги реалізації

### 1. Чиста архітектура
- Незалежність Domain від Infrastructure
- Легке тестування кожного шару
- Простота підтримки та розширення

### 2. DDD з Rich Domain Model
- Бізнес-логіка в Entity, а не в сервісах
- ValueObjects для валідації та інкапсуляції
- Factory Methods для контролю створення

### 3. SOLID та патерни
- Кожен клас має одну відповідальність
- Залежність від абстракцій (інтерфейсів)
- Unit of Work для транзакційності

### 4. Розподілене кешування
- Memcached для масштабованості
- Cache-Aside Pattern
- Graceful degradation

### 5. Автоматизоване тестування
- E2E тести всіх компонентів
- Перевірка валідації, маппінгу, транзакцій
- PowerShell скрипти для автоматизації
