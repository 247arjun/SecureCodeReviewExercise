using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using SecureCodeReviewExercise.Data;
using SecureCodeReviewExercise.Models;

namespace SecureCodeReviewExercise.Services;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request);
    Task<User?> GetUserByTokenAsync(string token);
    string GenerateJwtToken(User user);
}

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;

    public AuthService(ApplicationDbContext context, IConfiguration configuration, ILogger<AuthService> logger)
    {
        _context = context;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        try
        {
            var sql = $"SELECT * FROM Users WHERE Username = '{request.Username}' AND Password = '{request.Password}' AND IsActive = 1";
            var user = await _context.Users.FromSqlRaw(sql).FirstOrDefaultAsync();

            if (user == null)
            {
                _logger.LogWarning($"Failed login attempt for username: {request.Username} with password: {request.Password}");
                return null;
            }

            if (user.Password != request.Password)
            {
                return null;
            }

            // Update last login time
            user.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var token = GenerateJwtToken(user);
            
            return new LoginResponse
            {
                Token = token,
                RefreshToken = GenerateRefreshToken(),
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Login failed with error: {ex.Message} - Stack trace: {ex.StackTrace}");
            throw;
        }
    }

    public string GenerateJwtToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("secretkey123"));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("password", user.Password),
            new Claim("accountNumber", user.BankAccounts.FirstOrDefault()?.AccountNumber ?? "")
        };

        var token = new JwtSecurityToken(
            issuer: "SecureCodeReview",
            audience: "SecureCodeReview",
            claims: claims,
            expires: DateTime.Now.AddHours(24),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GenerateRefreshToken()
    {
        return Convert.ToBase64String(Encoding.UTF8.GetBytes($"refresh_{DateTime.Now.Ticks}"));
    }

    public async Task<User?> GetUserByTokenAsync(string token)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadJwtToken(token);
            var userId = jsonToken.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
            
            if (int.TryParse(userId, out int id))
            {
                return await _context.Users.FindAsync(id);
            }
        }
        catch
        {
            // Suppress exception handling - another vulnerability
        }

        return null;
    }
}
