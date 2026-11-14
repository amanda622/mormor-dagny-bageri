# Mormor Dagnys bageri – SQLite database

## Structure
- `Scripts/` – SQL scripts
- `Design/erd.png` – ERD diagram
- `bakery.db` – SQLite database with test data

## Run order
1. `droptables.sql` – drop existing tables (re-runnable)
2. `createtables.sql` – create tables with PK and FK
3. `altertables.sql` – add stock columns
4. `addtestdata.sql` – insert test data (`PRAGMA foreign_keys = ON`)
5. `testqueries.sql` – test queries
