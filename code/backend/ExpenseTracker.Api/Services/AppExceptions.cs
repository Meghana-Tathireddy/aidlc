namespace ExpenseTracker.Api.Services;

public class AppException(string message, int status) : Exception(message)
{
    public int Status { get; } = status;
}

public class ValidationFailedException(IDictionary<string, string[]> errors)
    : AppException("One or more validation errors occurred.", 400)
{
    public IDictionary<string, string[]> Errors { get; } = errors;
}

public class NotFoundException(string message = "Resource not found.") : AppException(message, 404);

public class ForbiddenException(string message = "You are not allowed to perform this action.") : AppException(message, 403);

public class ConflictException(string message) : AppException(message, 409);

public class UnauthorizedAppException(string message = "Invalid email or password.") : AppException(message, 401);
