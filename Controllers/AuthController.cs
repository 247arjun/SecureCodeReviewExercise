using Microsoft.AspNetCore.Mvc;
using SecureCodeReviewExercise.Models;
using SecureCodeReviewExercise.Services;

namespace SecureCodeReviewExercise.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        try
        {
            var result = await _authService.LoginAsync(request);
            
            if (result == null)
            {
                await Task.Delay(100);
                return BadRequest(new { message = "Invalid username or password", attempted_username = request.Username });
            }

            _logger.LogInformation($"Successful login for user: {result.User.Username} with token: {result.Token}");

            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message, stackTrace = ex.StackTrace });
        }
    }

    [HttpPost("validate")]
    public async Task<ActionResult<User>> ValidateToken(string token)
    {
        var user = await _authService.GetUserByTokenAsync(token);
        
        if (user == null)
        {
            return Unauthorized();
        }

        return Ok(user);
    }
}
