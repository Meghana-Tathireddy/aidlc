namespace ExpenseTracker.Api.Models;

public enum UserRole
{
    Employee,
    Manager
}

public enum ExpenseCategory
{
    Travel,
    Meals,
    Accommodation,
    OfficeSupplies,
    Software,
    Training,
    Other
}

public enum ExpenseStatus
{
    Pending,
    Approved,
    Rejected
}
