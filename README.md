# Library Management System API

Built with ASP.NET Core Web API (.NET 10), EF Core, SQL Server, and JWT auth.

---

## Project Structure

```
LibraryManagementSystem.API         → Controllers, Program.cs
LibraryManagementSystem.Business    → Services, DTOs, JwtHelper
LibraryManagementSystem.Data        → Models, AppDbContext, DataSeeder
```

3 separate projects so each layer has one job. Data doesn't know about HTTP, and the API layer doesn't touch the database directly.

---

## Design Decisions

**No Repository Pattern**
Services call `AppDbContext` directly. EF Core's `DbSet` is already an abstraction over the database, so adding another layer on top felt unnecessary for a project this size.

**No AutoMapper**
Every service has a private `MapToDto()` method. Keeps the mapping visible and close to where it's used, instead of having to chase down a mapping profile somewhere else.

**Member vs User**
Two separate tables with different purposes:
- `User` — logs into the API. Has a role (Admin, Librarian, Staff).
- `Member` — a library patron who borrows books. No login.

**Book Status**
Just an enum on the `Book` table: `In` or `Out`. Flips when a borrow or return happens. No separate availability table needed.

**Overdue Detection**
Not stored in the database. Calculated on the fly: `!IsReturned && DueDate < DateTime.Now`. Simpler and always accurate.

**Password Hashing**
Using `PasswordHasher<T>` from the Microsoft.AspNetCore.Identity package — just the hasher, not the full Identity system. Gets secure hashing without pulling in all the Identity overhead.

**Category Hierarchy**
Self-referencing table with `ParentCategoryId`. Supports parent/child categories in a single table. Set to `DeleteBehavior.Restrict` so you can't accidentally delete a parent category that still has children.

---

## Authentication

Every endpoint requires a JWT token except login.

```
POST /api/auth/login
Body: { "username": "admin", "password": "Admin@123" }
```

Then pass the token on every request:
```
Authorization: Bearer <token>
```

---

## Default Accounts

Seeded automatically on first run.

| Username   | Password       | Role      |
|------------|----------------|-----------|
| admin      | Admin@123      | Admin     |
| librarian1 | Librarian@123  | Librarian |
| staff1     | Staff@123      | Staff     |

---

## Permissions

| Action             | Admin | Librarian | Staff |
|--------------------|-------|-----------|-------|
| Read               | ✅    | ✅        | ✅    |
| Create / Update    | ✅    | ✅        | ❌    |
| Delete             | ✅    | ❌        | ❌    |
| Borrow / Return    | ✅    | ✅        | ❌    |
| Manage users       | ✅    | ❌        | ❌    |

---

## Endpoints

**Auth**
```
POST   /api/auth/login
```

**Books**
```
GET    /api/books
GET    /api/books/{id}
GET    /api/books/search/title?title=
GET    /api/books/search/author?authorName=
GET    /api/books/search/category/{id}
GET    /api/books/status/{status}
POST   /api/books
PUT    /api/books/{id}
DELETE /api/books/{id}
```

**Borrow**
```
GET    /api/borrow
GET    /api/borrow/member/{id}
GET    /api/borrow/overdue
POST   /api/borrow/borrow
POST   /api/borrow/return
```

**Authors, Publishers, Categories, Members, Users** all follow the same CRUD pattern.

---

## Running Locally

1. Set your connection string in `appsettings.json`
2. Run the project — migrations and seed data run automatically on startup
3. Go to `/swagger`, login to get a token, then click Authorize and paste `Bearer <token>`
