# Bookstore Frontend (Angular)

Angular app with two pages: **Books List** and **Add/Edit Book**, talking to the
ASP.NET Core Bookstore API.

## Requirements
- Node.js 18+
- Angular CLI (`npm install -g @angular/cli`) — optional, `npx ng` also works

## Setup

1. Install dependencies:
   ```
   npm install
   ```

2. Point the app at your backend: edit `src/environments/environment.ts` and
   set `apiUrl` to your running API's base URL (check the port `dotnet run`
   prints, e.g. `https://localhost:7000/api`).

3. Run the dev server:
   ```
   npm start
   ```
   Open `http://localhost:4200`.

> Note: the backend's CORS policy (`Program.cs`) only allows `http://localhost:4200`
> by default — keep that port, or update the CORS policy to match.

## Pages

- **Books List** (`/books`) — table of all books, with Edit/Delete actions and an "Add Book" button.
- **Add/Edit Book** (`/books/new`, `/books/:id/edit`) — one shared form used for both create and update.

## Validation

Client-side (Angular Reactive Forms), mirroring the backend rules:
- **Title**: required
- **ISBN**: required
- **Available Copies**: cannot be negative

ISBN uniqueness is enforced by the backend (it requires a database lookup), so the
form also surfaces server-side validation errors (e.g. "ISBN must be unique.")
returned from the API under each matching field.

## Project Structure
```
bookstore-frontend/
├── src/
│   ├── app/
│   │   ├── books-list/         # Books List page
│   │   ├── book-form/          # Add/Edit Book page (shared form)
│   │   ├── models/book.model.ts
│   │   ├── services/book.service.ts
│   │   ├── app.module.ts
│   │   └── app-routing.module.ts
│   ├── environments/environment.ts
│   └── styles.css
├── angular.json
├── package.json
└── tsconfig.json
```
