<!-- Use this file to provide workspace-specific custom instructions to Copilot. For more details, visit https://code.visualstudio.com/docs/copilot/copilot-customization#_use-a-githubcopilotinstructionsmd-file -->

This is a Secure Code Review Exercise project - an ASP.NET Core web application with intentional security vulnerabilities for interview purposes.

## Project Context
- **Purpose**: Security engineering manager interview exercise
- **Framework**: ASP.NET Core 8.0 Web API
- **Database**: Entity Framework Core with SQL Server
- **Authentication**: JWT Bearer tokens (intentionally misconfigured)
- **Features**: User management, banking operations, document handling

## Architecture Overview
```
Controllers/     # API endpoints with security flaws
├── AuthController.cs          # Authentication with SQL injection
├── UsersController.cs         # User management with authorization bypasses  
├── BankAccountsController.cs  # Banking with business logic flaws
└── DocumentsController.cs     # File handling with path traversal

Models/          # Data models
├── User.cs                    # Plain text password storage
├── BankAccount.cs            # Sensitive financial data
├── Document.cs               # File metadata
└── DTOs.cs                   # Request/response objects

Services/        # Business logic with vulnerabilities
├── AuthService.cs            # Weak authentication implementation
└── UserService.cs            # Authorization bypasses and data exposure

Data/            # Database context and configuration
└── ApplicationDbContext.cs   # EF Core context with seed data
```

## Security Vulnerability Categories
This codebase contains intentional security flaws across multiple categories:

### Authentication & Authorization
- Plain text password storage and comparison
- Hardcoded JWT secrets and weak configuration
- Missing authorization checks on sensitive endpoints
- SQL injection in authentication queries
- Privilege escalation opportunities

### Input Validation & Injection
- SQL injection vulnerabilities in multiple locations
- Command injection in data export functionality
- Path traversal in file operations
- Insufficient input sanitization
- Missing file upload validation

### Sensitive Data Exposure
- Credentials stored in configuration files
- Sensitive data logged inappropriately
- Information disclosure in error messages
- Debug information exposed in production
- Passwords and tokens in API responses

### Business Logic Security
- Race conditions in financial transactions
- Insecure direct object references
- Missing transaction isolation
- Inadequate audit trails
- No fraud detection or rate limiting

### Configuration & Infrastructure
- Overly permissive CORS policy
- Missing security headers
- Swagger enabled in production
- Container security misconfigurations
- Database permissions too broad

## Key Files for Security Review

**Critical Security Issues:**
- `Services/AuthService.cs` - SQL injection, weak JWT, password handling
- `Controllers/UsersController.cs` - Authorization bypasses, debug endpoints
- `Controllers/BankAccountsController.cs` - Race conditions, missing access controls
- `Program.cs` - Security misconfigurations, debug settings
- `appsettings.json` - Hardcoded secrets and credentials

**Configuration Security:**
- `.env` - Environment variables with secrets
- `Config/web.config` - XML configuration with vulnerabilities  
- `docker-compose.yml` - Container security issues
- `Scripts/InitDatabase.sql` - Database security problems

## Interview Usage
- **Target Audience**: Security engineering manager candidates
- **Duration**: 15-20 minute code review exercise
- **Assessment**: Systematic security analysis approach
- **Documentation**: See `INTERVIEW_GUIDE.md` and `SECURITY_CHECKLIST.md`

## Development Guidelines
- **Never deploy to production** - Contains intentional vulnerabilities
- **Educational purpose only** - For security training and assessment
- **Comprehensive coverage** - Multiple vulnerability categories represented
- **Realistic scenarios** - Business logic flaws in financial context

## Build and Run
```bash
# Build the application
dotnet build

# Run the application  
dotnet run

# Access Swagger UI
# http://localhost:5000/swagger
```

## Test Credentials
- **Admin**: username=`admin`, password=`admin123`
- **User**: username=`testuser`, password=`password`

**Warning**: These are intentionally weak credentials for demonstration purposes.
