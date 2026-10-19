using Palco.Domain.Shared;

namespace Palco.Api.Extensions;

/// <summary>
/// Translates a domain <see cref="Result"/> into an HTTP response (ProblemDetails on failure).
/// This is the boundary: the domain speaks "business", here it becomes "HTTP", in one place.
/// </summary>
public static class ResultExtensions
{
    public static IResult ToHttpResult(this Result result) =>
        result.IsSuccess ? Results.NoContent() : Problem(result.Error);

    public static IResult ToHttpResult<T>(this Result<T> result) =>
        result.IsSuccess ? Results.Ok(result.Value) : Problem(result.Error);

    private static IResult Problem(Error error)
    {
        var status = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status422UnprocessableEntity,
        };

        return Results.Problem(title: error.Code, detail: error.Description, statusCode: status);
    }
}
