# BIC Insurance API

RESTful backend built with **ASP.NET Core 8** and **Entity Framework Core** for an online insurance storefront (paired with an Angular frontend). It covers insurance product catalog browsing, category navigation, JSON-backed static CMS pages with file-watched memory caching, JWT authentication with refresh tokens, shopping cart management, and transactional order checkout.

## Tech Stack

- **Runtime & Framework:** .NET 8, ASP.NET Core Web API
- **Database & ORM:** SQL Server 2022, Entity Framework Core 9 (Code-First Migrations)
- **Authentication & Security:** JWT Bearer (`HMAC-SHA512`), Refresh Token rotation, ASP.NET Core `IPasswordHasher<User>` (PBKDF2), per-resource ownership checks (anti-IDOR)
- **Caching & Seeding:** `IMemoryCache` with `PhysicalFileProvider` change tokens, `CsvHelper` startup database seeder
- **API Documentation & Error Handling:** Swashbuckle OpenAPI / Swagger UI, RFC 7807 `ProblemDetails` via `IExceptionHandler`
- **Containerization:** Multi-stage Alpine `Dockerfile` and `compose.yml`

## Architecture & Project Structure

Requests flow through a layered pipeline with thin controllers delegating business logic and persistence to interface-backed services:

```text
HTTP Request
   │
   ▼
Middleware Pipeline (Program.cs)
   ├── GlobalExceptionHandler (IExceptionHandler -> ProblemDetails)
   ├── CORS Policy
   ├── JWT Authentication & Role Authorization
   └── Health Checks (/health) / Controllers
   │
   ▼
Controller (Controller/*.cs)  ──► Validates Request DTOs
   │
   ▼
Service Layer (Service/Interfaces/I*Service.cs -> Service/*Service.cs)
   │
   ├── ApplicationDbContext (EF Core -> SQL Server 2022)
   └── IMemoryCache + File Watcher (Data/StaticPagesData.json)
```

### Directory Layout

```text
BIC be/
├── Configuration/        # Strongly-typed AppSettings options with startup validation
├── Controller/           # Thin HTTP endpoints (Auth, Cart, Categories, Orders, Pages, Products, User)
├── Data/                 # EF Core ApplicationDbContext and StaticPagesData.json
├── Dtos/                 # Request/Response DTOs with DataAnnotations validation
├── Extensions/           # Modular DI registration and ClaimsPrincipal claim helpers
├── Middleware/           # GlobalExceptionHandler mapping exceptions to ProblemDetails
├── Migrations/           # EF Core schema migrations for SQL Server
├── Models/               # Database entities and CSV import models
├── Properties/           # Local launch profiles (launchSettings.json)
├── Seed/                 # Initial CSV datasets (11 categories, 42 products, sample users)
├── Service/
│   ├── Interfaces/       # Service contracts (IAuthService, ICartService, IOrderService, ...)
│   └── ...               # Service implementations & DatabaseSeederService
├── compose.yml           # SQL Server 2022 + ASP.NET Core 8 backend stack
├── Dockerfile            # Multi-stage SDK build -> Alpine ASP.NET runtime
└── Program.cs            # Host setup, DI validation, middleware pipeline, startup seeding
```

### Key Engineering Practices

- **Thin Controllers & Interface-Driven DI:** Every controller depends only on `I*Service` interfaces. DI scopes and service graphs are validated on startup (`ValidateScopes`, `ValidateOnBuild`, and `ValidateOnStart` for `AppSettings`).
- **Transactional Checkout & Shared Order Logic:** `CartService` delegates order creation to `IOrderService.AddOrderFromCartItem` inside a database transaction (`BeginTransactionAsync`) so order insertion and cart-item removal commit atomically.
- **Resource Ownership Enforcement:** `CartService` and `UserService` verify the caller's JWT `"Id"` claim against the target resource owner (with `Admin` role override), preventing IDOR across user carts and profiles.
- **Read Optimization:** Read-only EF Core queries use `.AsNoTracking()`, and static page lookups read from `IMemoryCache` with a `PhysicalFileProvider` watch token that invalidates the cache automatically on file edits.

## Getting Started

### Option 1: Full Stack with Docker Compose

Run both SQL Server 2022 and the .NET 8 API in containers. On first boot, the backend waits for SQL Server to pass its health check, applies all EF Core migrations, and seeds the database from `Seed/*.csv`.

