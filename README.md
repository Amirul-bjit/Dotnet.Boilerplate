# EnterpriseBackend - .NET 9 Microservice Boilerplate

A production-ready .NET 9 microservice boilerplate with clean architecture, JWT authentication, Entity Framework Core, PostgreSQL, and comprehensive audit logging.

## 🏗️ Architecture Overview

This solution follows clean architecture principles with the following layers:

- **Domain**: Core entities, base types, and business rules
- **Application**: DTOs, interfaces, and business logic
- **Infrastructure**: Data access, repositories, and external concerns
- **WebAPI**: Controllers, middleware, and presentation layer

## 🚀 Features

### Core Features
- ✅ Clean Architecture (Domain → Application → Infrastructure → WebAPI)
- ✅ .NET 9 with minimal APIs and modern C# features
- ✅ Entity Framework Core with PostgreSQL
- ✅ JWT Bearer authentication integration
- ✅ Comprehensive audit logging with interceptors
- ✅ Soft delete with global query filters
- ✅ Global exception handling middleware
- ✅ Swagger/OpenAPI documentation
- ✅ CORS support

### Authentication & Security
- JWT token validation from external authentication server
- Automatic user ID extraction from JWT claims
- Authorization middleware for protected endpoints
- Configurable JWT validation parameters

### Data & Persistence
- PostgreSQL database with Entity Framework Core
- Automatic audit trail for all entities
- Soft delete functionality
- Repository pattern implementation
- Database migrations support

### Audit Logging
- Automatic logging of INSERT/UPDATE/DELETE operations
- JSON serialization of entity changes
- HTTP context information capture (URL, Method, Status Code)
- User identification from JWT claims

## 📦 Project Structure

```
src/
├── Domain/
│   ├── Common/
│   │   └── AuditableEntity.cs      # Base auditable entity
│   └── Entities/
│       ├── Todo.cs                 # Sample entity
│       └── AuditLog.cs             # Audit logging entity
├── Application/
│   ├── DTOs/
│   │   └── TodoDto.cs              # Data transfer objects
│   ├── Interfaces/
│   │   ├── IRepository.cs          # Repository interface
│   │   └── ITodoService.cs         # Service interface
│   └── Services/
│       └── TodoService.cs          # Business logic implementation
├── Infrastructure/
│   ├── Data/
│   │   └── ApplicationDbContext.cs # EF Core DbContext
│   ├── Interceptors/
│   │   └── AuditInterceptor.cs     # Audit logging interceptor
│   └── Repositories/
│       └── Repository.cs           # Generic repository implementation
└── WebAPI/
    ├── Controllers/
    │   ├── TodosController.cs      # Todo CRUD API
    │   └── HealthController.cs     # Health check endpoint
    ├── Middleware/
    │   ├── GlobalExceptionMiddleware.cs  # Global error handling
    │   └── JwtUserIdMiddleware.cs        # JWT user extraction
    └── Program.cs                  # Application startup
```

## 🔧 Getting Started

### Prerequisites
- .NET 9 SDK
- PostgreSQL database server
- Your authentication server issuing JWT tokens

### 1. Clone and Setup
```bash
git clone <your-repo-url>
cd EnterpriseBackend
```

### 2. Configure Database Connection
Update `appsettings.json` and `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=EnterpriseBackend;Username=postgres;Password=your_password"
  }
}
```

### 3. Configure JWT Authentication
Update JWT settings in `appsettings.json`:

```json
{
  "Jwt": {
    "Authority": "https://your-auth-server.com",
    "Audience": "enterprise-backend",
    "RequireHttpsMetadata": true,
    "SigningKey": "your-signing-key-if-not-using-authority",
    "Issuer": "https://your-auth-server.com"
  }
}
```

### 4. Database Migration
Create and apply the initial migration:

```bash
# Create initial migration
dotnet ef migrations add InitialCreate --project src/Infrastructure --startup-project src/WebAPI

# Apply migration to database
dotnet ef database update --project src/Infrastructure --startup-project src/WebAPI
```

### 5. Run the Application
```bash
dotnet run --project src/WebAPI
```

The API will be available at:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `https://localhost:5001/swagger`

## 📚 API Endpoints

### Health Check
- `GET /api/health` - Application health status

### Todo Management (Requires Authentication)
- `GET /api/todos` - List all todos
- `GET /api/todos/{id}` - Get specific todo
- `POST /api/todos` - Create new todo
- `PUT /api/todos/{id}` - Update todo
- `DELETE /api/todos/{id}` - Soft delete todo

