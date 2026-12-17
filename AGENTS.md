# AGENTS.md — SmartERP.Backend

Project context and conventions for AI coding agents and models working in this repository.

## Project Overview

**SmartERP.Backend** is a **.NET 10 (`net10.0`)** ASP.NET Core Web API backend for a modular Enterprise Resource Planning (ERP) system backed by **PostgreSQL** and **Entity Framework Core**.

Core business areas modeled in the system:
- **Identity, RBAC & Auditing**: Users, roles, login lockout tracking, audit logs.
- **Inventory & Warehousing**: Categories, products, warehouses, stock levels, stock movements.
- **Procurement**: Suppliers, purchase orders, purchase order items, goods receipts.
- **Sales & Finance**: Customers, sales orders, sales order items, invoices, payments.
- **HR**: Departments, employees, attendance.

---

## Solution & Architecture

Clean/Layered Architecture defined in `SmartERP.Backend.slnx`:

```text
SmartERP.Backend/
├── SmartERP.Backend.slnx
├── AGENTS.md
├── docs/                           # Project specs (e.g., SRS PDF / architecture docs)
└── src/
    ├── Core/                       # Domain layer (Entities, Enums) — zero NuGet dependencies
    ├── Appliaction/                # Application layer (csproj: Application.csproj, namespace: Application)
    ├── Infra/                      # Infrastructure layer (AppDbContext, EF Configurations, Repositories)
    └── SmartERP.API/               # Presentation layer (Controllers, Program.cs, appsettings)
```

> **Important naming quirk**: The Application project directory is spelled `src/Appliaction/` on disk, while the project file is `Application.csproj` and the root C# namespace is `Application`. Do not rename this folder unless explicitly asked, as `.slnx` and `.csproj` references depend on it.

### Project Dependencies & Packages
- **`Core`** (`src/Core/Core.csproj`): Domain entities and enums only.
- **`Application`** (`src/Appliaction/Application.csproj`): References `Core`. Uses `AutoMapper` (`16.2.0`), `FluentValidation.DependencyInjectionExtensions` (`12.2.0`). Registers services via `AddApplication()` in `DependencyInjection.cs`.
- **`Infra`** (`src/Infra/Infra.csproj`): References `Application`. Uses `Microsoft.EntityFrameworkCore` (`10.0.14`), `Npgsql.EntityFrameworkCore.PostgreSQL` (`10.0.3`). Registers `AppDbContext` and repositories via `AddInfrastructure()` in `DependencyInjection.cs`.
- **`SmartERP.API`** (`src/SmartERP.API/SmartERP.API.csproj`): References `Application` and `Infra`. Uses `Microsoft.AspNetCore.Authentication.JwtBearer` (`10.0.14`), `Microsoft.AspNetCore.OpenApi` (`10.0.12`), `Microsoft.EntityFrameworkCore.Design` (`10.0.14`), `Swashbuckle.AspNetCore` (`10.3.1`).

All projects use `<TargetFramework>net10.0</TargetFramework>`, `<Nullable>enable</Nullable>`, and `<ImplicitUsings>enable</ImplicitUsings>`.

---

## Current Implementation Status

When starting a task, note what is already built versus what is still scaffolded:

- **Implemented**:
  - All 20 domain entities (`src/Core/Entities/`, incl. `RefreshToken`) and 9 enums (`src/Core/Enums/`).
  - `AppDbContext` (`src/Infra/DBContext/AppDbContext.cs`) with `DbSet<T>` for all 20 entities.
  - All 20 Fluent API entity configurations (`src/Infra/EntitiesConfigurations/`).
  - EF Core migrations: `InitialCreate` (2026-11-30, all entity tables) and `AddRefreshToken` (2026-12-02, `RefreshTokens` table) in `src/Infra/Migrations/`.
  - OpenAPI + Swagger UI setup in `src/SmartERP.API/Program.cs` (enabled in Development).
  - `BaseController`; `HealthCheckController` (checks DB connectivity through `IUnitOfWork`, 200/503); `UserController` with admin-only user creation and paginated listing; stub `CustomerController`; **fully implemented `AuthController`** with only `POST /api/v1/auth/login` and `/refresh` (no register endpoint; `RegistrationRequest` DTO + validator exist but are unused).
  - JWT Bearer authentication fully wired in `Program.cs`: `AddAuthentication`, `AddJwtBearer`, `AddAuthorization`, `UseAuthentication`, `UseAuthorization`, `UseGlobalExceptionHandler`.
  - Application DTOs (`LoginRequest`, `RefreshRequest`, `RegistrationRequest`, `TokenResponse`, user and pagination DTOs), interfaces (`IUserRepository`, `IRefreshTokenRepository`, `IAuthService`, `IUserService`, `IUnitOfWork`, `IPasswordHasher`, `ITokenGenerator`), `AuthService`, and `UserService` for validated admin user creation and listing. `PasswordHasherService` uses BCrypt.Net-Next since 2026-12-09.
  - `ExceptionMiddleware` (`src/SmartERP.API/Middleware/ExceptionMiddleware.cs`, registered via `UseGlobalExceptionHandler()`) mapping exceptions to RFC 7807 `ProblemDetails` (400/401/404/409/500).
  - FluentValidation validators for all 3 auth DTOs (`LoginRequestValidator`, `RefreshRequestValidator`, `RegistrationRequestValidator`) wired via `AddValidatorsFromAssembly`.
  - `DbSeeder.SeedAdminAsync` runs on startup to create the SuperAdmin user.
  - `DependencyInjection.AddApplication()` registers `IAuthService` → `AuthService`; `AddAutoMapper` commented out pending profiles.
