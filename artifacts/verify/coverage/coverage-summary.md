# Coverage Summary (Version 1)

## Backend (coverlet, Cobertura) — `coverage/backend/`
| Metric | Value |
|---|---|
| Line coverage | **38.3%** (219 / 572) |
| Branch coverage | **49.3%** (66 / 134) |

Well covered by unit tests:
- `ExpenseService`: all lines hit, 73% of branches in `Validate`.
- `ReviewService`: about 95% of lines and branches.
- `SummaryService`: 100%.
- Models and `AppDbContext`.

Not covered at all (0%):
- `Program.cs`
- `AuthService` (login and JWT)
- `CurrentUserAccessor.From`
- `ErrorHandlingMiddleware`
- All controllers
- `DbSeeder`
- The EF migration and model snapshot

## Frontend (Vitest, v8) — `coverage/frontend/`
| Metric | Value |
|---|---|
| Line coverage | **4.6%** (37 / 800) |
| Function coverage | 21.7% (5 / 23) |
| Branch coverage | 57.1% (24 / 42) |

Only `src/lib/validation.ts` is covered (100%). Every page, component, the API client and the auth provider are at 0%.

## Gaps
- Login and authentication are not covered by any executed test. These are the earliest code paths to touch the data model and JWT.
- There is no HTTP-level coverage: controllers, routing and the error middleware were never exercised.
- Frontend UI has no component tests.
- Coverage was reported as measured. No tests were added to raise it.
