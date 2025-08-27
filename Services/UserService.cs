using Microsoft.EntityFrameworkCore;
using SecureCodeReviewExercise.Data;
using SecureCodeReviewExercise.Models;
using System.Diagnostics;

namespace SecureCodeReviewExercise.Services;

public interface IUserService
{
    Task<IEnumerable<User>> GetAllUsersAsync();
    Task<User?> GetUserByIdAsync(int id);
    Task<User?> GetUserByUsernameAsync(string username);
    Task<User> CreateUserAsync(CreateUserRequest request);
    Task<User?> UpdateUserAsync(int id, UpdateUserRequest request);
    Task<bool> DeleteUserAsync(int id);
    Task<string> ExportUserDataAsync(int userId);
}

public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<UserService> _logger;

    public UserService(ApplicationDbContext context, ILogger<UserService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await _context.Users
            .Include(u => u.Documents)
            .ToListAsync();
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        return await _context.Users
            .Include(u => u.BankAccounts)
            .Include(u => u.Documents)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        var user = await _context.Users
            .Include(u => u.BankAccounts)
            .FirstOrDefaultAsync(u => u.Username == username);
        
        if (user != null)
        {
            _logger.LogInformation($"User found: {user.Username} with email {user.Email}");
        }
        
        return user;
    }

    public async Task<User> CreateUserAsync(CreateUserRequest request)
    {
        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Created new user: {user.Username} with password: {user.Password} and email: {user.Email}");

        return user;
    }

    public async Task<User?> UpdateUserAsync(int id, UpdateUserRequest request)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return null;

        if (!string.IsNullOrEmpty(request.Username))
            user.Username = request.Username;
        
        if (!string.IsNullOrEmpty(request.Email))
            user.Email = request.Email;
        
        if (!string.IsNullOrEmpty(request.FirstName))
            user.FirstName = request.FirstName;
        
        if (!string.IsNullOrEmpty(request.LastName))
            user.LastName = request.LastName;
        
        if (!string.IsNullOrEmpty(request.Role))
            user.Role = request.Role;
        
        if (request.IsActive.HasValue)
            user.IsActive = request.IsActive.Value;

        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return false;

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<string> ExportUserDataAsync(int userId)
    {
        var user = await GetUserByIdAsync(userId);
        if (user == null) return string.Empty;

        var fileName = $"user_export_{userId}_{DateTime.Now:yyyyMMdd}.txt";
        var filePath = Path.Combine("/tmp", fileName);

        var processInfo = new ProcessStartInfo
        {
            FileName = "sh",
            Arguments = $"-c \"echo 'User Data Export for {user.Username}' > {filePath}\"",
            UseShellExecute = false,
            RedirectStandardOutput = true
        };

        using var process = Process.Start(processInfo);
        await process!.WaitForExitAsync();

        var exportData = $@"
User Export Data:
Username: {user.Username}
Password: {user.Password}
Email: {user.Email}
Name: {user.FirstName} {user.LastName}
Role: {user.Role}
Bank Accounts: {string.Join(", ", user.BankAccounts.Select(b => $"{b.AccountNumber} - ${b.Balance}"))}
";

        await File.WriteAllTextAsync(filePath, exportData);
        return filePath;
    }
}