- **Not Yet Implemented / Scaffolded**:
  - Registration flow: no register endpoint exists (removed from `AuthController`); `RegistrationRequest` DTO + validator are unused, no `RegisterAsync` in `AuthService` yet. Admin-only user creation is now implemented in `UserController`/`UserService`; update and delete operations remain scaffolded.
  - Audit logging service: `AuditLog` entity + table exist, but no service writes to it.
  - AutoMapper profiles (`AddAutoMapper` commented out in `AddApplication()`).
  - Module implementation: all other modules are stubs only — `UserController`, `CustomerController` empty; no repositories/services/DTOs/validators/mappers/controllers for Inventory, Procurement, Sales & Finance, HR, Reports.
  - Automated test projects (zero `*.Tests.csproj`).
  - Pagination/sorting/filtering wired into list endpoints (helper exists, not used).
  - Placeholder `Class1.cs` files still exist in `Core`, `Appliaction`, and `Infra`.
- **Known Issues (2026-12-09 scan; full list in `docs/ai/PROJECT_CONTEXT.md`)**:
  - **Refresh token loses role claim — FIXED in working tree 2026-12-09, uncommitted**: `AuthService.RefreshAsync` passed `UserId.ToString()` instead of the user's role to `CreateAccessToken` → refreshed tokens failed `[Authorize(Roles = …)]` with 403. Working-tree fix uses `oldToken.User.Role.ToString()`; commit pending.
  - **BCrypt migration risk**: passwords hashed with the old Microsoft hasher won't verify under BCrypt; existing seeded SuperAdmin must be re-hashed/reset (`DbSeeder` skips seeding if one exists).
  - **Build warnings**: AutoMapper `16.2.0` flagged `NU1903` high-severity (package currently unused — upgrade or remove); `CS8629` at `ExceptionMiddleware.cs:75`.
  - **Incomplete placeholders (committed `18d247f`)**: `IUserService` (bare `Task` methods, no impl/DI) and empty `UserController.CreateUser` stub.

---

## Domain Model Reference

### Entities (`src/Core/Entities/`) & `AppDbContext`
- **Identity & Audit**: `User` (table: `UsersDetails`), `AuditLog` (`AuditLogs`)
- **Inventory**: `Category`, `Product`, `Warehouse`, `Stock`, `StockMovement`
- **Procurement**: `Supplier`, `PurchaseOrder`, `PurchaseOrderItem`, `GoodsReceipt`
- **Sales & Finance**: `Customer`, `SalesOrder`, `SalesOrderItem`, `Invoice`, `Payment`
- **HR**: `Department`, `Employee`, `Attendance`

### Enums (`src/Core/Enums/`)
- `UserRoles`: `Anonymous`, `Admin`, `InventoryManager`, `PurchaseOfficer`, `PurchaseManager`, `SalesOfficer`, `Accountant`, `HROfficer`, `SuperAdmin`
- `AttendanceStatus`: `Present`, `Absent`, `OnLeave`
- `InvoiceStatus`: `NotSet`, `Unpaid`, `PartiallyPaid`, `Paid`, `Cancelled`
- `PaymentMethods`: `Unset`, `Cash`, `Card`, `BankTransfer`, `Cheque`
- `PurchaseOrderStatus`: `NotSet`, `Draft`, `Approved`, `Received`, `Cancelled`
- `SalesOrderStatus`: `NotSet`, `Draft`, `Confirmed`, `Delivered`, `Cancelled`
- `StockMovementReferenceTypes`: `UnKnownType`, `PurchaseOrder`, `SalesOrder`, `Transfer`, `Adjustment`, `Return`, `Opening`
- `StockMovementType`: `Unknown`, `Receipt`, `Sale`, `Adjustment`, `TransferOut`, `TransferIn`
- `UnitOfMeasure`: `Unset`, `Packet`, `Pack`, `Box`, `Grams`, `Kilograms`, `Pounds`

