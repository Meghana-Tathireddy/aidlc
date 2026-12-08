# Component Methods

Business rules are detailed in Functional Design.

## Backend
**AuthService**
- `Task<LoginResponse> LoginAsync(LoginRequest)` — validate credentials, return JWT + user info.

**ExpenseService**
- `Task<ExpenseDto> CreateAsync(Guid userId, ExpenseInput, Guid? resubmittedFromId)`
- `Task<IReadOnlyList<ExpenseDto>> ListOwnAsync(Guid userId)`
- `Task<ExpenseDto> UpdateAsync(Guid userId, Guid id, ExpenseInput)` — pending only
- `Task DeleteAsync(Guid userId, Guid id)` — pending only

**ReviewService**
- `Task<IReadOnlyList<ExpenseDto>> ListTeamPendingAsync(Guid managerId)`
- `Task<ExpenseDto> ApproveAsync(Guid managerId, Guid id, string? comment)`
- `Task<ExpenseDto> RejectAsync(Guid managerId, Guid id, string comment)`

**SummaryService**
- `Task<SummaryDto> GetMonthlyAsync(Guid userId, int year, int month)` — rows: category, currency, approvedTotal, pendingTotal.

**Endpoints** (see specs section 6)
- POST /api/auth/login; GET /api/categories; POST/GET /api/expenses; PUT/DELETE /api/expenses/{id}; GET /api/expenses/summary?month=; GET /api/team/expenses/pending; POST /api/expenses/{id}/approve|reject.

## Frontend
- `api.login(email, password)`, `api.getCategories()`, `api.listExpenses()`, `api.createExpense(input)`, `api.updateExpense(id, input)`, `api.deleteExpense(id)`, `api.getSummary(month)`, `api.listPending()`, `api.approve(id, comment?)`, `api.reject(id, comment)`.
- Hooks: `useAuth(): { user, login, logout }`, query/mutation hooks wrapping the above with cache invalidation.
