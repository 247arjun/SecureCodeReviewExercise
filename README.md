# Secure Code Review Exercise

## ⚠️ SECURITY WARNING ⚠️

**This application contains intentional security vulnerabilities for educational and interview purposes. DO NOT deploy this to production environments or use for real applications.**

## Overview

This ASP.NET Core web application is designed for security engineering interviews to assess code review skills. The application simulates a banking/financial management system that candidates should analyze for potential security issues.

## Application Features

- **User Management**: Registration, authentication, and profile management
- **Banking System**: Account creation, balance management, and fund transfers  
- **Document Management**: File upload, storage, and retrieval
- **Authentication**: JWT-based authentication system
- **API Documentation**: Swagger/OpenAPI integration

## Architecture

```
SecureCodeReviewExercise/
├── Controllers/          # API Controllers 
│   ├── AuthController.cs
│   ├── UsersController.cs
│   ├── BankAccountsController.cs
│   └── DocumentsController.cs
├── Models/              # Data models and DTOs
│   ├── User.cs
│   ├── BankAccount.cs
│   ├── Document.cs
│   └── DTOs.cs
├── Services/            # Business logic layer
│   ├── AuthService.cs
│   └── UserService.cs
├── Data/                # Entity Framework DbContext
│   └── ApplicationDbContext.cs
├── Config/              # Configuration files
├── Scripts/             # Database initialization scripts
└── Program.cs           # Application startup configuration
```

## Interview Instructions

**For Candidates:** Review this codebase as you would during a security-focused code review. Look for potential security issues, architectural concerns, and implementation vulnerabilities. Be prepared to discuss your findings and proposed remediation approaches.

## Technology Stack

- **Framework**: ASP.NET Core 8.0
- **Database**: SQLite (for local development) with Entity Framework Core
- **Authentication**: JWT Bearer tokens
- **Documentation**: Swagger/OpenAPI 3.0
- **Container**: Docker support included

## Security Vulnerability Categories

This application contains intentional vulnerabilities across multiple categories:

1. Authentication & Authorization
2. Input Validation & Injection
3. Cross-Site Scripting (XSS)
4. Server-Side Request Forgery (SSRF)
5. Cross-Site Request Forgery (CSRF)
6. Business Logic Security


## Getting Started

### Prerequisites
- .NET 8.0 SDK
- Entity Framework Core Tools (`dotnet tool install --global dotnet-ef`)

### Quick Start

1. **Clone and navigate to the project:**
   ```bash
   git clone <repository-url>
   cd SecureCodeReviewExercise
   ```

2. **Setup the database:**
   ```bash
   dotnet ef database update
   ```

3. **Build and run:**
   ```bash
   dotnet build
   dotnet run
   ```

4. **Access the application:**
   - API: http://localhost:5047
   - Swagger UI: http://localhost:5047/swagger
   - Demo Page: http://localhost:5047/vulnerable-demo.html

### Using Docker (Alternative)

1. **Build and run with Docker Compose:**
   ```bash
   docker-compose up -d
   ```

   This will run the application with SQL Server on port 5000.

## API Endpoints

### Authentication
- `POST /api/auth/login` - User login
- `POST /api/auth/validate` - Token validation

### User Management  
- `GET /api/users` - List all users
- `GET /api/users/{id}` - Get user by ID
- `POST /api/users` - Create new user
- `PUT /api/users/{id}` - Update user
- `DELETE /api/users/{id}` - Delete user
- `GET /api/users/{id}/export` - Export user data
- `GET /api/users/search` - Search single user
- `GET /api/users/search-all` - Search users (XSS vulnerable)
- `POST /api/users/{id}/comments` - Add comment (Stored XSS)
- `GET /api/users/{id}/comments` - View comments (XSS vulnerable)
- `POST /api/users/{id}/avatar` - Update avatar (SSRF vulnerable)
- `POST /api/users/validate-webhook` - Webhook validation (SSRF)

### Banking
- `GET /api/bankaccounts` - List bank accounts
- `POST /api/bankaccounts` - Create bank account
- `POST /api/bankaccounts/{id}/transfer` - Transfer funds
- `GET /api/bankaccounts/{id}/statement` - Get account statement
- `POST /api/bankaccounts/auto-transfer` - Auto transfer (CSRF vulnerable)

### Document Management
- `POST /api/documents/upload` - Upload document
- `GET /api/documents/{id}` - Get document info
- `GET /api/documents/{id}/download` - Download document

### Test Credentials

**Admin User:**
- Username: `admin`
- Password: `admin123`

**Regular User:**
- Username: `testuser`  
- Password: `password`

### Vulnerability Demonstration

A vulnerability demonstration page is available at:
- **URL**: `http://localhost:5047/vulnerable-demo.html`

This interactive page demonstrates various web application security concepts.

⚠️ **Warning**: The demo page is for educational purposes only. Use only in isolated environments.

## Contributing

This is an educational project. If you find additional security issues or have suggestions for improvement, please consider contributing:

1. Fork the repository
2. Create a feature branch  
3. Submit a pull request with detailed explanations

## Legal Disclaimer

This application is intended solely for educational and training purposes. The vulnerabilities are intentional and for learning only. Do not use this code in production environments or as a basis for real applications.

## License

This project is released under the MIT License. See LICENSE file for details.

---

*Last Updated: August 2025*
*Version: 1.0*