---

## Coding & Database Conventions

Follow these existing patterns when adding features:

1. **Controllers**:
   - Inherit from `BaseController` (`src/SmartERP.API/Controllers/BaseController.cs`), which sets `[ApiController]`, `[Route("api/[controller]")]`, and `[Produces("application/json")]`.
   - Keep business logic out of controllers; delegate to Application-layer services.
2. **EF Core Configurations**:
   - Place one `IEntityTypeConfiguration<T>` class per entity in `src/Infra/EntitiesConfigurations/`. They are auto-registered in `AppDbContext.OnModelCreating` via `ApplyConfigurationsFromAssembly`.
   - Store enums as strings: `.HasConversion<string>().HasMaxLength(...)`.
   - Use PostgreSQL `now()` for UTC timestamps (`.HasDefaultValueSql("now()")`).
   - Use `DateOnly` mapped to `.HasColumnType("date")` for plain calendar dates (e.g., `OrderDate`).
   - Use `.HasPrecision(18, 2)` for currency/decimal amounts.
   - Prefer `DeleteBehavior.Restrict` on foreign keys unless cascading delete is explicitly intended.
3. **Dependency Injection**:
   - Register Application services/validators/mappings in `src/Appliaction/DependencyInjection.cs` (`AddApplication`).
   - Register DbContext and repositories in `src/Infra/DependencyInjection.cs` (`AddInfrastructure`).
4. **Strict Layering & File Placement**:
   - Always check `docs/PROJECT_STRUCTURE.md` before creating any file and place it in its exact designated directory (e.g., all DTOs—including `PaginationRequest`—go in `src/Appliaction/DTOs/`, validators in `src/Appliaction/Validators/`, exceptions in `src/Appliaction/Exceptions/`, repositories in `src/Infra/Repositories/`, controllers in `src/SmartERP.API/Controllers/`).
   - **Never leak layers**: `Core` has zero dependencies; `Application` must never reference EF Core/`AppDbContext` or HTTP/ASP.NET types (`IActionResult`, `ProblemDetails`); `SmartERP.API` controllers must never contain business logic, DTO definitions, or inject `AppDbContext`/repositories directly.

---

## Common Commands

Run commands from the repository root (`SmartERP.Backend/`):

```powershell
# Restore & build the solution
dotnet build SmartERP.Backend.slnx

# Run the API (Development: http://localhost:5062, https://localhost:7291)
dotnet run --project src/SmartERP.API/SmartERP.API.csproj

# Create an EF Core migration (once ready)
dotnet ef migrations add <MigrationName> --project src/Infra/Infra.csproj --startup-project src/SmartERP.API/SmartERP.API.csproj

# Apply EF Core migrations
dotnet ef database update --project src/Infra/Infra.csproj --startup-project src/SmartERP.API/SmartERP.API.csproj
```

- **Swagger UI** (in Development): `http://localhost:5062/swagger` (or `https://localhost:7291/swagger`).
- **Database connection string**: Placeholders live under `ConnectionStrings:DefaultConnection` in `src/SmartERP.API/appsettings.json` (PostgreSQL database `SmartERP`). Keep real credentials/JWT secrets in `src/SmartERP.API/appsettings.Local.json` (loaded in `Program.cs`, ignored by `.gitignore` and `.aiignore`), User Secrets, or environment variables.

---

## Reference Documentation & Key SRS Rules

- **Project structure & code map**: [`docs/PROJECT_STRUCTURE.md`](docs/PROJECT_STRUCTURE.md) — full directory tree, files, services, and methods. Whenever you add, rename, move, or remove a **method, service, directory, or file**, update `docs/PROJECT_STRUCTURE.md` to match.
- **Session memory (`docs/ai/`)**:
  - **At the start of a session**: Read [`docs/ai/PROJECT_CONTEXT.md`](docs/ai/PROJECT_CONTEXT.md) first (and [`docs/ai/decisions.md`](docs/ai/decisions.md) / [`docs/SRS.md`](docs/SRS.md) as needed). For IDE/CLI agent setup questions, check [`docs/ai/tooling.md`](docs/ai/tooling.md).
  - **At the end of a session**: Write/update a short summary in `docs/ai/sessions/<YYYY-MM-DD>.md` and update `docs/ai/PROJECT_CONTEXT.md` (do not build an MCP for memory).
