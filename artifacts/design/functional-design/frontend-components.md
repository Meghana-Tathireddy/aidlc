# Frontend Components

Styling: Tailwind CSS with a small set of reusable components (Button, Card, Badge, Input, Select, Modal, Spinner, EmptyState, ErrorBanner). Indigo accent, neutral slate scale, semantic green/amber/red for Approved/Pending/Rejected; type scale, generous spacing, hover/focus/disabled states, responsive layout, lucide-react icons.

## Hierarchy
```
App
 AuthProvider
  Router
   LoginPage
   ProtectedRoute
    AppShell (nav, user menu)
     MyExpensesPage
       SummaryPanel (month picker, per-currency tables)
       ExpenseList -> ExpenseRow (StatusBadge, actions)
       ExpenseForm (in Modal: create / edit / resubmit)
     ReviewPage (Manager only)
       PendingExpenseCard -> DecisionDialog
```

## State and props
| Component | State / Props | Interactions |
|---|---|---|
| AuthProvider | token, user; login(), logout() | token in localStorage; 401 -> logout |
| LoginPage | email, password, error | submit -> POST /api/auth/login |
| ExpenseForm | props: initial?, mode (create/edit/resubmit), onSaved | validates, submits |
| ExpenseList | props: expenses, onEdit, onDelete, onResubmit | confirm delete |
| SummaryPanel | month (YYYY-MM) | refetch on change |
| ReviewPage | TanStack Query pending list | approve/reject |
| DecisionDialog | props: expense, action; comment | reject requires comment |

## Form validation (client, mirrors BR1-BR6)
Amount > 0 with up to 2 decimals; currency from list; category from list; date not in future; description 1-500; reject comment required.

## API integration
- Login: POST /api/auth/login
- Dropdowns: GET /api/categories
- ExpenseList/Form: GET/POST /api/expenses, PUT/DELETE /api/expenses/{id}
- SummaryPanel: GET /api/expenses/summary?month=
- ReviewPage: GET /api/team/expenses/pending, POST /api/expenses/{id}/approve and /reject

## States
Every page has loading (spinner/skeleton), empty (illustration + copy, e.g. "No expenses yet"), and error (ErrorBanner with retry) states; server ProblemDetails field errors map to form fields. Dev server proxies /api to the backend.
