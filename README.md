# Record Shop API

A RESTful backend API built with ASP.NET Core and Entity Framework Core, designed to manage a record shop's album inventory.

## Technologies
- ASP.NET Core Web API (.NET 8)
- Entity Framework Core
- SQL Server (production) / InMemory (development & testing)
- NUnit & Moq (unit testing)
- Swagger / OpenAPI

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
