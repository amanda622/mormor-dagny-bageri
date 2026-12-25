# Mormor Dagnys bageri

A desktop app for a small bakery to keep track of its **suppliers** and **ingredients**.
Built with Avalonia (MVVM), Entity Framework Core and PostgreSQL.

## Features
- List suppliers and ingredients (each ingredient shows its supplier)
- Add a supplier
- Add an ingredient and pick its supplier from a dropdown
- Edit an ingredient's price and supplier
- Delete an ingredient or a supplier (with a confirmation dialog)
- Deleting a supplier keeps its ingredients – their supplier is shown as *Saknas*
- Form validation: required fields, valid price, unique article number

## Tech stack
| Area | Technology |
|---|---|
| Runtime | .NET 10 |
| UI | Avalonia 12, CommunityToolkit.Mvvm |
| Data access | Entity Framework Core 10, Npgsql |
| Database | PostgreSQL |

## Project structure
```
Core/            Entities and repository interfaces (no dependencies)
Infrastructure/  DbContext, entity configurations, migrations, repositories, seed data
Client/          Avalonia app: views, view models, DTOs, mapping, dependency injection
```
`Client → Infrastructure → Core`

- **Generic repository** (`IGenericRepository<T>`) for add, update, delete and save on any table
- **DTOs** – the UI never uses entities directly
- **Dependency injection** – view models receive their repositories through the constructor

## Getting started

### Requirements
- .NET 10 SDK
- A running PostgreSQL server

### 1. Set the connection string
The connection string is stored with user secrets, not in the code:
```bash
dotnet user-secrets set "ConnectionStrings:pgsql" "Host=localhost;Port=5432;Database=bakery_db;Username=<your-user>;Password=<your-password>" --project Client
```

### 2. Run
```bash
cd Client
dotnet run
```
On start the app applies the migrations and fills empty tables with test data from `Infrastructure/Data/TestData/`.
Run it from the `Client` folder so the test data files can be found.

## Earlier version
Version `v1.0` was a SQLite database design with SQL scripts:
- `Scripts/` – SQL scripts (create tables, test data, test queries)
- `Design/erd.png` – ER diagram
- `bakery.db` – SQLite database with test data
