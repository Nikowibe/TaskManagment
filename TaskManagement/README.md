# Task Management System

ASP.NET Core 8 Web API — სრულფუნქციური Task Management სისტემა პროექტების, ამოცანებისა და კომენტარების მართვისთვის.

---

## ტექნოლოგიები

| ფენა | ტექნოლოგია |
|------|-----------|
| Web API | ASP.NET Core 8 |
| ORM | Entity Framework Core 8 |
| Database | SQL Server (LocalDB for dev) |
| Validation | FluentValidation 11 |
| Mapping | AutoMapper 13 |
| Testing | xUnit + Moq + FluentAssertions |
| Docs | Swagger / OpenAPI |

---

## არქიტექტურა

```
TaskManagement/
├── src/
│   ├── TaskManagement.Core/            # Domain layer
│   │   ├── Entities/                   # User, Project, TaskItem, Comment
│   │   ├── DTOs/                       # Request / response DTOs
│   │   ├── Interfaces/                 # IRepository, IService abstractions
│   │   ├── Validators/                 # FluentValidation validators
│   │   └── Exceptions/                 # Custom exceptions
│   │
│   ├── TaskManagement.Infrastructure/  # Data layer
│   │   ├── Data/                       # ApplicationDbContext
│   │   ├── Repositories/               # Repository implementations
│   │   └── Migrations/                 # EF Core migrations
│   │
│   └── TaskManagement.API/             # Presentation layer
│       ├── Controllers/                # UsersController, ProjectsController,
│       │                               #   TaskItemsController, CommentsController
│       ├── Services/                   # Business logic services
│       ├── Middleware/                 # Global exception handler, ValidationFilter
│       ├── Mapping/                    # AutoMapper profile
│       └── Extensions/                 # DI registration
│
└── tests/
    └── TaskManagement.Tests/
        ├── Services/                   # Unit tests (UserService, ProjectService,
        │                               #   TaskItemService, CommentService, Validators)
        └── Helpers/                    # TestHelpers (AutoMapper, InMemory DB)
```

---

## გაშვება ლოკალურად

