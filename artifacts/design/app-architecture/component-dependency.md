# Component Dependencies

## Matrix (row depends on column)
| | AppDbContext | AuthService | ExpenseService | ReviewService | SummaryService |
|---|---|---|---|---|---|
| AuthController | | X | | | |
| ExpensesController | | | X | | X |
| TeamExpensesController | | | | X | |
| AuthService | X | | | | |
| ExpenseService | X | | | | |
| ReviewService | X | | | | |
| SummaryService | X | | | | |

Frontend pages depend on query hooks -> ApiClient -> HTTP API. ProtectedRoute depends on AuthProvider.

## Communication
- SPA to API: JSON over HTTPS, `Authorization: Bearer <jwt>`. In dev, Vite proxy forwards `/api` to the API.
- API to DB: EF Core/Npgsql.
- No service-to-service calls; services are independent and share only the DbContext.

## Data flow
```
Browser (React) --HTTP/JSON--> Controller --> Service --> AppDbContext --> PostgreSQL
```
