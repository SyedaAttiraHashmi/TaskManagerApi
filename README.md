# Task Manager API

A REST API for managing tasks, built with **ASP.NET Core 10**, **Entity Framework Core 10** and **SQL Server**.
Week 1 mini project of my .NET + GenAI learning roadmap.

## Features
- Full CRUD for tasks, plus categories (one-to-many relationship)
- Filtering (status, priority, category, text search) and paging
- Validation with Data Annotations (automatic 400 responses)
- Global exception handling middleware and request timing middleware
- Dependency injection with a service layer
- EF Core Code-First migrations and seed data
- Swagger UI

## Tech Stack
C# 14, .NET 10, ASP.NET Core Web API, EF Core 10, SQL Server, Swagger

## Run Locally
1. Install Visual Studio 2026 (or the .NET 10 SDK) and SQL Server (or LocalDB).
2. Update `ConnectionStrings:DefaultConnection` in `appsettings.json` if needed.
3. Run:
   ```bash
   dotnet tool install --global dotnet-ef
   dotnet ef database update
   dotnet run
   ```
4. Open `https://localhost:<port>/swagger`.

## Endpoints
| Method | Route | Description |
|---|---|---|
| GET | /api/tasks | List tasks (filters: isCompleted, priority, categoryId, search, page, pageSize) |
| GET | /api/tasks/{id} | Get a task |
| POST | /api/tasks | Create a task |
| PUT | /api/tasks/{id} | Update a task |
| PATCH | /api/tasks/{id}/complete | Mark as completed |
| DELETE | /api/tasks/{id} | Delete a task |
| GET | /api/categories | List categories with task counts |
| POST | /api/categories | Create a category |
| DELETE | /api/categories/{id} | Delete a category |
