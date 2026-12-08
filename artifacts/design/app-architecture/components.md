# Components — Team Expense Tracker

Single deployable unit: ASP.NET Core API (layered folders, single project), React SPA, PostgreSQL.

## Backend (.NET 8)
| Component | Layer | Responsibility |
|---|---|---|
| AuthController | Controllers | Login endpoint; returns JWT |
| CategoriesController | Controllers | Returns fixed category list |
| ExpensesController | Controllers | Employee CRUD on own expenses, summary |
| TeamExpensesController | Controllers | Manager pending list, approve, reject |
| AuthService | Services | Credential check, JWT issuing |
| ExpenseService | Services | Create/update/delete/list own expenses, resubmission link |
| ReviewService | Services | Team pending list, approve/reject rules |
| SummaryService | Services | Monthly totals per category per currency |
| CurrentUserAccessor | Services | Exposes user id/role/team from JWT claims |
| AppDbContext | Data | EF Core (Npgsql) context, mappings, migrations |
| DbSeeder | Data | Development-only seed of teams and demo users |
| Models/DTOs | Models | Entities (Team, User, Expense), enums (Role, ExpenseStatus, Category), request/response DTOs, validators |
| ErrorHandling middleware | Cross-cutting | ProblemDetails responses |

## Frontend (React + Vite + TS)
| Component | Responsibility |
|---|---|
| ApiClient | Fetch/axios wrapper, attaches JWT, handles 401 |
| AuthProvider / useAuth | Token storage, current user, role |
| Router + ProtectedRoute | React Router, role-guarded routes |
| LoginPage | Sign-in form |
| MyExpensesPage | List with status/comment, edit/delete pending, Resubmit |
| ExpenseForm | Create/edit/resubmit form with validation |
| SummaryPanel | Month picker, per-category/currency totals |
| ReviewPage (manager) | Pending team expenses, approve/reject dialog with comment |
| Shared UI | StatusBadge, EmptyState, Spinner, ErrorBanner, AppLayout |
| Query hooks (TanStack Query) | useExpenses, useSummary, usePending, mutations |
