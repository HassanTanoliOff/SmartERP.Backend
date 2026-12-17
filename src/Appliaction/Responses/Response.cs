namespace Application.Responses;

public class Response<T>
{
    public bool Succeeded { get; set; }
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }

    // public List<string> Errors { get; set; } = new();
    // public int TotalCount { get; set; }

    public static Response<T> Success(T data, string message = "Success", int statusCode = 200) =>
        new()
        {
            Succeeded = true,
            StatusCode = statusCode,
            Message = message,
            Data = data,
        };

    public static Response<T> Created(T data, string message = "Created") =>
        Success(data, message, 201);

    // public static Response<T> Fail(string message, int statusCode, List<string>? errors = null) =>
    //     new()
    //     {
    //         Succeeded = false,
    //         StatusCode = statusCode,
    //         Message = message,
    //         Errors = errors ?? new(),
    //     };

    // public static Response<T> NotFound(string message = "Not found") => Fail(message, 404);
    // public static Response<T> Conflict(string message) => Fail(message, 409);
    // public static Response<T> Unauthorized(string message = "Unauthorized") => Fail(message, 401);
    // public static Response<T> Validation(List<string> errors) => Fail("Validation failed", 400, errors);
}
