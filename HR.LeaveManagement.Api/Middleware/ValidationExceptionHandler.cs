using HR.LeaveManagement.Application.Contracts.Logging;
using HR.LeaveManagement.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace HR.LeaveManagement.Api.Middleware;

public class ValidationExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        ProblemDetails problem;

        switch (exception)
        {
            case BadRequestException e:
                problem = new ValidationProblemDetails()
                {
                    Errors = e.Errors,
                    Status = StatusCodes.Status400BadRequest,
                    Title = e.Message
                };
                break;
            case NotFoundException e:
                problem = new ProblemDetails()
                {
                    Title = "Not Found",
                    Status = StatusCodes.Status404NotFound,
                    Detail = e.Message
                };
                break;
            default:
                problem = new ProblemDetails()
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Server Error",
                    Detail = "An unexpected error occurred."
                };
                break;
        }

        httpContext.Response.StatusCode = problem.Status.Value;

        await httpContext.Response.WriteAsJsonAsync(problem, problem.GetType(), ct);

        return true;
    }
}
