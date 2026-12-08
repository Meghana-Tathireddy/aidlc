# Business Logic Model

## Login
1. Find user by email (case-insensitive). Verify password hash. Fail -> 401 (generic message).
2. Issue JWT with claims: sub (UserId), email, name, role, teamId; expiry (e.g. 8h).

## Submit expense
1. Validate BR1-BR5. 2. Create Expense(UserId=caller, Status=Pending, CreatedAt=now). 3. Return 201 with DTO.
- Resubmit: optional ResubmittedFromId; verify source is caller's Rejected expense (BR10).

## List own expenses
Return caller's expenses ordered by ExpenseDate desc, CreatedAt desc, with Status, decider name, DecisionComment, ResubmittedFromId. Optional status filter.

## Edit / delete
1. Load by Id and UserId (else 404). 2. If Status != Pending -> 409. 3. Validate and update, or remove.

## Pending team expenses (Manager)
Expenses where Status=Pending, owner.TeamId = manager.TeamId, owner != manager; include owner name; oldest first.
(Own-expense exclusion also enforced on decision.)

## Decide (approve / reject)
1. Caller must be Manager (403). 2. Load expense; not found or different team -> 404. 3. Owner == caller -> 403. 4. Reject needs comment (400). 5. Set Status, DecidedByUserId, DecidedAt=now UTC, DecisionComment; save (last write wins). 6. Return updated DTO.

## Monthly summary
1. Parse month (default current). 2. Take caller's expenses with ExpenseDate in [first, next first). 3. Group by Category, Currency; sum Approved and Pending separately. 4. Return rows sorted by Currency then Category.

## Categories
Return fixed list (and supported currencies) for form dropdowns.

## Frontend flows
- Unauthenticated -> LoginPage; after login route by role (Manager gets Review link).
- My Expenses: list + SummaryPanel (month picker) + New Expense form; Pending rows show Edit/Delete; Rejected rows show Resubmit (pre-fills form).
- Review: pending cards with Approve/Reject; reject opens comment dialog; list refreshes after decision.