1. (Optional) Copy `.env.example` to `.env` if you want to customize ports, database password, or JWT secret:

   ```bash
   cp .env.example .env
   ```

2. Build and start the stack:

   ```bash
   docker compose up -d --build
   ```

3. Verify the API is ready:

   ```bash
   curl http://localhost:8080/health
   # Healthy
   ```

4. Stop and remove containers (add `-v` to also reset the database volume):

   ```bash
   docker compose down
   ```

### Option 2: Local .NET 8 SDK + Containerized SQL Server

1. Start only the SQL Server container (exposed on `localhost,1434` by default):

   ```bash
   docker compose up -d db
   ```

2. Run the API locally in `Development` mode (`appsettings.Development.json` is pre-configured to connect to `localhost,1434`):

   ```bash
   dotnet run
   ```

3. Open Swagger UI at `http://localhost:5098/swagger`.

## Configuration Reference

All secrets in `appsettings.json` and `appsettings.Production.json` are intentionally blank and supplied via environment variables (or `appsettings.Development.json` for local development):

| Variable | Description | Default in `compose.yml` |
| :--- | :--- | :--- |
| `ConnectionStrings__DefaultConnection` | SQL Server connection string | Built from `DB_NAME` & `SA_PASSWORD` |
| `AppSettings__Token` | HMAC-SHA512 signing key (min 64 chars) | `${JWT_SECRET}` |
| `AppSettings__Issuer` | Expected JWT `iss` claim | `BIC-API` (Production) |
| `AppSettings__Audience` | Expected JWT `aud` claim | `BIC-Client` (Production) |
| `Cors__AllowedOrigins__0` | Allowed frontend origin(s) | `http://localhost:4200` (Dev) |
| `Database__EnableAutoMigrationAndSeed` | Apply migrations & seed CSVs on boot | `true` |

## API Endpoints

| Resource | Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- | :--- |
| Health | `GET` | `/health` | Public | Container & process health check |
| Auth | `POST` | `/Auth/register` | Public | Register a new user (`User` role) |
| Auth | `POST` | `/Auth/login` | Public | Authenticate and issue access + refresh tokens |
| Auth | `POST` | `/Auth/refresh-token` | Public | Rotate refresh token and issue new JWT |
| Auth | `GET` | `/Auth` | User | Verify valid authenticated JWT |
| Auth | `GET` | `/Auth/admin-only` | Admin | Verify `Admin` role authorization |
| Products | `GET` | `/Products` | Public | List all insurance products |
| Products | `GET` | `/Products/{slug}` | Public | Fetch single product details by slug |
| Categories | `GET` | `/Categories` | Public | List all categories |
| Categories | `GET` | `/Categories/{id}` | Public | Get category by ID |
| Categories | `GET` | `/Categories/{id}/products` | Public | List product summaries (`id`, `title`, `slug`) in a category |
| Categories | `GET` | `/Categories/ca-nhan` | Public | Personal insurance navigation tree (`p_id = 0`) |
| Categories | `GET` | `/Categories/doanh-nghiep` | Public | Business insurance navigation tree (`p_id = 1`) |
| Orders | `POST` | `/Orders` | Public | Create an insurance order |
| Orders | `GET` | `/Orders/{id}` | Public | Retrieve order details by ID |
| Cart | `POST` | `/Cart/create` | User | Get existing cart or create one for `userId` |
| Cart | `GET` | `/Cart/{userId}` | Owner / Admin | Get user's cart with items |
| Cart | `POST` | `/Cart/{cartId}/items` | Owner / Admin | Add an insurance item to the cart |
| Cart | `GET` | `/Cart/items/{cartItemId}` | Owner / Admin | Get a single cart item |
| Cart | `PUT` | `/Cart/items/{cartItemId}` | Owner / Admin | Update buyer/receiver details on a cart item |
| Cart | `DELETE` | `/Cart/items/{cartItemId}` | Owner / Admin | Remove an item from the cart |
| Cart | `POST` | `/Cart/items/{cartItemId}/checkout` | Owner / Admin | Transactionally convert cart item into an order |
| Pages | `GET` | `/Pages/{pageName}` | Public | Read cached static CMS page content |
| Pages | `GET` | `/Pages` | Admin | List all static CMS pages |
| Pages | `POST` | `/Pages/{pageName}` | Admin | Update static CMS page JSON and invalidate cache |
| User | `POST` | `/User/change-info/{id}` | Owner / Admin | Update profile info (and optional new password) |
