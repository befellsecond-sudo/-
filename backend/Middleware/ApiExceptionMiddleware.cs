namespace InspectionBooking.Middleware;

public sealed class ApiExceptionMiddleware(RequestDelegate next, ILogger<ApiExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception error) when (!context.Response.HasStarted && !context.RequestAborted.IsCancellationRequested)
        {
            var operation = context.Request.RouteValues["action"] ?? context.Request.Method;
            logger.LogError("{Operation} failed | ticketId={TicketId} | error={ErrorType}",
                operation, context.Request.RouteValues["id"], error.GetType().Name);

            context.Response.Clear();
            await Results.Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Сервер не смог обработать запрос.").ExecuteAsync(context);
        }
    }
}
