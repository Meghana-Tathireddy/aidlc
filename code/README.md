# Team Expense Tracker

Employees submit expenses; managers approve or reject them with a comment; employees see statuses and monthly totals per category (per currency, no conversion).

Stack: .NET 8 ASP.NET Core Web API, React (Vite + TypeScript + Tailwind), PostgreSQL.

## Run locally

Prerequisites: .NET 8 SDK, Node 20+, PostgreSQL.

1. Create a database and set the connection string (default in `backend/ExpenseTracker.Api/appsettings.Development.json`):
   `Host=localhost;Port=5432;Database=expensetracker;Username=postgres;Password=postgres`
2. Start the API (applies migrations and seeds demo data in Development):
   ```
   cd backend/ExpenseTracker.Api
   dotnet run
   ```
   It listens on http://localhost:5080.
3. Start the frontend (proxies `/api` to the API):
   ```
   cd frontend
   npm install
   npm run dev
   ```
   Open http://localhost:5173.

## Demo users (Development only, password `Password123!`)

| Email | Role |
|---|---|
| manager@example.com | Manager |
| alice@example.com | Employee |
| bob@example.com | Employee |

## Tests

```
dotnet test backend/ExpenseTracker.Api.Tests
cd frontend && npm test
```

## Configuration

| Setting | Purpose |
|---|---|
| `ConnectionStrings__Default` | PostgreSQL connection string (required) |
| `Jwt__Key` | JWT signing key, at least 32 characters (required) |
| `Jwt__Issuer`, `Jwt__Audience`, `Jwt__ExpiryHours` | Token settings |
| `Database__MigrateOnStartup` | `true` applies migrations at startup outside Development |

The demo seed never runs outside Development. In production, create the first team and manager directly in the database (passwords must be ASP.NET Core Identity hashes).

## Container

```
docker build -t expense-tracker -f Dockerfile .   # run from the code/ folder
```
The image serves the built SPA from the API on port 8080.
