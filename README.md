# Record Shop API

A RESTful backend API built with ASP.NET Core and Entity Framework Core, designed to manage a record shop's album inventory.

## Technologies

- ASP.NET Core Web API (.NET 8)
- Entity Framework Core
- SQL Server (production) / InMemory (development & testing)
- NUnit & Moq (unit testing)
- Swagger / OpenAPI

## Architecture

```text
HTTP Client
    |
    v
+-------------------------------------------------------------------+
| ASP.NET Core Web API                                              |
|  ├─ Custom Validation Middleware (request guards & error mapping) |
|  ├─ Controllers (thin HTTP routing & status codes)                |
|  ├─ Service Layer (business rules)                                |
|  └─ Repository Pattern (Entity Framework Core)                    |
+---------------------------------+---------------------------------+
                                  |
                                  v
                           SQL Server DB

Test Suite: NUnit + Moq (strict TDD across Controllers, Services & Repositories)
```

## Trade-offs & Design Decisions

- **Repository Pattern over direct `DbContext` usage in services:** Although EF Core already implements unit-of-work/repository primitives, wrapping data access behind explicit repository interfaces enforces clean separation of concerns and makes unit testing business logic with Moq fast and database-free.
- **Custom validation middleware:** Centralising input validation and consistent HTTP error responses keeps controller actions thin and prevents duplicated guard logic across CRUD endpoints.
- **Strict TDD with NUnit & Moq:** Writing failing tests before implementation prevented regressions during refactoring and forced smaller, loosely coupled interfaces from the start.

## Endpoints

- `GET /api/albums` — List all albums
- `GET /api/albums/{id}` — Get album by ID
- `POST /api/albums` — Add a new album
- `PUT /api/albums/{id}` — Update an album
- `DELETE /api/albums/{id}` — Delete an album
- `GET /health` — Health check endpoint

## Running Locally

1. Clone the repo
2. Update `appsettings.Development.json` with your connection string
3. Run `dotnet ef database update`
4. Press F5 in Visual Studio

## Assumptions

- Albums have a title, artist, release year, genre, and stock quantity
- Release year must be between 1900 and one year in the future
