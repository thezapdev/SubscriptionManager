using System;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SubscriptionManager.Application.Exceptions;
using SubscriptionManager.Domain.Exceptions;

namespace SubscriptionManager.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            if (context.Response.HasStarted)
            {
                throw;
            }

            _logger.LogError(
                ex,
                "An unexpected error occurred while processing your request.");

            await HandleExceptionAsync(context, ex);
        }
    }

    public static async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        var problemDetails = MapExceptionToProblemDetails(exception);

        context.Response.Clear();

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = problemDetails.Status
            ?? (int)HttpStatusCode.InternalServerError;

        var json = JsonSerializer.Serialize(problemDetails);

        await context.Response.WriteAsync(json);
    }

    private static ProblemDetails MapExceptionToProblemDetails(
        Exception exception)
    {
        return exception switch
        {
            NotFoundException ex => new ProblemDetails()
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Not found",
                Detail = ex.Message,
                Extensions =
                {
                    ["code"] = "RESOURCE_NOT_FOUND"
                }
            },
            ConflictException ex => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Conflict",
                Detail = ex.Message,
                Extensions =
                {
                ["code"] = "RESOURCE_CONFLICT"
            }

            },
           UnauthorizedException ex => new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Unauthorized",
                Detail = ex.Message,
                Extensions =
                {
                    ["code"] = "UNAUTHORIZED"
                }
            },
            UnauthorizedAccessException => new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Unauthorized",
                Detail = "The supplied credentials are invalid.",
                Extensions =
                {
                    ["code"] = "UNAUTHORIZED"
                }
            },
            ForbiddenException ex => new ProblemDetails()
            {
                Status = StatusCodes.Status403Forbidden,
                Title = "Forbidden",
                Detail = ex.Message,
                Extensions =
                {
                    ["code"] = "FORBIDDEN"
                }
            },
            FluentValidation.ValidationException ex => new ValidationProblemDetails(
                ex.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                    ))
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation Error",
                Detail = "One or more validation errors occurred.",
                Extensions =
                {
                    ["code"] = "VALIDATION_ERROR"
                }
            },
            InvalidSubscriptionStateException ex => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Subscription state conflict",
                Detail = ex.Message,
                Extensions =
                {
                    ["code"] = "INVALID_SUBSCRIPTION_STATE"
                }
            },

            DomainException ex => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Domain validation error",
                Detail = ex.Message,
                Extensions =
                {
                    ["code"] = "DOMAIN_ERROR"
                }
            },

            _ => new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Internal server error",
                Detail = "An unexpected error occurred. Please try again later.",
                Extensions =
                {
                    ["code"] = "INTERNAL_SERVER_ERROR"
                }
            }
        };
    }
}

public class UnauthorizedException : Exception
{
    public  UnauthorizedException(string message) : base(message)
    {
    }
}

public class ForbiddenException : Exception
{
    public  ForbiddenException(string message) : base(message)
    {
    }
}
