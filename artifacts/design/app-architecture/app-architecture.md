# Application Architecture — Team Expense Tracker

## Decisions (from approved plan)
- Backend: single ASP.NET Core 8 project, layered folders (Controllers, Services, Data, Models).
- Data: EF Core + Npgsql with migrations.
- Frontend: React + Vite + TypeScript, React Router, TanStack Query, small API client.
- Seed: EF Core seed on startup in Development only, demo users with a documented password.

## Structure
```
code/
  backend/ExpenseTracker.Api/ (Controllers, Services, Data, Models, Middleware)
  frontend/ (src/api, src/auth, src/pages, src/components, src/hooks)
```

## Components
Backend: Auth/Categories/Expenses/TeamExpenses controllers; AuthService, ExpenseService, ReviewService, SummaryService, CurrentUserAccessor; AppDbContext, DbSeeder; error middleware.
Frontend: ApiClient, AuthProvider, ProtectedRoute, LoginPage, MyExpensesPage, ExpenseForm, SummaryPanel, ReviewPage, shared UI.
Details: components.md, component-methods.md, services.md, component-dependency.md.

## Cross-cutting
- JWT bearer auth; role claim Manager/Employee; server-side ownership and team checks.
- ProblemDetails error format; DTO validation on API and client.
- decimal(18,2) money; date-only ExpenseDate; UTC timestamps.

## Flow
```
React SPA --JWT/JSON--> Controllers --> Services --> EF Core --> PostgreSQL
```