### მოთხოვნები
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server LocalDB (Visual Studio-სთან ერთად ან [ცალკე](https://docs.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb))

### ნაბიჯები

```bash
# 1. Clone
git clone <repo-url>
cd TaskManagement

# 2. Restore
dotnet restore

# 3. გაუშვი (migration ავტომატურად გამოყენება Program.cs-ში)
cd src/TaskManagement.API
dotnet run
```

API ავტომატურად:
- შექმნის `TaskManagementDb` ბაზას LocalDB-ში
- გაუშვებს migrations
- ჩაასვამს seed data-ს (3 user, 2 project, 3 task, 2 comment)

Swagger UI: **http://localhost:5000** (root URL)

---

## Connection String კონფიგურაცია

`src/TaskManagement.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TaskManagementDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

SQL Server Express-ისთვის:
```
Server=.\\SQLEXPRESS;Database=TaskManagementDb;Trusted_Connection=True;TrustServerCertificate=True
```

---

## API Endpoints

### Users

| Method | Endpoint | აღწერა |
|--------|----------|--------|
| GET | `/api/users` | ყველა user (paged) |
| GET | `/api/users/{id}` | User by ID |
| POST | `/api/users` | ახალი user |
| PUT | `/api/users/{id}` | User-ის განახლება |
| DELETE | `/api/users/{id}` | User-ის წაშლა |

### Projects

| Method | Endpoint | აღწერა |
|--------|----------|--------|
| GET | `/api/projects` | ყველა project (paged) |
| GET | `/api/projects/{id}` | Project by ID |
| POST | `/api/projects` | ახალი project |
| PUT | `/api/projects/{id}` | Project-ის განახლება |
| DELETE | `/api/projects/{id}` | Project-ის წაშლა |

### TaskItems

| Method | Endpoint | აღწერა |
|--------|----------|--------|
| GET | `/api/taskitems` | ყველა task (paged + filters) |
| GET | `/api/taskitems/{id}` | Task by ID |
| POST | `/api/taskitems` | ახალი task |
| PUT | `/api/taskitems/{id}` | Task-ის განახლება |
| DELETE | `/api/taskitems/{id}` | Task-ის წაშლა |

### Comments

| Method | Endpoint | აღწერა |
|--------|----------|--------|
| GET | `/api/comments` | ყველა comment (paged) |
| GET | `/api/comments/{id}` | Comment by ID |
| GET | `/api/comments/task/{taskId}` | Task-ის ყველა comment |
| POST | `/api/comments` | ახალი comment |
| PUT | `/api/comments/{id}` | Comment-ის განახლება |
| DELETE | `/api/comments/{id}` | Comment-ის წაშლა |

---

## Query Parameters (Pagination / Filtering / Sorting)

```
GET /api/taskitems?pageNumber=1&pageSize=10&searchTerm=auth&sortBy=title&sortDescending=false&projectId=1&status=InProgress
```

| პარამეტრი | ტიპი | აღწერა |
|-----------|------|--------|
| `pageNumber` | int | გვერდის ნომერი (default: 1) |
| `pageSize` | int | გვერდის ზომა (max: 100, default: 10) |
| `searchTerm` | string | ძიება სახელში / აღწერაში |
| `sortBy` | string | სორტირების ველი |
| `sortDescending` | bool | კლებადი სორტირება |
| `projectId` | int | (tasks only) ფილტრი project-ით |
| `assignedUserId` | int | (tasks only) ფილტრი user-ით |
| `status` | string | (tasks only) Todo / InProgress / Done / Cancelled |

---

## TaskItem Status Values

| მნიშვნელობა | სახელი |
|------------|--------|
| 0 | Todo |
| 1 | InProgress |
| 2 | Done |
| 3 | Cancelled |

---

## Validation Rules

### User
- `FirstName` — სავალდებულო, max 50 სიმბოლო
- `LastName` — სავალდებულო, max 50 სიმბოლო
- `Email` — სავალდებულო, ვალიდური ფორმატი, max 100 სიმბოლო, უნიკალური

### Project
- `Name` — სავალდებულო, max 100 სიმბოლო
- `Description` — არასავალდებულო, max 500 სიმბოლო

### TaskItem
- `Title` — სავალდებულო, max 200 სიმბოლო
- `ProjectId` — > 0, უნდა არსებობდეს
- `AssignedUserId` — > 0, უნდა არსებობდეს (თუ მოცემულია)

### Comment
- `Content` — სავალდებულო, max 2000 სიმბოლო
- `TaskId` — > 0, უნდა არსებობდეს

---

## Unit Tests გაშვება

```bash
dotnet test
```

### სატესტო გადაფარვა (Coverage)

```
Tests/Services/
  UserServiceTests     — 8 tests  (Create, Read, Update, Delete + edge cases)
  ProjectServiceTests  — 8 tests
  TaskItemServiceTests — 10 tests (+ FK validation: project/user not found)
  CommentServiceTests  — 9 tests  (+ GetByTaskId)
  ValidatorTests       — 15 tests (FluentValidation rules)
Total: ~50 unit tests
```

---

## Error Handling

ყველა შეცდომა დამუშავდება `ExceptionHandlingMiddleware`-ით:

```json
{
  "statusCode": 404,
  "message": "User with ID 99 was not found.",
  "timestamp": "2024-01-15T10:30:00Z"
}
```

| Exception | HTTP Status |
|-----------|------------|
| `NotFoundException` | 404 Not Found |
| `ValidationException` | 400 Bad Request |
| `ConflictException` | 409 Conflict |
| `BusinessException` | 400 Bad Request |
| სხვა | 500 Internal Server Error |

---

## Database Setup (Alternative: SQL Script)

EF Core migration-ების ნაცვლად შეგიძლიათ გამოიყენოთ:

```bash
sqlcmd -S "(localdb)\mssqllocaldb" -i database/init.sql
```

---

## პროექტის სტრუქტურის დიზაინ პატერნები

- **Repository Pattern** — ბაზასთან წვდომა abstracted `IRepository<T>`-ით
- **Service Layer** — ბიზნეს ლოგიკა controller-ებიდან გამოტანილია
- **Dependency Injection** — ყველა სერვისი registered `IServiceCollection`-ში
- **AutoMapper** — Entity → DTO კონვერტაცია mapping profile-ით
- **FluentValidation** — input ვალიდაცია ASP.NET pipeline-ში
- **Global Exception Middleware** — ცენტრალიზებული error handling
