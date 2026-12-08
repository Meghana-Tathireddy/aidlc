# Code Generation Plan — Team Expense Tracker (single unit)

Workflow: Simple | Version: 1 | Greenfield | Code root: `code/`
Inputs: specs.md, app-architecture.md, domain-entities.md, business-rules.md, business-logic-model.md, frontend-components.md, deployment-architecture.md.
No user-stories file exists (stage skipped), so the map uses the spec's functional requirement headings.

## Unit context
- One deployable: ASP.NET Core 8 API (also serves the built SPA from wwwroot), React/Vite/TS frontend, PostgreSQL via EF Core + Npgsql.
- Entities owned: Team, User, Expense. No other units or external dependencies.
- API contract (frontend calls these exact paths): `POST /api/auth/login`, `GET /api/categories`, `GET|POST /api/expenses`, `PUT|DELETE /api/expenses/{id}`, `GET /api/expenses/summary?month=YYYY-MM`, `GET /api/team/expenses/pending`, `POST /api/expenses/{id}/approve|reject`, plus `GET /api/currencies` (supported currency list for the form dropdown) and `/health`.

## Steps
- [ ] **Step 1 — Foundation (backend)**: solution/csproj, models and enums, supported currencies, DbContext, initial migration + snapshot, Development seeder, appsettings, Program.cs wiring (JWT, EF, ProblemDetails middleware, static files, health).
- [ ] **Step 2 — Business logic and API (backend)**: AuthService, CurrentUserAccessor, ExpenseService, ReviewService, SummaryService, controllers, DTOs/validation, xUnit tests for services.
- [ ] **Step 3 — Frontend**: Vite/TS/Tailwind project, API client, auth, shared UI kit, pages and components per frontend-components.md, validation lib + Vitest tests, visual polish (baseline: type scale, color system, all states, data-testid).
- [ ] **Step 4 — Documentation and deployment**: Dockerfile, .dockerignore, .gitignore, README (run, seed users, config), unit summary doc.

## File to User Story Map

Labels: FR1 = "FR1 Submit expense"; FR2 = "FR2 Categories"; FR3 = "FR3 Manager review"; FR4 = "FR4 Post-decision rules"; FR5 = "FR5 Employee view". Written in full below.

