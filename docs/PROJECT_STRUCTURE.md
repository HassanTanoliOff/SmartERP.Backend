# Project Structure & Code Map — SmartERP.Backend

Complete directory, file, and component map for `SmartERP.Backend`.
**Maintenance rule for AI agents & developers:** Update this file whenever you add, rename, move, or remove a **directory**, **file**, **service**, or **public method/endpoint**.

---

## File Placement & Layer Boundary Rules (Mandatory)

Every agent MUST place new files in the exact directory for their type and respect layer boundaries:

| Artifact Type | Exact Target Directory | Layer / Boundary Rule |
| :--- | :--- | :--- |
| Domain Entities | `src/Core/Entities/` | Zero NuGet dependencies; no DTOs, EF attributes, or HTTP types |
| Domain Enums | `src/Core/Enums/` | Pure C# enums only |
| Request/Response DTOs (incl. Pagination) | `src/Appliaction/DTOs/` | **Never** place DTOs in `SmartERP.API`; controllers only consume Application DTOs |
| FluentValidation Validators | `src/Appliaction/Validators/` | Auto-registered via `AddValidatorsFromAssembly` |
| Service Interfaces | `src/Appliaction/Interfaces/Services/` | Implemented by Application services (or Infra for token/password/external) |
| Repository Interfaces & `IUnitOfWork` | `src/Appliaction/Interfaces/Repositories/` | **Never** reference `AppDbContext` or EF Core in `Application` |
| Application Services (business logic) | `src/Appliaction/Services/` | Return DTOs/domain results; **never** return HTTP `IActionResult` or `ProblemDetails` |
| Domain/App Exceptions | `src/Appliaction/Exceptions/` | Thrown by Application; mapped to HTTP status codes in `SmartERP.API/Middleware/` |
| Helpers, Constants, Responses | `src/Appliaction/Helpers/`, `Constants/`, `Responses/` | Shared Application utilities and `Response<T>` wrapper |
| `AppDbContext` | `src/Infra/DBContext/` | Infrastructure only |
| EF Core Entity Configurations | `src/Infra/EntitiesConfigurations/` | One `IEntityTypeConfiguration<T>` per entity |
| Repository Implementations & `UnitOfWork` | `src/Infra/Repositories/` | Implement `Application` repository interfaces; **no** business logic |
| Infra Services (JWT, BCrypt, external) | `src/Infra/Services/` | Implement `Application` interfaces (`ITokenGenerator`, `IPasswordHasher`, etc.) |
| Seeders & Migrations | `src/Infra/Seeders/`, `src/Infra/Migrations/` | Infrastructure only |
| API Controllers | `src/SmartERP.API/Controllers/` | Inherit `BaseController`; **no** business logic, **no** `AppDbContext` or repository injection—call Application services only |
| Middleware (e.g., exception handling) | `src/SmartERP.API/Middleware/` | HTTP/API concern only |

---

## Repository Root (`SmartERP.Backend/`)

```text
SmartERP.Backend/
├── .aiignore
├── .gitignore
├── AGENTS.md                           # AI agent rules, conventions, and commands
├── SmartERP.Backend.slnx               # .NET 10 solution file
├── SmartERP.Backend.sln.DotSettings.user
├── docs/                               # Documentation, SRS, and AI session memory
└── src/                                # Source projects (Core, Appliaction, Infra, SmartERP.API)
```

---

## Documentation (`docs/`)

```text
docs/
├── PROJECT_STRUCTURE.md                # This file — full directory & component map
├── SRS.md                              # Markdown Software Requirements Specification (PostgreSQL)
├── Software Requirements Specification — SmartERP.pdf
├── Junior-Guide-Responses-and-Exception-Handling.md
├── Response-and-Exception-Handling.md
└── ai/
    ├── COMPARISON_REPORT.md
    ├── PROJECT_CONTEXT.md              # Current implementation status & known issues
    ├── decisions.md                    # Architecture & design decision log
    ├── tooling.md                      # Rider / CLI agent setup notes
    └── sessions/                       # Daily session handoff notes (YYYY-MM-DD.md)
```

---

## Source Projects (`src/`)

### 1. Domain Layer — `src/Core/` (`Core.csproj`)
Zero NuGet dependencies. Contains domain entities and enums.

