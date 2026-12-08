# Code Summary — expense-tracker unit

Greenfield, version 1. All source is under `code/`.

- `code/backend/ExpenseTracker.Api` — ASP.NET Core 8 API: models, EF Core context + initial migration, services (Auth, Expense, Review, Summary), controllers, error-handling middleware, Development seeder, SPA static hosting.
- `code/backend/ExpenseTracker.Api.Tests` — xUnit service tests on the EF InMemory provider.
- `code/frontend` — Vite + React + TS + Tailwind SPA: login, My Expenses (list, form, resubmit, monthly totals), Review (approve/reject dialog). Vitest tests for validation.
- `code/Dockerfile`, `.dockerignore`, `.gitignore`, `README.md`.

Contract check (read from code): frontend paths `/api/auth/login`, `/api/categories`, `/api/currencies`, `/api/expenses` (GET/POST/PUT/DELETE), `/api/expenses/summary`, `/api/team/expenses/pending`, `/api/expenses/{id}/approve|reject` all match registered controller routes. Dev proxy target (5080) matches `appsettings.Development.json`.

Not executed in Build: compile, tests and boot are run by Verify.
