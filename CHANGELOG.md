# Changelog

## Version 1.1 - August 2025

### Database Migration to SQLite
- **Changed from SQL Server to SQLite** for easier local development
- **Updated connection strings** in `appsettings.json`
- **Added Microsoft.EntityFrameworkCore.Sqlite** package dependency
- **Clean migration structure** with single `InitialCreate` migration

### Application Configuration Updates
- **Fixed port configuration**: Application now runs on `localhost:5047`
- **Resolved Swagger routing conflicts**: Changed duplicate `/search` endpoints
- **Fixed HTTP header encoding issues** in debug middleware
- **Updated Program.cs** to include HttpClient service for SSRF vulnerabilities

### Documentation Updates
- **Updated LOCAL_SETUP.md**: Simplified setup process, removed SQL Server dependencies
- **Updated README.md**: Corrected URLs, technology stack, and setup instructions
- **Fixed all documentation** to reflect new port (5047) and SQLite usage

### Build and Runtime Fixes
- **Added Entity Framework Core Design** package for migration tools
- **Fixed seed data issues** by using static DateTime values instead of `DateTime.UtcNow`
- **Cleaned up build artifacts**: Removed bin/, obj/, and temporary files
- **Streamlined migration history** to single clean initial migration

### Repository Cleanup
- **Removed duplicate migrations** from debugging phase
- **Cleaned build artifacts** and temporary files
- **Updated all references** to use correct ports and database configuration
- **Maintained .solutions/ folder** structure from previous version

## Version 1.0 - August 2025

### Repository Structure Changes
- **Added `.solutions/` folder**: Contains interviewer materials (INTERVIEW_GUIDE.md, SECURITY_CHECKLIST.md)
- **Updated `.gitignore`**: Added `.solutions/` folder to prevent accidental commits
- **Created `.solutions/README.md`**: Instructions for interviewers

### Code Cleanup
- **Removed all `// SECURITY VULNERABILITY:` comments** from source code
- **Maintained functional vulnerabilities** while removing obvious hints
- **Preserved build integrity** - application compiles without errors

### Documentation Updates
- **README.md**: Removed detailed vulnerability listings and assessment criteria
- **Simplified public documentation** to focus on setup and basic usage
- **Moved sensitive materials** to `.solutions/` folder

### Solution Files (.solutions/ folder)
- **SECURITY_CHECKLIST.md**: Enhanced with actual code snippets and line numbers
- **INTERVIEW_GUIDE.md**: Complete assessment rubric and interview structure
- **README.md**: Usage instructions for interview materials

### Quality Improvements
- Added comprehensive `.gitignore` entry for solutions folder
- Maintained all functional vulnerabilities without obvious markers
- Preserved educational value while removing spoilers
- Application remains fully buildable and testable

## Purpose

This cleanup makes the repository suitable for:
- Public GitHub hosting for interview candidates
- Self-service code review exercises
- University security courses
- Training workshops

While maintaining separate solution materials for:
- Interview panel members
- Security trainers
- Educational instructors