| File path | User stories |
|-----------|--------------|
| code/backend/ExpenseTracker.Api/ExpenseTracker.Api.csproj | FR1 Submit expense; FR3 Manager review; FR5 Employee view |
| code/backend/ExpenseTracker.Api/Program.cs | FR1 Submit expense; FR3 Manager review; FR5 Employee view |
| code/backend/ExpenseTracker.Api/appsettings.json | FR1 Submit expense |
| code/backend/ExpenseTracker.Api/appsettings.Development.json | FR1 Submit expense |
| code/backend/ExpenseTracker.Api/Models/Enums.cs | FR2 Categories; FR4 Post-decision rules |
| code/backend/ExpenseTracker.Api/Models/Team.cs | FR3 Manager review |
| code/backend/ExpenseTracker.Api/Models/User.cs | FR3 Manager review |
| code/backend/ExpenseTracker.Api/Models/Expense.cs | FR1 Submit expense; FR4 Post-decision rules |
| code/backend/ExpenseTracker.Api/Models/SupportedCurrencies.cs | FR1 Submit expense |
| code/backend/ExpenseTracker.Api/Models/Dtos.cs | FR1 Submit expense; FR3 Manager review; FR5 Employee view |
| code/backend/ExpenseTracker.Api/Data/AppDbContext.cs | FR1 Submit expense; FR3 Manager review |
| code/backend/ExpenseTracker.Api/Data/DbSeeder.cs | FR3 Manager review |
| code/backend/ExpenseTracker.Api/Data/Migrations/20240101000000_InitialCreate.cs | FR1 Submit expense; FR3 Manager review |
| code/backend/ExpenseTracker.Api/Data/Migrations/AppDbContextModelSnapshot.cs | FR1 Submit expense; FR3 Manager review |
| code/backend/ExpenseTracker.Api/Middleware/ErrorHandlingMiddleware.cs | FR1 Submit expense; FR4 Post-decision rules |
| code/backend/ExpenseTracker.Api/Services/AppExceptions.cs | FR4 Post-decision rules |
| code/backend/ExpenseTracker.Api/Services/CurrentUserAccessor.cs | FR3 Manager review; FR5 Employee view |
| code/backend/ExpenseTracker.Api/Services/AuthService.cs | FR3 Manager review; FR5 Employee view |
| code/backend/ExpenseTracker.Api/Services/ExpenseService.cs | FR1 Submit expense; FR4 Post-decision rules; FR5 Employee view |
| code/backend/ExpenseTracker.Api/Services/ReviewService.cs | FR3 Manager review |
| code/backend/ExpenseTracker.Api/Services/SummaryService.cs | FR5 Employee view |
| code/backend/ExpenseTracker.Api/Controllers/AuthController.cs | FR3 Manager review; FR5 Employee view |
| code/backend/ExpenseTracker.Api/Controllers/CategoriesController.cs | FR2 Categories |
| code/backend/ExpenseTracker.Api/Controllers/ExpensesController.cs | FR1 Submit expense; FR4 Post-decision rules; FR5 Employee view |
| code/backend/ExpenseTracker.Api/Controllers/TeamExpensesController.cs | FR3 Manager review |
| code/backend/ExpenseTracker.Api.Tests/ExpenseTracker.Api.Tests.csproj | FR1 Submit expense; FR3 Manager review; FR5 Employee view |
| code/backend/ExpenseTracker.Api.Tests/TestDb.cs | FR1 Submit expense; FR3 Manager review; FR5 Employee view |
| code/backend/ExpenseTracker.Api.Tests/ExpenseServiceTests.cs | FR1 Submit expense; FR4 Post-decision rules |
| code/backend/ExpenseTracker.Api.Tests/ReviewServiceTests.cs | FR3 Manager review |
| code/backend/ExpenseTracker.Api.Tests/SummaryServiceTests.cs | FR5 Employee view |
| code/frontend/package.json | FR1 Submit expense; FR3 Manager review; FR5 Employee view |
| code/frontend/vite.config.ts | FR1 Submit expense; FR3 Manager review; FR5 Employee view |
| code/frontend/tsconfig.json | FR1 Submit expense |
| code/frontend/tsconfig.node.json | FR1 Submit expense |
| code/frontend/tailwind.config.js | FR5 Employee view |
| code/frontend/postcss.config.js | FR5 Employee view |
| code/frontend/index.html | FR5 Employee view |
| code/frontend/src/vite-env.d.ts | FR1 Submit expense |
| code/frontend/src/main.tsx | FR5 Employee view |
| code/frontend/src/App.tsx | FR3 Manager review; FR5 Employee view |
| code/frontend/src/index.css | FR5 Employee view |
| code/frontend/src/api/types.ts | FR1 Submit expense; FR3 Manager review; FR5 Employee view |
| code/frontend/src/api/client.ts | FR1 Submit expense; FR3 Manager review; FR5 Employee view |
| code/frontend/src/auth/AuthProvider.tsx | FR3 Manager review; FR5 Employee view |
| code/frontend/src/auth/ProtectedRoute.tsx | FR3 Manager review; FR5 Employee view |
| code/frontend/src/lib/validation.ts | FR1 Submit expense; FR3 Manager review |
| code/frontend/src/lib/validation.test.ts | FR1 Submit expense; FR3 Manager review |
| code/frontend/src/lib/format.ts | FR5 Employee view |
| code/frontend/src/components/ui.tsx | FR5 Employee view |
| code/frontend/src/components/AppShell.tsx | FR3 Manager review; FR5 Employee view |
| code/frontend/src/components/StatusBadge.tsx | FR5 Employee view |
| code/frontend/src/components/ExpenseForm.tsx | FR1 Submit expense; FR4 Post-decision rules |
| code/frontend/src/components/ExpenseList.tsx | FR4 Post-decision rules; FR5 Employee view |
| code/frontend/src/components/SummaryPanel.tsx | FR5 Employee view |
| code/frontend/src/components/PendingExpenseCard.tsx | FR3 Manager review |
| code/frontend/src/components/DecisionDialog.tsx | FR3 Manager review |
| code/frontend/src/pages/LoginPage.tsx | FR3 Manager review; FR5 Employee view |
| code/frontend/src/pages/MyExpensesPage.tsx | FR1 Submit expense; FR4 Post-decision rules; FR5 Employee view |
| code/frontend/src/pages/ReviewPage.tsx | FR3 Manager review |
| code/Dockerfile | FR5 Employee view |
| code/.dockerignore | FR5 Employee view |
| code/.gitignore | FR1 Submit expense |
| code/README.md | FR1 Submit expense; FR3 Manager review; FR5 Employee view |
