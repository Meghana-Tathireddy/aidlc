# Functional Design Plan — Team Expense Tracker (single unit)

Scope: business logic, domain entities, business rules and frontend components for the whole app, based on specs.md and the approved architecture.

## Steps
- [ ] 1. Analyze unit context (specs.md, app-architecture.md)
- [ ] 2. Answer the clarifying questions below
- [ ] 3. Generate business-logic-model.md
- [ ] 4. Generate business-rules.md
- [ ] 5. Generate domain-entities.md
- [ ] 6. Generate frontend-components.md
- [ ] 7. Log completion

## Clarifying Questions

## Question 1
Which expense statuses should exist and how may they change?

A) Pending -> Approved or Rejected only (final); resubmission creates a new Pending expense

B) Same as A, plus a "Withdrawn" status when the owner deletes a pending expense

C) Other (please describe after [Answer]: tag below)

[Answer]: A) Pending -> Approved or Rejected only (final); resubmission creates a new Pending expense

## Question 2
How should the monthly summary treat the selected month?

A) Group by the expense date (ExpenseDate) within that calendar month

B) Group by the decision date (DecidedAt) for approved expenses

C) Other (please describe after [Answer]: tag below)

[Answer]: A) Group by the expense date (ExpenseDate) within that calendar month

## Question 3
What should happen if two managers act on the same expense at once?

A) First decision wins; the second gets a 409 Conflict error

B) Last decision wins (overwrite)

C) Other (please describe after [Answer]: tag below)

[Answer]: B) Last decision wins (overwrite)

## Question 4
Which currency codes are accepted?

A) Any valid ISO 4217 code from a built-in list of common currencies (e.g. USD, EUR, GBP, INR, JPY, CAD, AUD, CHF)

B) Any 3-letter uppercase code without checking a list

C) Other (please describe after [Answer]: tag below)

[Answer]: A) Any valid ISO 4217 code from a built-in list of common currencies (e.g. USD, EUR, GBP, INR, JPY, CAD, AUD, CHF)

## Question 5
Which styling approach should the React frontend use?

A) Tailwind CSS with a small set of reusable components

B) MUI (Material UI) component library

C) Plain CSS modules with a custom design system

D) Other (please describe after [Answer]: tag below)

[Answer]: A) Tailwind CSS with a small set of reusable components
