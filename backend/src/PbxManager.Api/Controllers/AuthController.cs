using Microsoft.AspNetCore.Mvc;
using PbxManager.Application.Abstractions;
using PbxManager.Application.DTOs;
using PbxManager.Infrastructure.Auth;

namespace PbxManager.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher, IJwtTokenService jwtTokenService, IConfiguration configuration) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await unitOfWork.Users.FirstOrDefaultAsync(x => x.Username == request.Username && x.IsActive, cancellationToken);
        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return Unauthorized(new { message = "Invalid username or password." });
        }

        var role = await unitOfWork.Roles.GetByIdAsync(user.RoleId, cancellationToken);
        var roleName = role?.Name ?? "Agent";
        var jwtOptions = configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
        return Ok(new LoginResponse(
            jwtTokenService.CreateAccessToken(user, roleName),
            jwtTokenService.CreateRefreshToken(),
            DateTime.UtcNow.AddMinutes(jwtOptions.AccessTokenMinutes),
            user.Username,
            roleName));
    }

    [HttpPost("refresh")]
    public IActionResult Refresh() => StatusCode(StatusCodes.Status501NotImplemented, new { message = "Refresh token persistence is reserved for the next sprint." });
}
