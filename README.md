# Task Manager API

A RESTful CRUD API for managing tasks, built with **ASP.NET Core Web API**, **Entity Framework Core** and **SQL Server**.

## Features
- Create, read, update and delete tasks
- EF Core code-first migrations
- Dependency injection and configuration via appsettings.json
- Input validation and proper HTTP status codes (200, 201, 204, 400, 404)
- Interactive API docs with Swagger

## Tech Stack
- C# / .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server (LocalDB)
- Swagger 

## Project Structure
TaskManagerApi/
├── Controllers/    # API endpoints (TasksController)
├── Models/         # TaskItem entity
├── Data/           # AppDbContext
├── Migrations/     # EF Core migrations
├── Program.cs      # App startup, DI, middleware
└── appsettings.json

## API Endpoints
| Method | Endpoint          | Description        |
|--------|-------------------|--------------------|
| GET    | /api/tasks        | Get all tasks      |
| GET    | /api/tasks/{id}   | Get a task by id   |
| POST   | /api/tasks        | Create a task      |
| PUT    | /api/tasks/{id}   | Update a task      |
| DELETE | /api/tasks/{id}   | Delete a task      |

## Getting Started
1. Clone the repo
   git clone https://github.com/<your-username>/task-manager-api.git
2. Open TaskManagerApi.sln in Visual Studio 2022
3. Set the connection string in appsettings.json
4. Package Manager Console: Update-Database
5. Press F5 and open Swagger

## Screenshots
_Add a Swagger screenshot here._

## What I Learned
OOP, LINQ, async/await, REST design, EF Core migrations, and SQL Server basics.
