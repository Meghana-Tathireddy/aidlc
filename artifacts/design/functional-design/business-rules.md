# Business Rules

## Validation
- BR1 Amount > 0, max 2 decimal places.
- BR2 Currency must be in the built-in supported ISO 4217 list (case-normalized to uppercase).
- BR3 Category must be one of the fixed list.
- BR4 ExpenseDate must not be after today (UTC).
- BR5 Description required, trimmed, 1-500 chars.
- BR6 Reject requires a non-empty comment (max 1000); approve comment optional.

## Status
- BR7 Statuses: Pending, Approved, Rejected. New expenses are Pending.
- BR8 Pending -> Approved or Rejected via manager decision. No other statuses (deleting a pending expense removes it).
- BR9 Approved/Rejected expenses cannot be edited or deleted by the owner (409 Conflict).
- BR10 Resubmit creates a NEW Pending expense with ResubmittedFromId set; only allowed for the owner's own Rejected expense. Original is unchanged.

## Authorization
- BR11 Employees can read/modify only their own expenses (others -> 404).
- BR12 Only Managers may list pending team expenses and decide; scope is users in the manager's own team, excluding the manager's own expenses.
- BR13 A manager cannot decide their own expense (403).
- BR14 Managers' own expenses are reviewed by no one in-app in v1 (stay Pending unless another manager of the team decides; another manager of the same team may decide them).

## Concurrency
- BR15 Last decision wins: a decision overwrites DecidedBy/At/Comment/Status, no concurrency token. The review list shows Pending only; an overwrite can occur only when two managers act on the same loaded item. Owner edit/delete remain blocked once any decision exists.

## Summary
- BR16 Month is grouped by ExpenseDate within the calendar month (YYYY-MM).
- BR17 Per category and per currency: ApprovedTotal sums Approved; PendingTotal sums Pending; Rejected excluded. No currency conversion.
- BR18 Summary covers only the caller's own expenses.

## Errors
- Validation failure -> 400 ProblemDetails with field errors; bad credentials -> 401; forbidden -> 403; missing/not-owned -> 404; state conflict -> 409.
