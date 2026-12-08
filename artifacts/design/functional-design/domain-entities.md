# Domain Entities

## Team
| Field | Type | Rules |
|---|---|---|
| Id | Guid | PK |
| Name | string(100) | required, unique |

## User
| Field | Type | Rules |
|---|---|---|
| Id | Guid | PK |
| Email | string(256) | required, unique, case-insensitive |
| PasswordHash | string | ASP.NET Core Identity hasher output |
| FullName | string(100) | required |
| Role | enum Employee/Manager | required |
| TeamId | Guid | FK Team, required |

## Expense
| Field | Type | Rules |
|---|---|---|
| Id | Guid | PK |
| UserId | Guid | FK User (owner) |
| Amount | decimal(18,2) | > 0 |
| Currency | string(3) | uppercase, in supported list |
| Category | enum | Travel, Meals, Accommodation, OfficeSupplies, Software, Training, Other |
| ExpenseDate | date | not in the future |
| Description | string(500) | required |
| Status | enum Pending/Approved/Rejected | default Pending |
| DecidedByUserId | Guid? | FK User, set on decision |
| DecidedAt | DateTime? (UTC) | set on decision |
| DecisionComment | string(1000)? | required on reject |
| ResubmittedFromId | Guid? | FK Expense (a Rejected one) |
| CreatedAt | DateTime (UTC) | set on create |

## Value objects
- **SupportedCurrencies**: USD, EUR, GBP, INR, JPY, CAD, AUD, CHF, CNY, SEK, NZD, SGD (built-in list).
- **MonthlySummaryRow**: Category, Currency, ApprovedTotal, PendingTotal.

## Relationships
Team 1-* User; User 1-* Expense (owner); User 1-* Expense (decider); Expense 0..1 -> Expense (resubmitted from).
