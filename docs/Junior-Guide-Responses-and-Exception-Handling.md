# Junior Developer Guide: Responses and Exception Handling

This guide explains how controllers, services, `Response<T>`, exceptions, and
`ProblemDetails` work together in SmartERP.Backend.

The most important rule is:

```text
Services perform business work.
Controllers handle successful HTTP responses.
GlobalExceptionHandler handles errors.
```

## 1. What happens when a request arrives?

Suppose a client calls:

```text
POST /api/v1/auth/login
```

The request follows this path:

```text
Client
  ↓
ASP.NET Core middleware
  ↓
AuthController
  ↓
AuthService
  ↓
Repositories and database
```

If everything succeeds, the result travels back up the same path.

If the service throws an exception, the request does not return normally to the
controller. `GlobalExceptionHandler` catches the exception and creates a consistent
HTTP error response.

```text
AuthService throws an exception
  ↓
GlobalExceptionHandler catches it
  ↓
ProblemDetails JSON response
```

## 2. What belongs in each layer?

### Application service

The service should:

- validate business input;
- load and save data;
- apply business rules;
- return a DTO when successful;
- throw an application exception when the operation cannot succeed.

The service should not:

- return `Ok()`;
- return `NotFound()`;
- return `Unauthorized()`;
- use `HttpContext`;
- return `IActionResult`;
- decide how an HTTP response is formatted.

Example:

```csharp
public async Task<UserResponse> GetByIdAsync(int id)
{
    var user = await _userRepository.GetByIdAsync(id);

    if (user is null)
    {
        throw new KeyNotFoundException("User was not found.");
    }

    return new UserResponse
    {
        Id = user.Id,
        Name = user.Name,
        Email = user.Email
    };
}
```

The service returns `UserResponse` on success. It does not return an HTTP 404.

### Controller

The controller should:

- receive the HTTP request;
- call the application service;
- return the successful HTTP status and DTO.

Example:

```csharp
[HttpGet("{id:int}")]
public async Task<ActionResult<UserResponse>> GetById(int id)
{
    var user = await _userService.GetByIdAsync(id);

    return Ok(user);
}
```

Do not add a `try/catch` around every service call. The global handler already handles
exceptions for all controllers.

## 3. How to use `Response<T>`

`Response<T>` is an optional response envelope. It can make successful responses have a
common shape:

```json
{
  "succeeded": true,
  "statusCode": 200,
  "message": "User retrieved.",
  "data": {
    "id": 1,
    "name": "Ali"
  },
  "errors": [],
  "totalCount": 0
}
```

Use it in a controller like this:

```csharp
[HttpGet("{id:int}")]
public async Task<ActionResult<Response<UserResponse>>> GetById(int id)
{
    var user = await _userService.GetByIdAsync(id);

    return Ok(Response<UserResponse>.Success(
        user,
        "User retrieved successfully."));
}
```

### Important: `Response<T>.StatusCode` is not the HTTP status

This code is incorrect:

```csharp
return Response<UserResponse>.NotFound("User not found.");
```

The JSON may contain `statusCode: 404`, but the actual HTTP response could still be
`200 OK`.

Use the MVC result as well:

```csharp
return NotFound(Response<UserResponse>.NotFound("User not found."));
```

The first `NotFound` sets the real HTTP status. The second creates the JSON body.

Use the same pattern for other statuses:

```csharp
return Ok(Response<UserResponse>.Success(user));

return Created(
    $"/api/v1/users/{user.Id}",
    Response<UserResponse>.Created(user, "User created."));

return Conflict(Response<UserResponse>.Conflict("Email already exists."));

return Unauthorized(Response<UserResponse>.Unauthorized());
```

Do not create a blank `new Response<T>()` and only assign `Data`. That can produce an
incorrect response with `Succeeded = false` and `StatusCode = 0`.

## 4. How errors are returned

Errors use RFC 7807 `ProblemDetails`, not the normal success DTO.

Example:

```json
{
  "type": "https://api.smarterp/errors/unauthorized",
  "title": "Unauthorized",
  "status": 401,
  "detail": "Invalid credentials.",
  "instance": "/api/v1/auth/login",
  "traceId": "00-abc123..."
}
```

The `traceId` helps you find the full server-side log entry when debugging.

