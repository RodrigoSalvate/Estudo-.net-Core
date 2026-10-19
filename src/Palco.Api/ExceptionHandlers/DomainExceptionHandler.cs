using Microsoft.AspNetCore.Diagnostics;
using Palco.Domain.Exceptions;

namespace Palco.Api.ExceptionHandlers;

public sealed class DomainExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        if (ex is not DomainException dex)
            return false;
        await Results
            .Problem(
                title: "Business rule violated",
                detail: dex.Message,
                statusCode: StatusCodes.Status422UnprocessableEntity
            )
            .ExecuteAsync(ctx);
        return true;
    }
}
