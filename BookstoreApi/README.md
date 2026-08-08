# Bookstore API (Backend)

ASP.NET Core Web API for managing books, using EF Core (SQL Server) and FluentValidation.

## Requirements
- .NET 8 SDK
- SQL Server (LocalDB is fine for local dev)

## Setup

1. Restore packages:
   ```
   dotnet restore
   ```

2. Create the database — pick ONE option:

   **Option A — EF Core Migrations**
   ```
   dotnet tool install --global dotnet-ef   # if not already installed
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

   **Option B — SQL Script**
   Run `Database/CreateTables.sql` against your SQL Server instance
   (e.g. in SSMS or Azure Data Studio).

3. Check the connection string in `appsettings.json` matches your SQL Server instance.

4. Run the API:
   ```
   dotnet run
   ```
   Swagger UI opens at `https://localhost:<port>/swagger` for manual testing.

## Endpoints

| Method | Route             | Description          |
|--------|-------------------|-----------------------|
| GET    | /api/books        | Get all books         |
| GET    | /api/books/{id}   | Get a single book     |
| POST   | /api/books        | Add a new book        |
| PUT    | /api/books/{id}   | Update a book         |
| DELETE | /api/books/{id}   | Delete a book         |

## Validation (FluentValidation)

Defined in `Validators/BookRequestDtoValidator.cs`:
- **Title**: required, max 200 chars.
- **ISBN**: required, max 20 chars, must be unique (checked against the database;
  excludes the current book's own row when updating).
- **AvailableCopies**: cannot be negative.

Validation failures return `400 Bad Request` with a body like:
```json
{
  "errors": {
    "Title": ["Title is required."],
    "ISBN": ["ISBN must be unique."]
  }
}
```

## Mapping (AutoMapper)

`Mapping/BookMappingProfile.cs` defines the Entity <-> DTO mappings:
- `Book -> BookResponseDto` (used for all GET responses)
- `BookRequestDto -> Book` (used on create; `Id` is ignored)

The controller injects `IMapper` and calls `_mapper.Map<...>(...)` instead of
mapping fields by hand. On update, `_mapper.Map(dto, book)` maps onto the
already-tracked entity in place.

## Project Structure
```
BookstoreApi/
├── Controllers/BooksController.cs
├── Models/Book.cs                       # EF Core entity
├── DTOs/BookDto.cs                      # Request/response shapes
├── Validators/BookRequestDtoValidator.cs # FluentValidation rules
├── Mapping/BookMappingProfile.cs        # AutoMapper profile
├── Data/AppDbContext.cs                 # EF Core DbContext
├── Database/CreateTables.sql            # Alternative to EF migrations
├── Program.cs
└── appsettings.json
```