- **Full requirements specification**: [`docs/SRS.md`](docs/SRS.md) (Markdown conversion of `docs/Software Requirements Specification — SmartERP.pdf`, updated to target **PostgreSQL**). Read `docs/SRS.md` before implementing business logic, endpoints, or security rules.
- **Key cross-cutting SRS rules to follow in new code**:
  - **API versioning & errors**: Version endpoints (e.g., `/api/v1/...`), validate inputs with FluentValidation, and return RFC 7807 `ProblemDetails` (`400`, `401`, `403`, `404`, `409`, `422`, `500`).
  - **Pagination & DTOs**: Never expose EF entities from controllers; list endpoints must support pagination, sorting, and filtering with max page size `100`.
  - **Transactions & concurrency**: Wrap multi-step operations (goods receipt, SO delivery, stock transfer, payment recording) in a single DB transaction; handle `Stock.RowVersion` conflicts with `409 Conflict`.
  - **Security & RBAC**: JWT authentication (default 60-min expiry), 5-failed-login / 15-min lockout, server-side role checks (`401`/`403`), and segregation of duties (PO creator cannot approve their own PO).
  - **Audit logging**: Record append-only `AuditLog` entries (`old_values`, `new_values`, acting user, UTC timestamp) for creates, updates, deletes, approvals, and status changes; never log passwords or tokens.

---

## AI Working Style & Developer Preferences

- **Strict concision**: Never output explanations, summaries, or conversational filler unless explicitly asked.
- **Targeted changes only**: Modify only the exact lines or files requested. Do not refactor unrelated code, add unrequested comments, or rewrite untouched sections.
- **Prefer targeted diffs**: Use search-and-replace or focused patches instead of full-file rewrites.
- **Immediate tool execution**: Execute tool calls immediately without narrating what you are about to do.
- **Keep answers short and precise**.
- **Learning-focused & junior-friendly code**: Write straightforward, readable C# code rather than over-clever abstractions. Briefly explain *why* an approach was chosen and *what would be bad practice*.
- **Setup/troubleshooting steps**: Go one step at a time and wait for user confirmation before moving to the next step.
- **Secrets & privacy**: Never put secrets (connection strings, passwords, API keys, JWT secrets) in notes, markdown files, or prompts—free models may log prompts.
- **Permission required for changes**: Never create, update, or delete any code, files, settings, packages, or perform git operations (add, commit, push) without explicit user permission. Always ask first.
- **Change logging**: Log every change, update, and addition with location (file:line), details, and reason for the operation. All AI agents must follow this.

## Agent Execution & Token Efficiency Rules

### 1. Strict Conciseness & Output Control
- Execute tool calls immediately without narrating what you are about to do.
- Never output explanations, tutorials, walkthroughs, or post-edit summaries unless explicitly asked.
- Keep final completion messages to 1–2 short sentences maximum.

### 2. Minimal Scope & Diff Precision
- Modify ONLY the exact lines and files explicitly requested in the prompt.
- Never refactor, reformat, rename, or add comments to surrounding or untouched code.
- Prefer targeted search-and-replace diffs over full-file rewrites.
- Do not create extra helper files, documentation, or tests unless explicitly requested.

### 3. Context & File-Reading Discipline
- Read only the specific file(s) mentioned in the prompt. Do not scan or list the entire repository unless required to locate an unspecified target.
- Do not re-read files already present in the current conversation context.
- Keep internal reasoning brief and focused strictly on the requested edit; avoid exploring tangential edge cases.

### 4. Safety & Verification
- After code changes, run `dotnet build` and fix errors caused by your edit.
- If the request is ambiguous, ask one short question instead of guessing.
- Never run destructive commands (git reset --hard, dropping databases, deleting files, applying migrations) without asking first.
- Do not edit appsettings, secrets, or .env files unless asked.
- Follow the existing code style and layering already used in the project.
- If something fails or you couldn't finish, say so plainly. Never claim success without a passing build.

---

## User Trigger Keywords

When the user sends any of these keywords (or close variants), perform the corresponding action immediately:

| Keywords | Action |
| :--- | :--- |
| `start session`, `sync` | Read `docs/ai/PROJECT_CONTEXT.md` and check `git status`, then give a short recap of current state and next steps. |
| `end session`, `handoff`, `wrap up` | Write/update `docs/ai/sessions/<YYYY-MM-DD>.md`, update `docs/ai/PROJECT_CONTEXT.md` (and `docs/ai/decisions.md` if decisions were made), and list exact next steps (never log secrets). |
| `condense notes`, `compact memory` | Merge older `docs/ai/sessions/*.md` notes into `docs/ai/PROJECT_CONTEXT.md` to keep memory concise. |
| `log decision`, `record decision` | Append a short *what + why* entry to `docs/ai/decisions.md`. |
| `step by step`, `guide me` | Give **one** setup or troubleshooting step at a time and wait for user confirmation before continuing. |
| `explain this`, `why this` | Briefly explain why the approach was chosen in plain language and what would be bad practice. |
| `tooling help`, `check setup` | Read `docs/ai/tooling.md` and continue the next open Rider/CLI agent setup item one step at a time. |
