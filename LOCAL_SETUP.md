# Local Development Setup

## Prerequisites

To run this application locally, you'll need:

1. **.NET 8.0 SDK** - Download from [Microsoft](https://dotnet.microsoft.com/download/dotnet/8.0)
2. **Entity Framework Core Tools** - For database management

## Quick Start (SQLite - No External Dependencies)

This application now uses SQLite for local development, making setup much simpler:

```bash
# Clone the repository
git clone <your-repo-url>
cd SecureCodeReviewExercise

# Install EF Core tools (if not already installed)
dotnet tool install --global dotnet-ef

# Restore packages
dotnet restore

# Create and apply database migrations
dotnet ef database update

# Build and run the application
dotnet build
dotnet run

# The application will be available at:
# - API: http://localhost:5047
# - Swagger UI: http://localhost:5047/swagger
# - Vulnerable Demo: http://localhost:5047/vulnerable-demo.html
```

## Alternative: Docker Setup

### Option 1: Full Application with Docker Compose
```bash
# Run the entire application stack
docker-compose up -d

# The application will be available at:
# - API: http://localhost:5000
# - Swagger UI: http://localhost:5000/swagger
# - Vulnerable Demo: http://localhost:5000/vulnerable-demo.html
```
## Manual Database Setup (Advanced)

If you prefer to manage the database manually:

```bash
# Create a new migration (if you modify models)
dotnet ef migrations add MigrationName

# Apply migrations to database
dotnet ef database update

# Remove last migration (if needed)
dotnet ef migrations remove
```

## Test Credentials

Use these credentials to test the application:

**Admin User:**
- Username: `admin`
- Password: `admin123`

**Regular User:**
- Username: `testuser`
- Password: `password`

## API Testing

### Using Swagger UI
1. Navigate to http://localhost:5047/swagger
2. Click "Authorize" and use the login endpoint to get a JWT token
3. Use the token to access protected endpoints

### Using curl
```bash
# Login to get token
curl -X POST http://localhost:5047/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"admin123"}'

# Use token for authenticated requests
curl -X GET http://localhost:5047/api/users \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

## Vulnerability Testing

### XSS Testing
```bash
# Test reflected XSS
curl "http://localhost:5047/api/users/search-all?query=<script>alert('XSS')</script>"

# Test stored XSS via comments
curl -X POST http://localhost:5047/api/users/1/comments \
  -H "Content-Type: application/json" \
  -d '{"author":"Attacker","content":"<img src=x onerror=alert(\"Stored XSS\")>"}'
```

### SSRF Testing
```bash
# Test avatar SSRF (try internal URLs)
curl -X POST http://localhost:5047/api/users/1/avatar \
  -H "Content-Type: application/json" \
  -d '{"avatarUrl":"http://localhost:5047/api/users/debug"}'

# Test webhook SSRF
curl -X POST http://localhost:5047/api/users/validate-webhook \
  -H "Content-Type: application/json" \
  -d '{"webhookUrl":"http://169.254.169.254/metadata/"}'
```

### CSRF Testing
```bash
# Test auto-transfer (CSRF vulnerable)
curl "http://localhost:5047/api/bankaccounts/auto-transfer?fromAccountId=1&toAccountId=2&amount=100"
```

## Database Information

- **Database Type**: SQLite (for local development)
- **Database File**: `SecureCodeReview.db` (created automatically)
- **Location**: Root directory of the project
- **Seed Data**: Pre-populated with test users and bank accounts

## Troubleshooting

### EF Core Tools Issues
```bash
# Install or update EF Core tools
dotnet tool install --global dotnet-ef
dotnet tool update --global dotnet-ef

# Add tools to PATH (if needed)
export PATH="$PATH:$HOME/.dotnet/tools"
```

### Port Already in Use
The application runs on port 5047 by default. If busy, you can specify a different port:
```bash
dotnet run --urls="http://localhost:5048"
```

### Database Issues
```bash
# Reset database (deletes all data)
rm SecureCodeReview.db
dotnet ef database update

# Check migration status
dotnet ef migrations list
```

### Docker Issues (if using Docker option)
```bash
# Check if containers are running
docker ps

# Check logs if containers fail to start
docker-compose logs

# Reset everything
docker-compose down -v
docker-compose up -d
```

## Security Warning

⚠️ **IMPORTANT**: This application contains intentional security vulnerabilities for educational purposes. Never deploy this to production or expose it to public networks!
