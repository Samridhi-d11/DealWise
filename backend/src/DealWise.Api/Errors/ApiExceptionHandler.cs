using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;

namespace DealWise.Api.Errors;

internal sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken token)
    {
        if (exception is OperationCanceledException && context.RequestAborted.IsCancellationRequested)
        {
            return false;
        }

        if (exception is ValidationException validation)
        {
            var errors = validation.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(group => group.Key, group => group.Select(e => e.ErrorMessage).ToArray());
            await Results.ValidationProblem(errors).ExecuteAsync(context);
            return true;
        }

        var (status, title) = Describe(exception);
        var level = status < StatusCodes.Status500InternalServerError ? LogLevel.Information : LogLevel.Error;
        logger.Log(level, "Request {TraceId} failed with {ErrorType} ({StatusCode})",
            context.TraceIdentifier, exception.GetType().Name, status);
        await Results.Problem(statusCode: status, title: title).ExecuteAsync(context);
        return true;
    }

    private static (int Status, string Title) Describe(Exception exception) => exception switch
    {
        // The server rejects some requests before they reach a controller, such as an oversized body.
        BadHttpRequestException rejected => (rejected.StatusCode, "The request could not be accepted."),
        TimeoutException => (StatusCodes.Status504GatewayTimeout, "A dependency timed out."),
        HttpRequestException => (StatusCodes.Status502BadGateway, "An upstream request failed."),
        _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
    };
}