### Authentication
All todo endpoints require a valid JWT token in the Authorization header:
```
Authorization: Bearer <your-jwt-token>
```

The JWT token must contain a user ID claim in one of these formats:
- `sub` (subject)
- `NameIdentifier`
- `userId`

## 🗃️ Database Schema

### Todos Table
```sql
CREATE TABLE "Todos" (
    "Id" uuid PRIMARY KEY,
    "Title" varchar(200) NOT NULL,
    "Description" varchar(1000),
    "CreatedBy" uuid NOT NULL,
    "CreatedAt" timestamp NOT NULL,
    "UpdatedBy" uuid,
    "UpdatedAt" timestamp,
    "DeletedBy" uuid,
    "DeletedAt" timestamp
);
```

### AuditLogs Table
```sql
CREATE TABLE "AuditLogs" (
    "Id" uuid PRIMARY KEY,
    "UserId" uuid,
    "EntityName" varchar(100) NOT NULL,
    "OperationType" varchar(50) NOT NULL,
    "Changes" text NOT NULL,
    "Url" varchar(500),
    "HttpMethod" varchar(10),
    "StatusCode" integer,
    "CreatedAt" timestamp NOT NULL
);
```

## 🔧 Configuration

### JWT Configuration Options
```json
{
  "Jwt": {
    "Authority": "https://your-auth-server.com",     // OIDC Authority URL
    "Audience": "enterprise-backend",                // Expected audience
    "RequireHttpsMetadata": true,                    // Require HTTPS for metadata
    "SigningKey": "your-signing-key",                // Alternative to Authority
    "Issuer": "https://your-auth-server.com"         // Expected issuer
  }
}
```

### Database Configuration
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=EnterpriseBackend;Username=postgres;Password=your_password;Port=5432"
  }
}
```

## 🏗️ Extending the Solution

### Adding New Entities
1. Create entity class inheriting from `AuditableEntity`
2. Add to `ApplicationDbContext`
3. Create repository interface and implementation
4. Add service layer
5. Create DTOs and controller
6. Generate and apply migration

### Custom Audit Requirements
Modify `AuditInterceptor.cs` to customize:
- Which operations to log
- Additional metadata to capture
- Custom serialization logic

## 🧪 Testing

### Manual Testing with Swagger
1. Start the application
2. Navigate to `/swagger`
3. Use the "Authorize" button to add your JWT token
4. Test the endpoints

### Sample cURL Commands
```bash
# Health check
curl -X GET http://localhost:5000/api/health

# Create todo (requires authentication)
curl -X POST http://localhost:5000/api/todos \
  -H "Authorization: Bearer <your-jwt-token>" \
  -H "Content-Type: application/json" \
  -d '{"title":"Sample Todo","description":"This is a test todo"}'

# Get all todos
curl -X GET http://localhost:5000/api/todos \
  -H "Authorization: Bearer <your-jwt-token>"
```

## 🔐 Security Considerations

- Always use HTTPS in production
- Store JWT signing keys securely
- Configure CORS appropriately for your environment
- Use environment variables for sensitive configuration
- Regularly rotate JWT signing keys
- Implement proper rate limiting
- Add input validation and sanitization

## 📝 Additional Notes

### Entity Framework Migrations
```bash
# Add new migration
dotnet ef migrations add MigrationName --project src/Infrastructure --startup-project src/WebAPI

# Remove last migration
dotnet ef migrations remove --project src/Infrastructure --startup-project src/WebAPI

# Update database
dotnet ef database update --project src/Infrastructure --startup-project src/WebAPI

# Generate SQL script
dotnet ef migrations script --project src/Infrastructure --startup-project src/WebAPI
```

### Docker Support (Optional)
Create `Dockerfile` for containerization:
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/WebAPI/EnterpriseBackend.WebAPI.csproj", "src/WebAPI/"]
COPY ["src/Infrastructure/EnterpriseBackend.Infrastructure.csproj", "src/Infrastructure/"]
COPY ["src/Application/EnterpriseBackend.Application.csproj", "src/Application/"]
COPY ["src/Domain/EnterpriseBackend.Domain.csproj", "src/Domain/"]
RUN dotnet restore "src/WebAPI/EnterpriseBackend.WebAPI.csproj"
COPY . .
WORKDIR "/src/src/WebAPI"
RUN dotnet build "EnterpriseBackend.WebAPI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "EnterpriseBackend.WebAPI.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EnterpriseBackend.WebAPI.dll"]
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.