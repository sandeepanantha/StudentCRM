using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentCrm.Application.DTOs;
using StudentCrm.Application.Interfaces;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthController(IUserRepository users, IPasswordHasher passwordHasher, ITokenService tokenService)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    // POST /api/auth/register — creates a Student account and returns a token.
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
            return BadRequest(new { error = "Password must be at least 8 characters." });

        if (await _users.GetByUsernameAsync(request.Username) is not null ||
            await _users.GetByEmailAsync(request.Email) is not null)
            return Conflict(new { error = "A user with this username or email already exists." });

        var user = new User(
            request.Username, request.Email, request.FirstName, request.LastName,
            _passwordHasher.Hash(request.Password), UserRole.Student);

        var created = await _users.AddAsync(user);
        return Created("/api/auth/me", BuildAuthResponse(created));
    }

    // POST /api/auth/login
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        var user = await _users.GetByUsernameOrEmailAsync(request.UsernameOrEmail);
        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
            return Unauthorized(new { error = "Invalid username or password." });

        if (!user.IsActive)
            return Unauthorized(new { error = "This account is inactive." });

        user.RecordLogin();
        await _users.UpdateAsync(user);
        return Ok(BuildAuthResponse(user));
    }

    // GET /api/auth/me — requires a valid JWT.
    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UserResponse>> Me()
    {
        var idClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
        if (!int.TryParse(idClaim?.Value, out var id))
            return Unauthorized();

        var user = await _users.GetByIdAsync(id);
        return user is null ? NotFound() : Ok(ToResponse(user));
    }

    private AuthResponse BuildAuthResponse(User user)
    {
        var token = _tokenService.CreateAccessToken(user, out var expiresAt);
        return new AuthResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            User = ToResponse(user)
        };
    }

    private static UserResponse ToResponse(User user) => new()
    {
        Id = user.Id,
        Username = user.Username,
        Email = user.Email,
        FirstName = user.FirstName,
        LastName = user.LastName,
        Role = user.Role.ToString(),
        IsActive = user.IsActive,
        CreatedAt = user.CreatedAt
    };
}
