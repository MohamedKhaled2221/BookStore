```markdown
# Bookstore Management App

Full-stack solution for the **Junior Full Stack Developer Assessment (.NET & Angular)**.
A simple app for a bookstore to manage its books: add, edit, delete, and browse.

## Business Scenario

A bookstore needs a simple application to manage its books. Each book has:
- Title
- Author
- ISBN
- Category
- Available Copies

## Tech Stack

| Layer      | Technology                                              |
|------------|------------------------------------------------------------|
| Backend    | ASP.NET Core Web API, Entity Framework Core (SQL Server) |
| Validation | FluentValidation                                          |
| Mapping    | AutoMapper                                                 |
| Frontend   | Angular (Reactive Forms, Router, HttpClient)               |
| Database   | SQL Server (EF Core Migrations, plus a raw SQL script)     |

## Project Structure

```
BookStore-main/
├── BookstoreApi/           # ASP.NET Core Web API (see BookstoreApi/README.md)
└── bookstore-frontend/     # Angular app (see bookstore-frontend/README.md)
```

## Quick Start

Run the backend first, then the frontend — the Angular app calls the API directly.

### 1. Backend (ASP.NET Core API)

```
cd BookstoreApi
dotnet restore
dotnet ef database update      # or run Database/CreateTables.sql manually
dotnet run
```

Note the URL/port printed in the console (e.g. `https://localhost:7000`) — Swagger UI
is available at `https://localhost:7000/swagger` for manual testing.

Full details: [`BookstoreApi/README.md`](./BookstoreApi/README.md)

### 2. Frontend (Angular)

```
cd bookstore-frontend
npm install
npm start
```

Before running, set `apiUrl` in `bookstore-frontend/src/environments/environment.ts`
to match the backend's port from step 1.

Open `http://localhost:4200`.

Full details: [`bookstore-frontend/README.md`](./bookstore-frontend/README.md)

> The backend's CORS policy only allows `http://localhost:4200` by default — keep
> that port for the frontend, or update the CORS policy in `BookstoreApi/Program.cs`.

## Features

**Backend REST API**
- Add a new book
- Update book details
- Delete a book
- Retrieve all books
- Retrieve a single book by ID

**Frontend**
- Books List page (table view with Edit/Delete actions)
- Add / Edit Book page (single shared form)

**Validation** (enforced on both client and server)
- Title is required
- ISBN must be unique
- Available Copies cannot be negative

## Deliverables Checklist

- [x] ASP.NET Core API
- [x] Angular Application
- [x] EF Core Migrations + SQL Script (`BookstoreApi/Database/CreateTables.sql`)
- [x] README
```