```text
src/Core/
├── Core.csproj
├── Class1.cs                           # Placeholder
├── Entities/
│   ├── Attendance.cs
│   ├── AuditLog.cs
│   ├── Category.cs
│   ├── Customer.cs
│   ├── Department.cs
│   ├── Employee.cs
│   ├── GoodsReceipt.cs
│   ├── Invoice.cs
│   ├── Payment.cs
│   ├── Product.cs
│   ├── PurchaseOrder.cs
│   ├── PurchaseOrderItem.cs
│   ├── RefreshToken.cs
│   ├── SalesOrder.cs
│   ├── SalesOrderItem.cs
│   ├── Stock.cs
│   ├── StockMovement.cs
│   ├── Supplier.cs
│   ├── User.cs
│   └── Warehouse.cs
└── Enums/
    ├── AttendanceStatus.cs
    ├── InvoiceStatus.cs
    ├── PaymentMethods.cs
    ├── PurchaseOrderStatus.cs
    ├── SalesOrderStatus.cs
    ├── StockMovementReferenceTypes.cs
    ├── StockMovementType.cs
    ├── UnitOfMeasure.cs
    └── UserRoles.cs
```

---

### 2. Application Layer — `src/Appliaction/` (`Application.csproj`, namespace `Application`)
References `Core`. Contains DTOs, service/repository interfaces, services, validators, helpers, exceptions, and response wrappers.

```text
src/Appliaction/
├── Application.csproj
├── Class1.cs                           # Placeholder
├── DependencyInjection.cs              # AddApplication() — registers services & FluentValidation
├── Constants/
│   └── Messages.cs                     # Standardized response & error message constants
├── DTOs/
│   ├── LoginRequest.cs
│   ├── PaginationDtos.cs
│   ├── RefreshRequest.cs
│   ├── RegistrationRequest.cs
│   ├── TokenResponse.cs
│   └── UserDtos.cs
├── Exceptions/
│   ├── DuplicateEmailException.cs
│   ├── InvalidCredentialsException.cs
│   ├── RequestValidationException.cs
│   └── UserCreationException.cs
├── Helpers/
│   ├── RequestNormalizer.cs
│   ├── UserRolesExtensions.cs
│   └── ValidationHelper.cs
├── Interfaces/
│   ├── Repositories/
│   │   ├── IRefreshTokenRepository.cs
│   │   ├── IUnitOfWork.cs
│   │   └── IUserRepository.cs
│   └── Services/
│       ├── IAuthService.cs
│       ├── IPasswordHasher.cs
│       ├── ITokenGenerator.cs
│       └── IUserService.cs
├── Responses/
│   └── Response.cs                     # Generic API Response<T> wrapper
├── Services/
│   ├── AuthService.cs                  # Implements IAuthService
│   └── UserService.cs                  # Implements IUserService
└── Validators/
    ├── LoginRequestValidator.cs
    ├── RefreshRequestValidator.cs
    └── UserCreationRequestValidator.cs
```

#### Application Interfaces & Services (Methods)
- `IAuthService` / `AuthService` (`src/Appliaction/Interfaces/Services/IAuthService.cs`, `src/Appliaction/Services/AuthService.cs`)
  - `LoginAsync(LoginRequest request)`
  - `RefreshAsync(RefreshRequest request)`
- `IUserService` / `UserService` (`src/Appliaction/Interfaces/Services/IUserService.cs`, `src/Appliaction/Services/UserService.cs`)
  - `GetAllUsersDetails(PaginationRequest request)`
  - `GetAllUsers(PaginationRequest request)`
  - `GetByUserId(int id)`
  - `GetByUserEmail(string email)`
  - `CreateUser(UserCreationRequest request)`
  - `UpdateUser()` *(stub)*
  - `DeleteUser()` *(stub)*
- `IPasswordHasher` (`src/Appliaction/Interfaces/Services/IPasswordHasher.cs`)
  - `HashPassword(string password)`
  - `VerifyHash(string password, string hash)`
- `ITokenGenerator` (`src/Appliaction/Interfaces/Services/ITokenGenerator.cs`)
  - `CreateAccessToken(int userId, string role)`
  - `GenerateRefreshToken()`
  - `HashToken(string token)`
- `IUserRepository` (`src/Appliaction/Interfaces/Repositories/IUserRepository.cs`)
  - `GetByEmailAsync(string email)`
  - `GetByIdAsync(int id)`
  - `Query()`
  - `AddAsync(User user)`
  - `Update(User user)`
  - `ExistsByRoleAsync(UserRoles roles)`
  - `ToListAsync<T>(IQueryable<T> query)`
- `IRefreshTokenRepository` (`src/Appliaction/Interfaces/Repositories/IRefreshTokenRepository.cs`)
  - `GetActiveByHashAsync(string hash)`
  - `AddAsync(RefreshToken token)`
  - `SaveChangesAsync()`
- `IUnitOfWork` (`src/Appliaction/Interfaces/Repositories/IUnitOfWork.cs`)
  - `CanConnectAsync()`
  - `SaveChangesAsync()`

---

### 3. Infrastructure Layer — `src/Infra/` (`Infra.csproj`)
References `Application`. Contains `AppDbContext`, EF Core entity configurations, migrations, repository implementations, seeders, and security/token services.

