

using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace bookShop.Api.Errors;

public class GlobalExeptionHandler : IExceptionHandler
{
    private ILogger<GlobalExeptionHandler> _logger;
    public GlobalExeptionHandler(ILogger<GlobalExeptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken
        )
    {
        int statusCode = StatusCodes.Status500InternalServerError;
        string title = "Внутрішня помилка сервера";

        if(exception is BadHttpRequestException badRequestException)
        {
            statusCode = badRequestException.StatusCode;
            title = "Некоректний запит";
        }
        else if (exception is DbUpdateException )
        {
            statusCode = StatusCodes.Status409Conflict;
            title = "Не вдалося зберегти дані";
        }
        string requestId = httpContext.TraceIdentifier;
        if(statusCode >= 500)
        {
            _logger.LogError(exception,"Помилка сервера. RequestId: {RequestId}",requestId);
        }
        else
        {
            _logger.LogWarning(exception,"Помилка запиту. RequestId: {RequestId}",requestId);
        }

        Dictionary<string,object?> extensions = new Dictionary<string, object?>();
        extensions.Add("requestId",requestId);

        IResult result = Results.Problem(
            title: title,
            detail: "Спробуйте пізніше або перевірте запит",
            statusCode: statusCode,
            extensions:extensions
        );

        await result.ExecuteAsync(httpContext);
        return true;
    }
}