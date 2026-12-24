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

        var (status, title) = exception switch
        {
            TimeoutException => (StatusCodes.Status504GatewayTimeout, "A dependency timed out."),
            HttpRequestException => (StatusCodes.Status502BadGateway, "An upstream request failed."),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };
        // The server rejects some requests before they reach a controller, such as an oversized body.
        if (exception is BadHttpRequestException rejected)
            (status, title) = (rejected.StatusCode, "The request could not be accepted.");
        logger.Log(status < 500 ? LogLevel.Information : LogLevel.Error, "Request {TraceId} failed with {ErrorType} ({StatusCode})",
            context.TraceIdentifier, exception.GetType().Name, status);
        await Results.Problem(statusCode: status, title: title).ExecuteAsync(context);
        return true;
    }
}
