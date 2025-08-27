namespace SecureCodeReviewExercise.Models;

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public User User { get; set; } = null!;
}

public class CreateUserRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Role { get; set; } = "User";
}

public class UpdateUserRequest
{
    public string? Username { get; set; }
    public string? Email { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Role { get; set; }
    public bool? IsActive { get; set; }
}

// DTOs for web vulnerability endpoints
public class CommentRequest
{
    public string Content { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
}

public class AvatarRequest
{
    public string AvatarUrl { get; set; } = string.Empty;
}

public class WebhookRequest
{
    public string WebhookUrl { get; set; } = string.Empty;
    public string Event { get; set; } = "test";
}

// Entity for storing user comments (for stored XSS vulnerability)
public class UserComment
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Content { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
