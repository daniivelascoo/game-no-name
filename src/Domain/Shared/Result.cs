namespace LaUltimaLlama.Domain.Shared;

/// <summary>
/// Resultado de una operación que puede fallar por una regla del juego (no por un error del programa).
/// Si el jugador va a ver el error, <see cref="Error"/> es una clave de traducción (GDD §15), como ERROR_TOO_MANY.
/// </summary>
public readonly record struct Result
{
    private Result(bool ok, string? error) { IsSuccess = ok; Error = error; }

    public bool IsSuccess { get; }
    public string? Error { get; }

    public static Result Ok() => new(true, null);
    public static Result Fail(string error) => new(false, error);
}

public readonly record struct Result<T>
{
    private Result(T? value, string? error) { Value = value; Error = error; }

    public T? Value { get; }
    public string? Error { get; }
    public bool IsSuccess => Error is null;

    public static Result<T> Ok(T value) => new(value, null);
    public static Result<T> Fail(string error) => new(default, error);
}
