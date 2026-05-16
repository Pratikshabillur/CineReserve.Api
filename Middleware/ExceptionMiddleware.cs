using System.Text.Json;

namespace CineReserve.Api.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate
        _next;

    public ExceptionMiddleware(
        RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(
        HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            context.Response
                .StatusCode = 400;

            context.Response
                .ContentType =
                "application/json";

            var result =
                JsonSerializer.Serialize(
                    new
                    {
                        error =
                            ex.Message
                    });

            await context.Response
                .WriteAsync(result);
        }
    }
}