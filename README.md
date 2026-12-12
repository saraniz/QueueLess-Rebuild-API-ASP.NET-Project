# QueueLess Rebuild

QueueLess is an ASP.NET Core Web API for managing queue ticketing, services, and user authentication.

## Project Structure

```
QueueLess Rebuild/
├── Controllers/              # API controllers handling HTTP requests
│   ├── AdminController.cs    # Admin-only endpoints (users, staff, roles, status)
│   ├── AuthController.cs     # Authentication endpoints (register, login, profile)
│   ├── QueueTicketController.cs  # Queue ticket CRUD endpoints
│   ├── ServiceController.cs  # Service CRUD endpoints
│   └── TestController.cs     # Test controller
├── Data/                     # Data access layer
│   └── QueueLessDbContext.cs # EF Core DbContext with Users, Services, QueueTickets DbSets
├── DTOs/                     # Data Transfer Objects
│   ├── Auth/                 # Authentication DTOs (register, login, responses)
│   ├── Service/              # Service DTOs (ServiceDto, CreateServiceDto, UpdateServiceDto)
│   └── QueueTicket/          # Queue ticket DTOs (QueueTicketDto, CreateQueueTicketDto, ...)
├── Models/                   # Entity models
│   ├── User.cs               # User entity with UserRoles enum
│   ├── Service.cs            # Service entity
│   └── QueueTicket.cs        # QueueTicket entity with Status enum
├── Services/                 # Business logic layer
│   ├── AuthServices.cs       # Authentication service (register, login, profile, JWT)
│   ├── ServiceService.cs     # Service business logic (implements IServiceService)
│   ├── QueueTicketService.cs # Queue ticket business logic (implements IQueueTicketService)
│   └── Interfaces/
│       └── IAuthService.cs   # Authentication service interface contract
│   ├── IServiceService.cs    # Service interface contract
│   └── IQueueTicketService.cs # Queue ticket interface contract
├── Program.cs                # Application entry point, service registration, middleware
├── appsettings.json          # Application configuration
└── QueueLess Rebuild.csproj  # Project file (targets .NET 10)
```

## Technologies

- **ASP.NET Core** (Web API) — .NET 10
- **Entity Framework Core** with SQLite — data access
- **ASP.NET Core Identity** — password hashing (`IPasswordHasher<User>`)
- **JWT** — authentication tokens
- **Dependency Injection** — scoped service registration

## Setup

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)

### Run the application

```bash
dotnet run
```

The API will be available at `http://localhost:5000` (or the port shown in the console).

OpenAPI/Swagger documentation is available at `/openapi/v1.json` in Development.

## Database

The project uses **SQLite** with Entity Framework Core. The connection string is named `DefaultConnection` and should be configured in `appsettings.json` or via User Secrets.

To create the database and apply migrations:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## API Endpoints

### Authentication

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/auth/register` | Register a new user | No |
| POST | `/api/auth/login` | Log in and receive a JWT token | No |
| GET | `/api/auth/profile` | Get the current user's profile | Yes (Bearer token) |

### Services

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/service` | Get all services | Yes |
| GET | `/api/service/{id}` | Get a service by ID | Yes |
| POST | `/api/service` | Create a new service | Yes |
| PUT | `/api/service/{id}` | Update a service | Yes |
| DELETE | `/api/service/{id}` | Delete a service | Yes |

### Queue Tickets

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/queueticket` | Get all tickets | Yes |
| GET | `/api/queueticket/{id}` | Get a ticket by ID | Yes |
| POST | `/api/queueticket` | Create a new ticket | Yes |
| PUT | `/api/queueticket/{id}/status` | Update ticket status | Yes |
| DELETE | `/api/queueticket/{id}` | Delete a ticket | Yes |

### Admin

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/admin/users` | Get all users | Yes (Admin role) |
| POST | `/api/admin/staff` | Create staff | Yes (Admin role) |
| PUT | `/api/admin/users/{id}/role` | Update user role | Yes (Admin role) |
| PUT | `/api/admin/users/{id}/status` | Update user status | Yes (Admin role) |

## Authentication

The API uses JWT Bearer authentication. After logging in via `POST /api/auth/login`, include the token in the `Authorization` header:

```
Authorization: Bearer <your-jwt-token>
```

The `AdminController` endpoints additionally require the `Admin` role.

## Models

### User
- `Id` (int) — primary key
- `FullName` (string, required)
- `Email` (string, required)
- `PasswordHash` (string)
- `Role` (UserRoles: Customer, Staff, Admin)
- `IsActive` (bool)
- `CreatedAt` (DateTime)

### Service
- `Id` (int) — primary key
- `ServiceName` (string, required)
- `Description` (string)
- `IsActive` (bool)
- `CreatedAt` (DateTime)

### QueueTicket
- `TicketId` (int) — primary key
- `TicketNum` (string, required)
- `UserId` (int) — foreign key to User
- `ServiceId` (int) — foreign key to Service
- `TicketStatus` (Status: Waiting, Serving, Completed, Cancelled)
- `CreatedAt` (DateTime)
- `CalledAt` (DateTime?, optional)
- `CompletedAt` (DateTime?, optional)

## Notes

See the `Note/` folder for documentation on EF Core foreign key conventions and naming.
