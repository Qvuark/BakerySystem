using System.Text.Json;
using Bakery.Core.Exceptions;

namespace Bakery.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        var (statusCode, errorCode) = MapException(ex);
        if (statusCode == 500)
            _logger.LogError(ex, "Unhandled exception");

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        object response = ex is InsufficientStockException stockEx
            ? new
            {
                code = errorCode,
                message = ex.Message,
                details = stockEx.Items,
            }
            : new { code = errorCode, message = ex.Message };

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(
                response,
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }
            )
        );
    }

    private static (int statusCode, string errorCode) MapException(Exception ex) =>
        ex switch
        {
            InsufficientStockException => (400, "INSUFFICIENT_STOCK"),
            ProductUnavailableException => (400, "PRODUCT_UNAVAILABLE"),
            OrderEmptyException => (400, "ORDER_EMPTY"),
            OrderTooLargeException => (400, "ORDER_TOO_LARGE"),
            InvalidQuantityException => (400, "INVALID_QUANTITY"),
            PromoCodeException e when e.Code == "PROMO_EXPIRED" => (422, "PROMO_EXPIRED"),
            PromoCodeException e when e.Code == "PROMO_MAX_USES" => (422, "PROMO_MAX_USES"),
            PromoCodeException => (422, "PROMO_NOT_FOUND"),
            InvalidStatusTransitionException => (422, "INVALID_STATUS_TRANSITION"),
            CancelNotAllowedException => (422, "CANCEL_NOT_ALLOWED"),
            NotFoundException => (404, "NOT_FOUND"),
            DuplicateException => (409, "CONFLICT"),
            BadRequestException => (400, "BAD_REQUEST"),
            _ => (500, "INTERNAL_ERROR"),
        };
}
