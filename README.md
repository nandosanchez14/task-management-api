# Task Management API

[![CI](https://github.com/nandosanchez14/task-management-api/actions/workflows/ci.yml/badge.svg)](https://github.com/nandosanchez14/task-management-api/actions/workflows/ci.yml)
![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=flat&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-12-239120?style=flat&logo=csharp)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-CC2927?style=flat&logo=microsoftsqlserver)
![License](https://img.shields.io/badge/license-MIT-blue.svg)

A portfolio project: a **RESTful Task Management API** built with **ASP.NET Core 9**, demonstrating clean architecture principles, JWT authentication, repository pattern and full Swagger documentation. Built solo as a backend-skills showcase — not a project with production traffic — but built the way I'd build one: layered, tested, and CI-checked on every push.

> Built by **Fernando Sanchez** · [LinkedIn](https://www.linkedin.com/in/fernando-sanchez-hartwig-8a424b220)

---

## ✨ Features

- 🔐 **JWT Authentication** – Register, login, and secure endpoints with Bearer tokens
- 📋 **Full Task CRUD** – Create, read, update, delete tasks with filtering and pagination
- 🏗️ **Clean Architecture** – Controller → Service → Repository separation of concerns
- 🗄️ **Entity Framework Core** – Code-first migrations with SQL Server
- 📑 **Swagger / OpenAPI** – Interactive API docs out of the box
- ✅ **Unit Tests** – 10 xUnit tests covering the task and auth service layers (happy paths + edge cases), run on every push via CI
- 🛡️ **Global Error Handling** – Consistent error responses via middleware
- 📦 **DTOs + Validation** – Input validation with data annotations

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 9 Web API |
| Language | C# 12 |
| ORM | Entity Framework Core 9 |
| Database | SQL Server 2019+ |
| Auth | JWT Bearer Tokens |
| Docs | Swagger / Swashbuckle |
| Tests | xUnit + Moq |
| Patterns | Repository, Service Layer, DTO |

---

## 🚀 Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server (local or Azure SQL)
- Git

### 1. Clone the repository

```bash
git clone https://github.com/nandosanchez14/task-management-api.git
cd task-management-api
```

### 2. Configure the database

Update `src/TaskManagementAPI/appsettings.Development.json` with your SQL Server connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=TaskManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "your-super-secret-key-at-least-32-characters-long",
    "Issuer": "TaskManagementAPI",
    "Audience": "TaskManagementAPI"
  }
}
```

### 3. Apply migrations

```bash
cd src/TaskManagementAPI
dotnet ef database update
```

### 4. Run the API

```bash
dotnet run
```

Navigate to `https://localhost:5001/swagger` to explore the API.

---

## 📡 API Endpoints

### Authentication

| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/auth/register` | Register a new user |
| `POST` | `/api/auth/login` | Login and get JWT token |

### Tasks (🔐 Requires Bearer token)

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/tasks` | Get all tasks (paginated) |
| `GET` | `/api/tasks/{id}` | Get task by ID |
| `POST` | `/api/tasks` | Create new task |
| `PUT` | `/api/tasks/{id}` | Update task |
| `PATCH` | `/api/tasks/{id}/status` | Update task status |
| `DELETE` | `/api/tasks/{id}` | Delete task |

---

## 📁 Project Structure

```
task-management-api/
├── src/
│   └── TaskManagementAPI/
│       ├── Controllers/          # API Controllers
│       ├── Data/                 # DbContext + Migrations
│       ├── DTOs/                 # Data Transfer Objects
│       ├── Middleware/           # Global error handling
│       ├── Models/               # Domain entities
│       ├── Repositories/        # Data access layer
│       ├── Services/             # Business logic layer
│       ├── Program.cs            # App entry point
│       └── appsettings.json      # Configuration
├── tests/
│   └── TaskManagementAPI.Tests/ # xUnit test project
├── .gitignore
├── README.md
└── TaskManagementAPI.sln
```

---

## 🧪 Running Tests

```bash
dotnet test
```

---

## 📄 License

This project is licensed under the MIT License.