Do not return passwords, access tokens, refresh tokens, connection strings, stack traces,
or database details to the client.

## 5. How to throw the correct exception

### Validation failure

Use `RequestValidationException` after FluentValidation fails:

```csharp
var result = await _validator.ValidateAsync(request);

if (!result.IsValid)
{
    var errors = result.Errors
        .GroupBy(error => error.PropertyName)
        .ToDictionary(
            group => group.Key,
            group => group.Select(error => error.ErrorMessage).ToArray());

    throw new RequestValidationException(errors);
}
```

The global handler returns HTTP `422` and includes the field errors.

### Invalid login or refresh token

Use `InvalidCredentialsException`:

```csharp
if (user is null)
{
    throw new InvalidCredentialsException();
}
```

The global handler returns HTTP `401`.

### Missing resource

Use `KeyNotFoundException` until a dedicated `NotFoundException` is added:

```csharp
if (product is null)
{
    throw new KeyNotFoundException("Product was not found.");
}
```

The global handler returns HTTP `404`.

### Conflict

Use `InvalidOperationException` with a clear business message until a dedicated conflict
exception is added:

```csharp
if (await _repository.EmailExistsAsync(request.Email))
{
    throw new InvalidOperationException("A user with this email already exists.");
}
```

The global handler returns HTTP `409`.

## 6. Current exception mappings

| Situation | Exception | HTTP status |
|---|---|---:|
| Invalid request values | `RequestValidationException` | 422 |
| Invalid login or refresh token | `InvalidCredentialsException` | 401 |
| Resource does not exist | `KeyNotFoundException` | 404 |
| Duplicate or business conflict | `InvalidOperationException` | 409 |
| Unexpected programming or infrastructure failure | Any other exception | 500 |

## 7. Do not catch exceptions unnecessarily

Avoid this:

```csharp
[HttpPost("login")]
public async Task<IActionResult> Login(LoginRequest request)
{
    try
    {
        return Ok(await _authService.LoginAsync(request));
    }
    catch (Exception ex)
    {
        return BadRequest(new { message = ex.Message });
    }
}
```

This is bad because:

- every controller may format errors differently;
- a login error could incorrectly become HTTP 400;
- internal exception messages may leak to clients;
- the global handler is bypassed.

Preferred version:

```csharp
[HttpPost("login")]
public async Task<ActionResult<TokenResponse>> Login(LoginRequest request)
{
    var tokens = await _authService.LoginAsync(request);
    return Ok(tokens);
}
```

## 8. Adding a new exception in the future

When a new business error needs its own status code:

1. Add a class in `src/Appliaction/Exceptions/`.
2. Throw it from the Application service.
3. Add a mapping in `GlobalExceptionHandler`.
4. Add or update a test.
5. Document the mapping here.

Example:

```csharp
public sealed class StockConcurrencyException : Exception
{
    public StockConcurrencyException(string message) : base(message) { }
}
```

Then map it in `GlobalExceptionHandler`:

```csharp
StockConcurrencyException concurrency => new ProblemDetails
{
    Title = "Stock was changed",
    Detail = concurrency.Message,
    Status = StatusCodes.Status409Conflict
},
```

## 9. Testing with Swagger

1. Start the API in Development mode.
2. Open Swagger UI.
3. Call login with an invalid email or password.
4. Confirm the HTTP status is `401`.
5. Confirm the response content type is `application/problem+json`.
6. Send invalid input, such as an empty email.
7. Confirm the HTTP status is `422`.
8. Confirm the response contains an `errors` object.
9. Call a protected endpoint without a token.
10. Confirm the endpoint returns `401`.

When an unexpected server error occurs, give the `traceId` to the developer checking the
server logs. Do not copy secrets or tokens into tickets or documentation.

## 10. Simple decision guide

When writing new code, ask:

```text
Did the operation succeed?
  Yes → return the DTO from the service and Ok/Created from the controller.
  No  → throw the appropriate application exception.

Does the error need an HTTP status?
  The service still throws an exception.
  GlobalExceptionHandler chooses the HTTP status.

Am I using Response<T>?
  Wrap it with Ok/Created/NotFound/Conflict/etc.
  Never rely only on Response<T>.StatusCode.
```
