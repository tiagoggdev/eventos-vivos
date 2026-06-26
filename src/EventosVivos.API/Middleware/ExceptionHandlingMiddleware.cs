using System.Net;
using EventosVivos.Application.Common.Exceptions;

namespace EventosVivos.API.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        logger.LogError(exception, "Error processing request");

        var (statusCode, response) = BuildResponse(exception);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;
        await context.Response.WriteAsJsonAsync(response);
    }

    private static (HttpStatusCode, object) BuildResponse(Exception exception)
    {
        return exception switch
        {
            ValidationException ve => (
                HttpStatusCode.BadRequest,
                new ErrorResponse("Bad Request", 400, ve.Message, ve.Errors)
            ),
            NotFoundException => (
                HttpStatusCode.NotFound,
                new ErrorResponse("Not Found", 404, exception.Message)
            ),
            BusinessRuleException => (
                HttpStatusCode.Conflict,
                new ErrorResponse("Conflict", 409, exception.Message)
            ),
            _ => (
                HttpStatusCode.InternalServerError,
                new ErrorResponse("Internal Server Error", 500, exception.Message)
            )
        };
    }
}

internal record ErrorResponse(string Title, int Status, string Detail, object? Errors = null);
