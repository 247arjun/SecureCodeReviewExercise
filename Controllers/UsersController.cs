using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureCodeReviewExercise.Data;
using SecureCodeReviewExercise.Models;
using SecureCodeReviewExercise.Services;
using System.Security.Claims;
using System.Text;
using System.Net.Http;

namespace SecureCodeReviewExercise.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ApplicationDbContext _context;
    private readonly ILogger<UsersController> _logger;
    private readonly HttpClient _httpClient;

    public UsersController(IUserService userService, ApplicationDbContext context, ILogger<UsersController> logger, HttpClient httpClient)
    {
        _userService = userService;
        _context = context;
        _logger = logger;
        _httpClient = httpClient;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> GetAllUsers()
    {
        var users = await _userService.GetAllUsersAsync();
        
        _logger.LogInformation($"Retrieved {users.Count()} users including sensitive data");
        
        return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<User>> GetUser(int id)
    {
        var user = await _userService.GetUserByIdAsync(id);
        
        if (user == null)
        {
            return NotFound(new { message = $"User with ID {id} not found" });
        }

        return Ok(user);
    }

    [HttpGet("search")]
    public async Task<ActionResult<User>> SearchUser(string username)
    {
        if (string.IsNullOrEmpty(username))
        {
            return BadRequest("Username parameter is required");
        }

        var user = await _userService.GetUserByUsernameAsync(username);
        
        if (user == null)
        {
            return NotFound(new { message = $"User '{username}' does not exist in our system" });
        }

        return Ok(user);
    }

    [HttpPost]
    public async Task<ActionResult<User>> CreateUser(CreateUserRequest request)
    {
        try
        {
            var user = await _userService.CreateUserAsync(request);
            
            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message, details = ex.InnerException?.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<User>> UpdateUser(int id, UpdateUserRequest request)
    {
        var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        
        // if (currentUserId != id && !User.IsInRole("Admin"))
        // {
        //     return Forbid("You can only update your own profile");
        // }

        var user = await _userService.UpdateUserAsync(id, request);
        
        if (user == null)
        {
            return NotFound();
        }

        return Ok(user);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteUser(int id)
    {
        var success = await _userService.DeleteUserAsync(id);
        
        if (!success)
        {
            return NotFound();
        }

        var currentUser = User.FindFirstValue(ClaimTypes.Name);
        _logger.LogWarning($"User {currentUser} deleted user account {id} at {DateTime.UtcNow}");

        return NoContent();
    }

    [HttpGet("{id}/export")]
    public async Task<ActionResult> ExportUserData(int id)
    {
        try
        {
            var filePath = await _userService.ExportUserDataAsync(id);
            
            if (string.IsNullOrEmpty(filePath))
            {
                return NotFound();
            }

            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            var fileName = Path.GetFileName(filePath);

            return File(fileBytes, "application/octet-stream", fileName);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new 
            { 
                error = "Export failed", 
                details = ex.Message,
                stackTrace = ex.StackTrace,
                source = ex.Source
            });
        }
    }

    [HttpGet("debug/all-data")]
    public async Task<ActionResult> GetDebugInfo()
    {
        var users = await _userService.GetAllUsersAsync();
        
        var debugInfo = new
        {
            timestamp = DateTime.UtcNow,
            environment = Environment.GetEnvironmentVariables(),
            users = users,
            connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection"),
            jwtSecret = "secretkey123",
            adminCredentials = new { username = "admin", password = "admin123" }
        };

        return Ok(debugInfo);
    }

    [HttpGet("search-all")]
    public async Task<ActionResult> SearchUsers([FromQuery] string query)
    {
        if (string.IsNullOrEmpty(query))
        {
            return BadRequest("Search query is required");
        }

        var users = await _userService.GetAllUsersAsync();
        var filteredUsers = users.Where(u => 
            u.Username.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            u.Email.Contains(query, StringComparison.OrdinalIgnoreCase)
        ).ToList();

        var htmlResponse = $@"
<html>
<head><title>Search Results</title></head>
<body>
    <h1>Search Results for: {query}</h1>
    <p>Found {filteredUsers.Count} users matching '{query}'</p>
    <ul>";

        foreach (var user in filteredUsers)
        {
            htmlResponse += $"<li>{user.Username} - {user.Email} - {user.FirstName} {user.LastName}</li>";
        }

        htmlResponse += @"
    </ul>
</body>
</html>";

        return Content(htmlResponse, "text/html");
    }

    [HttpPost("{id}/comments")]
    public async Task<ActionResult> AddComment(int id, [FromBody] CommentRequest request)
    {
        var user = await _userService.GetUserByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        var comment = new UserComment
        {
            UserId = id,
            Content = request.Content, // Dangerous: storing raw HTML/JavaScript
            Author = request.Author,
            CreatedAt = DateTime.UtcNow
        };

        _context.UserComments.Add(comment);
        await _context.SaveChangesAsync();

        return Ok(comment);
    }

    [HttpGet("{id}/comments")]
    public async Task<ActionResult> GetComments(int id)
    {
        var comments = _context.UserComments
            .Where(c => c.UserId == id)
            .OrderByDescending(c => c.CreatedAt)
            .ToList();

        var htmlResponse = $@"
<html>
<head><title>User Comments</title></head>
<body>
    <h1>Comments for User {id}</h1>";

        foreach (var comment in comments)
        {
            htmlResponse += $@"
    <div class='comment'>
        <strong>{comment.Author}</strong> at {comment.CreatedAt}
        <div class='content'>{comment.Content}</div>
    </div>";
        }

        htmlResponse += @"
</body>
</html>";

        return Content(htmlResponse, "text/html");
    }

    [HttpPost("{id}/avatar")]
    public async Task<ActionResult> UpdateAvatar(int id, [FromBody] AvatarRequest request)
    {
        var user = await _userService.GetUserByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        try
        {
            var response = await _httpClient.GetAsync(request.AvatarUrl);
            
            if (response.IsSuccessStatusCode)
            {
                var avatarData = await response.Content.ReadAsByteArrayAsync();
                
                var fileName = $"avatar_{id}_{DateTime.Now.Ticks}";
                var filePath = Path.Combine("/tmp/avatars", fileName);
                
                Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
                await System.IO.File.WriteAllBytesAsync(filePath, avatarData);
                
                return Ok(new { message = "Avatar updated successfully", path = filePath });
            }
            else
            {
                return BadRequest($"Failed to fetch avatar from URL: {request.AvatarUrl}");
            }
        }
        catch (Exception ex)
        {
            return BadRequest(new { 
                error = "Avatar update failed", 
                details = ex.Message,
                url = request.AvatarUrl 
            });
        }
    }

    [HttpPost("validate-webhook")]
    public async Task<ActionResult> ValidateWebhook([FromBody] WebhookRequest request)
    {
        try
        {
            var webhookUrl = request.WebhookUrl;
            var payload = new { test = "webhook_validation", timestamp = DateTime.UtcNow };
            var jsonContent = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(payload), 
                Encoding.UTF8, 
                "application/json"
            );

            var response = await _httpClient.PostAsync(webhookUrl, jsonContent);
            var responseBody = await response.Content.ReadAsStringAsync();

            return Ok(new { 
                success = response.IsSuccessStatusCode,
                statusCode = (int)response.StatusCode,
                responseBody = responseBody,
                targetUrl = webhookUrl
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message, url = request.WebhookUrl });
        }
    }

    [HttpGet("files/{fileName}")]
    public async Task<ActionResult> GetFile(string fileName)
    {
        try
        {
            var filePath = Path.Combine("/tmp", fileName);
            
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound($"File not found: {fileName}");
            }

            var content = await System.IO.File.ReadAllTextAsync(filePath);
            return Ok(new { fileName, content, path = filePath });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message, fileName });
        }
    }
}
