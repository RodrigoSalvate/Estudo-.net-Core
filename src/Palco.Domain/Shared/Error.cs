namespace Palco.Domain.Shared;

/// <summary>
/// Category of a business error. The presentation layer (Api) uses this to
/// translate the failure into the correct HTTP status, without knowing the domain.
/// </summary>
public enum ErrorType
{
    Failure = 0, // generic business error        → 422 Unprocessable Entity
    Validation = 1, // invalid input              → 400 Bad Request
    NotFound = 2, // missing resource             → 404 Not Found
    Conflict = 3, // conflict with current state  → 409 Conflict (e.g. sold out)
}

/// <summary>
/// A named business error: a stable code (for the client to react to) and a
/// human-readable description. It is a Value Object — compared by value.
/// </summary>
public sealed record Error(string Code, string Description, ErrorType Type)
{
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Failure);

    public static Error Failure(string code, string description) =>
        new(code, description, ErrorType.Failure);

    public static Error Validation(string code, string description) =>
        new(code, description, ErrorType.Validation);

    public static Error NotFound(string code, string description) =>
        new(code, description, ErrorType.NotFound);

    public static Error Conflict(string code, string description) =>
        new(code, description, ErrorType.Conflict);
}