```text
src/Infra/
├── Infra.csproj
├── Class1.cs                           # Placeholder
├── DependencyInjection.cs              # AddInfrastructure() — registers DbContext, repos, services
├── DBContext/
│   └── AppDbContext.cs                 # EF Core DbContext (20 DbSets)
├── EntitiesConfigurations/
│   ├── AttendanceEntityConfiguration.cs
│   ├── AuditLogEntityConfiguration.cs
│   ├── CategoryEntityConfiguration.cs
│   ├── CustomerEntityConfigurations.cs
│   ├── DepartmentEntityConfiguration.cs
│   ├── EmployeeEntityConfiguration.cs
│   ├── GoodsReceiptEntityConfiguration.cs
│   ├── InvoiceEntityConfiguration.cs
│   ├── PaymentEntityConfiguration.cs
│   ├── ProductEntityConfiguration.cs
│   ├── PurchaseOrderEntityConfiguration.cs
│   ├── PurchaseOrderItemEntityConfiguration.cs
│   ├── RefreshTokenEntityConfiguration.cs
│   ├── SalesOrderEntityConfiguration.cs
│   ├── SalesOrderItemEntityConfiguration.cs
│   ├── StockEntityConfiguration.cs
│   ├── StockMovementEntityConfiguration.cs
│   ├── SupplierEntityConfiguration.cs
│   ├── UserEntityConfiguration.cs
│   └── WarehouseEntityConfiguration.cs
├── Migrations/
│   ├── 20261130075240_InitialCreate.cs
│   ├── 20261130075240_InitialCreate.Designer.cs
│   ├── 20261202070734_AddRefreshToken.cs
│   ├── 20261202070734_AddRefreshToken.Designer.cs
│   ├── 20261215094136_AddUserContactFields.cs
│   ├── 20261215094136_AddUserContactFields.Designer.cs
│   └── AppDbContextModelSnapshot.cs
├── Repositories/
│   ├── RefreshTokenRepository.cs       # Implements IRefreshTokenRepository
│   ├── UnitOfWork.cs                   # Implements IUnitOfWork
│   └── UserRepository.cs               # Implements IUserRepository
├── Seeders/
│   └── DbSeeder.cs                     # Startup seeding (SeedAdminAsync)
└── Services/
    ├── JwtTokenGenerator.cs            # Implements ITokenGenerator
    └── PasswordHasherService.cs        # Implements IPasswordHasher (BCrypt)
```

---

### 4. Presentation / API Layer — `src/SmartERP.API/` (`SmartERP.API.csproj`)
References `Application` and `Infra`. Entry point, controllers, global exception handler, and configuration.

```text
src/SmartERP.API/
├── SmartERP.API.csproj
├── SmartERP.API.csproj.user
├── SmartERP.API.http
├── Program.cs                          # DI, JWT auth, Swagger/OpenAPI, middleware pipeline
├── appsettings.json
├── appsettings.Development.json
├── appsettings.Local.json              # Local secrets (gitignored)
├── Properties/
│   └── launchSettings.json
├── Controllers/
│   ├── AuthController.cs
│   ├── BaseController.cs
│   ├── CustomerController.cs
│   ├── HealthCheckController.cs
│   └── UserController.cs
├── Middleware/
│   └── GlobalExceptionHandler.cs       # Maps exceptions to RFC 7807 ProblemDetails
└── Logs/                               # Runtime Serilog/file logs
```

#### API Controllers & Endpoints
- `BaseController` (`src/SmartERP.API/Controllers/BaseController.cs`) — `[ApiController]`, `[Route("api/[controller]")]`, `[Produces("application/json")]`
- `AuthController` (`src/SmartERP.API/Controllers/AuthController.cs`, route `api/v1/auth`, `[AllowAnonymous]`)
  - `POST Login([FromBody] LoginRequest request)` → `api/v1/auth/login`
  - `POST Refresh([FromBody] RefreshRequest request)` → `api/v1/auth/refresh`
- `UserController` (`src/SmartERP.API/Controllers/UserController.cs`, route `api/v1/user`, `[Authorize(Roles = "Admin,SuperAdmin")]`)
  - `POST CreateUser(UserCreationRequest request)` → `api/v1/user/create`
  - `GET GetAllUsers([FromQuery] PaginationRequest request)` → `api/v1/user/getWithDetails`
- `HealthCheckController` (`src/SmartERP.API/Controllers/HealthCheckController.cs`, `[AllowAnonymous]`)
  - `GET GetHealth()` → `api/HealthCheck`
- `CustomerController` (`src/SmartERP.API/Controllers/CustomerController.cs`) — empty stub
