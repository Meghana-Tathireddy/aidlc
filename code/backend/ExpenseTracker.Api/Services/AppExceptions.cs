namespace ExpenseTracker.Api.Services;

public class NotFoundException(string message = "Resource not found.") : Exception(message);

public class ForbiddenException(string message = "You are not allowed to perform this action.") : Exception(message);

public class ConflictException(string message) : Exception(message);

public class UnauthorizedAppException(string message = "Invalid email or password.") : Exception(message);

public class ValidationFailedException(IDictionary<string, string[]> errors) : Exception("One or more validation errors occurred.")
{
    public IDictionary<string, string[]> Errors { get; } = errors;

    public ValidationFailedException(string field, string message)
        : this(new Dictionary<string, string[]> { [field] = new[] { message } }) { }
}
