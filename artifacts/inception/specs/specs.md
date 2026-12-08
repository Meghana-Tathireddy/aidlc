# Specification: Team Expense Tracker

Workflow type: Simple | Version: 1

## 1. Overview
Expense tracker for small teams. Employees submit expenses; managers approve/reject with a comment; employees view status and monthly per-category totals.

## 2. Tech Stack
- Backend: .NET 8 ASP.NET Core Web API
- Frontend: React (Vite + TypeScript)
- Database: PostgreSQL

## 3. Users and Roles
- **Employee**: submits expenses, views own expenses and totals.
- **Manager**: an Employee who also manages a team; reviews pending expenses of team members.
- Authentication: email/password, JWT. Users, roles and team membership are seeded / edited directly in data (no admin UI).
- A user belongs to one team; a team has one or more managers. Managers cannot decide their own expenses.

## 4. Functional Requirements
### FR1 Submit expense
Fields: amount (> 0, 2 decimals), currency (ISO 4217 code), category (fixed list), date (not in future), description (required, max 500 chars). Created with status `Pending`.

### FR2 Categories
Fixed predefined list: Travel, Meals, Accommodation, Office Supplies, Software, Training, Other.

### FR3 Manager review
- Manager sees pending expenses of their team members only.
- Approve or reject each expense with a comment (comment required on reject, optional on approve).
- Decision records manager, timestamp and comment.

### FR4 Post-decision rules
- Approved/Rejected expenses cannot be edited or deleted.
- Rejected expenses can be resubmitted as a new expense (UI offers "Resubmit" that pre-fills the form; the original stays as history).
- Pending expenses may be edited or deleted by their owner.

### FR5 Employee view
- List of all own expenses with status (Pending/Approved/Rejected) and manager comment.
- Monthly total per category for a selected month, shown separately per currency (no conversion). Only Approved vs. all: totals include Approved expenses by default, with Pending shown as a separate figure.

## 5. Non-Functional Requirements
- Passwords hashed (ASP.NET Core Identity hasher); JWT with expiry; HTTPS in deployment.
- Authorization enforced server-side (employees see only own data; managers only their team's pending items).
- Input validation on API and client; consistent error responses (ProblemDetails).
- Money stored as decimal(18,2); dates as UTC/date-only.
- Responsive, polished UI with loading, empty and error states.
- Small-team scale (tens of users); no special performance requirements.

## 6. API Outline
- `POST /api/auth/login`
- `GET /api/categories`
- `POST /api/expenses`, `GET /api/expenses` (own), `PUT/DELETE /api/expenses/{id}` (pending only)
- `GET /api/expenses/summary?month=YYYY-MM` (per category, per currency)
- `GET /api/team/expenses/pending` (manager)
- `POST /api/expenses/{id}/approve`, `POST /api/expenses/{id}/reject` (manager; body: comment)

## 7. Data Model
- Team(Id, Name)
- User(Id, Email, PasswordHash, FullName, Role, TeamId)
- Expense(Id, UserId, Amount, Currency, Category, ExpenseDate, Description, Status, DecidedByUserId, DecidedAt, DecisionComment, ResubmittedFromId, CreatedAt)

## 8. Out of Scope
Currency conversion, SSO, admin UI, receipt attachments, notifications, multi-level approval, custom categories.
