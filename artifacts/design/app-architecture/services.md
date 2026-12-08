# Services

| Service | Responsibilities | Collaborators |
|---|---|---|
| AuthService | Verify password with ASP.NET Core Identity PasswordHasher; issue JWT with id, role, team claims and expiry | AppDbContext |
| ExpenseService | Owner-scoped expense lifecycle; enforces pending-only edit/delete; sets ResubmittedFromId | AppDbContext, CurrentUserAccessor |
| ReviewService | Team-scoped pending queries; decision transaction (status, decidedBy, decidedAt, comment); blocks self-decision and non-pending decisions | AppDbContext |
| SummaryService | Group by category and currency for a month; separate approved and pending totals | AppDbContext |

## Orchestration
- Controllers are thin: bind and validate DTOs, call one service method, map result to HTTP.
- Services own authorization checks (ownership, team membership); role gating via `[Authorize(Roles="Manager")]` on manager endpoints.
- Each service call is one unit of work (single `SaveChangesAsync`).
- Errors are thrown as domain exceptions (NotFound, Forbidden, Conflict, Validation) and mapped to ProblemDetails by middleware.
