using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using PlantThumb.Application.Common.Exceptions;

namespace PlantThumb.Api.Middleware;

public class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ProblemDetailsFactory problemDetailsFactory,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unhandled exception while processing {RequestPath}", context.Request.Path);
            await WriteProblemDetailsAsync(context, exception);
        }
    }

    private async Task WriteProblemDetailsAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title, type) = exception switch
        {
            ValidationException => (StatusCodes.Status400BadRequest, "Validation failed", "https://httpstatuses.com/400"),
            EntityNotFoundException => (StatusCodes.Status404NotFound, "Resource not found", "https://httpstatuses.com/404"),
            _ => (StatusCodes.Status500InternalServerError, "Server error", "https://httpstatuses.com/500")
        };

        var problemDetails = problemDetailsFactory.CreateProblemDetails(
            context,
            statusCode,
            title,
            type: type,
            detail: exception.Message,
            instance: context.Request.Path);

        if (exception is ValidationException validationException)
        {
            problemDetails.Extensions["errors"] = validationException.Errors
                .GroupBy(x => x.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(x => x.ErrorMessage).Distinct().ToArray());
        }

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        await JsonSerializer.SerializeAsync(context.Response.Body, problemDetails, cancellationToken: context.RequestAborted);
    }
}
