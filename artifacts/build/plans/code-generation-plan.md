# Code Generation Plan — Team Expense Tracker (single unit)

Workflow: Simple | Version: 1 | Greenfield | Code root: `code/`
Inputs: specs.md, app-architecture.md, domain-entities.md, business-rules.md, business-logic-model.md, frontend-components.md, deployment-architecture.md.
No user-stories file exists (stage skipped), so the map uses the spec's functional requirement headings.

## Unit context
- One deployable: ASP.NET Core 8 API (also serves the built SPA from wwwroot), React/Vite/TS frontend, PostgreSQL via EF Core + Npgsql.
- Entities owned: Team, User, Expense. No other units or external dependencies.
- API contract (frontend calls these exact paths): `POST /api/auth/login`, `GET /api/categories`, `GET|POST /api/expenses`, `PUT|DELETE /api/expenses/{id}`, `GET /api/expenses/summary?month=YYYY-MM`, `GET /api/team/expenses/pending`, `POST /api/expenses/{id}/approve|reject`, plus `GET /api/currencies` and `/health`.

## Steps
- [x] **Step 1 — Foundation (backend)**: solution/csproj, models and enums, supported currencies, DbContext, initial migration + snapshot, Development seeder, appsettings, Program.cs wiring.
- [x] **Step 2 — Business logic and API (backend)**: AuthService, CurrentUserAccessor, ExpenseService, ReviewService, SummaryService, controllers, DTOs/validation, xUnit tests for services.
- [x] **Step 3 — Frontend**: Vite/TS/Tailwind project, API client, auth, shared UI kit, pages and components, validation lib + Vitest tests.
- [x] **Step 4 — Documentation and deployment**: Dockerfile, .dockerignore, .gitignore, README, unit summary doc.

## File to User Story Map

The 61-file map is unchanged from the approved plan: backend API (Models, Data, Middleware, Services, Controllers, Program.cs, appsettings), backend tests, frontend (config, api, auth, lib, components, pages) and root files (Dockerfile, .dockerignore, .gitignore, README.md), each tagged to FR1–FR5. See the approved `file-story-map.md`.
