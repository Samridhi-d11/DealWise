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
        Log(context.TraceIdentifier, exception, status);
        await Results.Problem(statusCode: status, title: title).ExecuteAsync(context);
        return true;
    }

    // Exception messages can hold a shopper's input, so the log gets the failing lines without the message.
    private void Log(string traceId, Exception exception, int status)
    {
        if (status < StatusCodes.Status500InternalServerError)
            logger.LogInformation("Request {TraceId} failed with {ErrorType} ({StatusCode})",
                traceId, exception.GetType().Name, status);
        else
            logger.LogError("Request {TraceId} failed with {ErrorType} ({StatusCode}){NewLine}{StackTrace}",
                traceId, exception.GetType().Name, status, Environment.NewLine, exception.StackTrace);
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
