// Agme.Application/Common/ServiceResult.cs
namespace Agme.Application.Common;

public enum ServiceErrorType
{
    None,
    NotFound,
    Validation,
    Conflict
}

public class ServiceResult<T>
{
    public T? Value { get; init; }
    public ServiceErrorType ErrorType { get; init; }
    public string? Error { get; init; }

    public bool IsSuccess => ErrorType == ServiceErrorType.None;

    public static ServiceResult<T> Ok(T value) => new() { Value = value };
    public static ServiceResult<T> NotFound(string? message = null) =>
        new() { ErrorType = ServiceErrorType.NotFound, Error = message };
    public static ServiceResult<T> Validation(string message) =>
        new() { ErrorType = ServiceErrorType.Validation, Error = message };
    public static ServiceResult<T> Conflict(string message) =>
        new() { ErrorType = ServiceErrorType.Conflict, Error = message };
}

public class ServiceResult
{
    public ServiceErrorType ErrorType { get; init; }
    public string? Error { get; init; }

    public bool IsSuccess => ErrorType == ServiceErrorType.None;

    public static ServiceResult Ok() => new();
    public static ServiceResult NotFound(string? message = null) =>
        new() { ErrorType = ServiceErrorType.NotFound, Error = message };
    public static ServiceResult Validation(string message) =>
        new() { ErrorType = ServiceErrorType.Validation, Error = message };
    public static ServiceResult Conflict(string message) => 
        new() { ErrorType = ServiceErrorType.Conflict, Error = message };
}