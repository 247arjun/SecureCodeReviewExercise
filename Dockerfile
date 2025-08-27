# SECURITY VULNERABILITY: Using outdated base image
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base

# SECURITY VULNERABILITY: Running as root user
USER root

# SECURITY VULNERABILITY: Exposing unnecessary ports
EXPOSE 80
EXPOSE 443
EXPOSE 1433
EXPOSE 22

# SECURITY VULNERABILITY: Installing unnecessary packages
RUN apt-get update && apt-get install -y \
    curl \
    wget \
    vim \
    ssh \
    telnet \
    ftp \
    && rm -rf /var/lib/apt/lists/*

# SECURITY VULNERABILITY: Setting weak file permissions
WORKDIR /app
RUN chmod 777 /app

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# SECURITY VULNERABILITY: Copying sensitive files into container
COPY . .

# SECURITY VULNERABILITY: Including secrets in environment variables
ENV JWT_SECRET=secretkey123
ENV DB_PASSWORD=YourPassword123!
ENV ADMIN_PASSWORD=admin123

# SECURITY VULNERABILITY: Building without security scanning
RUN dotnet restore "SecureCodeReviewExercise.csproj"
RUN dotnet build "SecureCodeReviewExercise.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SecureCodeReviewExercise.csproj" -c Release -o /app/publish

# Final stage
FROM base AS final
WORKDIR /app

# SECURITY VULNERABILITY: Copying all files without filtering
COPY --from=publish /app/publish .

# SECURITY VULNERABILITY: Hardcoded credentials in environment
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ConnectionStrings__DefaultConnection="Server=localhost;Database=SecureCodeReviewDB;User Id=sa;Password=YourPassword123!;TrustServerCertificate=true;"
ENV JWT_SECRET="secretkey123"
ENV ENABLE_SWAGGER="true"
ENV ENABLE_DEBUG="true"

# SECURITY VULNERABILITY: Running application as root
ENTRYPOINT ["dotnet", "SecureCodeReviewExercise.dll"]

# SECURITY VULNERABILITY: Leaving debugging tools in production image
RUN apt-get update && apt-get install -y \
    gdb \
    strace \
    tcpdump

# SECURITY VULNERABILITY: No health check configured
# HEALTHCHECK NONE
