using ExpenseTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Middleware;

/// <summary>Maps domain exceptions to consistent ProblemDetails responses.</summary>
public class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            ProblemDetails problem;
            switch (ex)
            {
                case ValidationFailedException v:
                    problem = new ValidationProblemDetails(v.Errors) { Status = 400, Title = "Validation failed" };
                    break;
                case UnauthorizedAppException u:
                    problem = new ProblemDetails { Status = 401, Title = "Unauthorized", Detail = u.Message };
                    break;
                case ForbiddenException f:
                    problem = new ProblemDetails { Status = 403, Title = "Forbidden", Detail = f.Message };
                    break;
                case NotFoundException n:
                    problem = new ProblemDetails { Status = 404, Title = "Not found", Detail = n.Message };
                    break;
                case ConflictException c:
                    problem = new ProblemDetails { Status = 409, Title = "Conflict", Detail = c.Message };
                    break;
                default:
                    logger.LogError(ex, "Unhandled exception");
                    problem = new ProblemDetails { Status = 500, Title = "Server error", Detail = "An unexpected error occurred." };
                    break;
            }

            context.Response.Clear();
            context.Response.StatusCode = problem.Status!.Value;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(problem, problem.GetType(), options: null, contentType: "application/problem+json");
        }
    }
}
