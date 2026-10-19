namespace Palco.Domain.Shared;

/// <summary>
/// Represents the outcome of a business operation: success, or failure with an <see cref="Error"/>.
/// Used for EXPECTED flows (e.g. "sold out"), instead of exceptions — which stay
/// reserved for invariant violations (guards).
/// </summary>
public class Result
{
    protected Result(bool isSuccess, Error error)
    {
        // Result's own invariant: a success carries no error; a failure requires one.
        switch (isSuccess)
        {
            case true when error != Error.None:
                throw new InvalidOperationException("A success result cannot carry an error.");
            case false when error == Error.None:
                throw new InvalidOperationException("A failure result requires an error.");
        }

        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }

    public static Result Success() => new(true, Error.None);

    public static Result Failure(Error error) => new(false, error);

    public static Result<T> Success<T>(T value) => new(value, true, Error.None);

    public static Result<T> Failure<T>(Error error) => new(default, false, error);

    // Allows `return someError;` where the return type is Result.
    public static implicit operator Result(Error error) => Failure(error);
}

/// <summary>A result that, on success, carries a value of type <typeparamref name="T"/>.</summary>
public sealed class Result<T> : Result
{
    private readonly T? _value;

    internal Result(T? value, bool isSuccess, Error error)
        : base(isSuccess, error) => _value = value;

    public T Value =>
        IsSuccess
            ? _value!
            : throw new InvalidOperationException("There is no value in a failure result.");

    // Ergonomics: `return value;` (success) and `return someError;` (failure).
    public static implicit operator Result<T>(T value) => Success(value);

    public static implicit operator Result<T>(Error error) => Failure<T>(error);
}
