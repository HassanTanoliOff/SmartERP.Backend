# Response and Exception Handling Guide

This project separates business logic from HTTP behavior.

## Responsibilities

### Application services

Services return DTOs or domain results when an operation succeeds. They do not return
`IActionResult`, `Ok()`, `NotFound()`, `Unauthorized()`, or HTTP status codes.

When an operation cannot succeed, a service throws an application exception. Use
`RequestValidationException` for FluentValidation failures and
`InvalidCredentialsException` for login or refresh-token failures.

```csharp
if (user is null)
{
    throw new KeyNotFoundException("User was not found.");
}
```

### Controllers

Controllers call services and select the successful HTTP response:

```csharp
[HttpGet("{id:int}")]
public async Task<ActionResult<UserResponse>> Get(int id)
{
    var user = await _userService.GetByIdAsync(id);
    return Ok(user);
}
```

Do not add a `try/catch` in every controller. Exceptions are handled centrally.

If `Response<T>` is used as a successful envelope, return it with the matching
ASP.NET Core result:

```csharp
return Ok(Response<UserResponse>.Success(user, "User retrieved."));
```

The `StatusCode` property inside `Response<T>` does not change the actual HTTP status.
`Response<T>.NotFound()` must still be returned with `NotFound(...)`.

## Global exception handler

`src/SmartERP.API/Middleware/GlobalExceptionHandler.cs` is registered in `Program.cs`
with `AddExceptionHandler` and enabled with `UseExceptionHandler`.

It logs the complete exception, maps known exceptions to HTTP statuses, returns RFC 7807
`ProblemDetails`, hides internal details, and adds a trace ID for troubleshooting.

| Exception | HTTP status |
|---|---:|
| `RequestValidationException` | 422 |
| `InvalidCredentialsException` | 401 |
| `KeyNotFoundException` | 404 |
| `InvalidOperationException` | 409 |
| Unknown exception | 500 |

Example validation response:

```json
{
  "title": "Validation failed",
  "status": 422,
  "detail": "One or more validation errors occurred.",
  "instance": "/api/v1/auth/login",
  "traceId": "...",
  "errors": {
    "Email": ["Email is required."]
  }
}
```

Never include passwords, access tokens, refresh tokens, connection strings, or stack
traces in a response or log message.
