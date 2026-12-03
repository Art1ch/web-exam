using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Shared.Middlewares;

public sealed class GlobalExceptionMiddleware
{
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly RequestDelegate _next;

    public GlobalExceptionMiddleware(
        ILogger<GlobalExceptionMiddleware> logger,
        RequestDelegate next
    )
    {
        _logger = logger;
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(exception, context);
        }
    }

    private async Task HandleExceptionAsync(Exception exception, HttpContext context)
    {
        int status;
        string errorTitle;
        string detail;

        switch (exception)
        {
            case ValidationException validationException:
                status = StatusCodes.Status400BadRequest;
                errorTitle = "Validation error";
                detail = string.Join(";", validationException.Errors.Select(x => x.ErrorMessage));
                break;

            default:
                status = StatusCodes.Status500InternalServerError;
                errorTitle = "Server error";
                detail = exception.Message;
                break;
        }

        var problemDetails = new ProblemDetails()
        {
            Status = status,
            Title = errorTitle,
            Detail = detail
        };

        _logger.LogInformation(exception.Message, detail);

        await context.Response.WriteAsJsonAsync(problemDetails);
    }
}
