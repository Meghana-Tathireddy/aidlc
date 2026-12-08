# Integration Test Instructions

## Purpose
Unit tests mock the boundaries where real bugs live (EF relationships, routing, frontend-to-backend paths). These steps exercise the real running application end to end.

## Setup
```bash
# PostgreSQL
docker run -d --name et-pg -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=expensetracker -p 5432:5432 postgres:16
# API (Development applies migrations and seeds demo data)
export ASPNETCORE_ENVIRONMENT=Development
export ConnectionStrings__Default="Host=localhost;Port=5432;Database=expensetracker;Username=postgres;Password=postgres"
export Jwt__Key="dev-only-signing-key-at-least-32-characters-long"
cd code/backend/ExpenseTracker.Api && dotnet run &
curl --retry 20 --retry-connrefused --retry-delay 2 http://localhost:5080/health
```
Demo users (password `Password123!`): `manager@example.com` (Manager), `alice@example.com` and `bob@example.com` (Employees).

## Scenarios (run in this order; login first, not health)

1. **Login (primary flow)** — `POST /api/auth/login` with `alice@example.com`. Expect 200 and a JWT. Wrong password returns 401. This is the first query to touch the User/Team model.
2. **Write: submit expense** — as Alice, `POST /api/expenses` with amount, currency, category, date, description. Expect 201 and status `Pending`. Invalid amount or unsupported currency returns 400.
3. **Read: my expenses** — `GET /api/expenses`. The new expense appears with status `Pending`.
4. **Edit and delete a pending expense** — `PUT` then `DELETE /api/expenses/{id}`. Expect success for the owner, 404 or 403 for another employee.
5. **Read: team review list** — log in as the manager, `GET` the review list. Pending expenses of the manager's team appear. An employee calling it gets 403.
6. **Write: decision** — manager rejects with an empty comment, expecting 400. Reject with a comment, expecting 200 and status `Rejected`. Approve another expense, expecting `Approved`.
7. **Final states** — Alice editing an Approved or Rejected expense returns 409 or 400. The manager cannot decide their own expense.
8. **Read: monthly summary** — `GET` the summary endpoint for the month. Totals are grouped per category and per currency, with separate Approved and Pending amounts.
9. **Reference data** — `GET /api/currencies` returns the supported list.
10. **Contract check** — for every path in `code/frontend/src/api/`, confirm it responds at the same literal path on the API (a 401 is fine, a 404 is a defect). Do this through the Vite proxy: `http://localhost:5173/api/...`.

## Whole-application smoke check
Start the API and `npm run dev` together. Open http://localhost:5173, log in as Alice, submit an expense, log out, log in as the manager, reject it, and log back in as Alice to see the status and comment.

## Cleanup
```bash
kill %1; docker rm -f et-pg
```
