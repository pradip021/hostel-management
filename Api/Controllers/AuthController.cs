using Microsoft.AspNetCore.Mvc;
using HostelManagementSystem.Api.Services;
using HostelManagementSystem.Application.Interfaces;
using HostelManagementSystem.Domain.Entities;
using Microsoft.AspNetCore.Authorization;

namespace HostelManagementSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _userRepo;
    private readonly IRefreshTokenRepository _refreshRepo;
    private readonly JwtService _jwtService;
    public AuthController(IUserRepository userRepository, IRefreshTokenRepository refreshRepo, JwtService jwtService)
    {
        _userRepo = userRepository;
        _refreshRepo = refreshRepo;
        _jwtService = jwtService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var users = await _userRepo.GetAllAsync();
        var user = users.FirstOrDefault(u => u.Email == request.Email);


        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return Unauthorized("Invalid Credential");

        // var accessToken = _jwtService.GenerateAccessToken(user);
        // var (rawRefresh, hash, expires) = _jwtService.GenerateRefreshToken();

        // var rt = new RefreshToken
        // {
        //     UserId = user.Id,
        //     TokenHash = hash,
        //     Expires = expires,
        //     Created = DateTime.UtcNow
        // };

        // await _refreshRepo.AddAsync(rt);
        // await _refreshRepo.SaveChangesAsync();
        // // var token = _jwtService.GenerateAccessToken(user);
        // return Ok(new { accessToken, refreshToken = rawRefresh, refreshTokenExpiry = expires });
        return await IssueTokensAsync(user);
    }


    // [HttpPost("refresh")]
    // public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
    // {
    //     if (string.IsNullOrWhiteSpace(request.RefreshToken)) return BadRequest();
    //     var hash = JwtService.ComputeSha256Hash(request.RefreshToken);
    //     var stored = await _refreshRepo.GetByTokenHashAsync(hash);
    //     if (stored == null || !stored.IsActive) return Unauthorized("Invalid or expired refresh token.");
    //     stored.Revoked = DateTime.UtcNow;
    //     await _refreshRepo.UpdateAsync(stored);
    //     var user = stored.User!;
    //     // create new tokens
    //     var newAccess = _jwtService.GenerateAccessToken(user);
    //     var (rawRefresh, newHash, newExpires) = _jwtService.GenerateRefreshToken();
    //     var newRt = new RefreshToken
    //     {
    //         UserId = user.Id,
    //         TokenHash = newHash,
    //         Expires = newExpires,
    //         Created = DateTime.UtcNow
    //     };
    //     await _refreshRepo.AddAsync(newRt);
    //     await _refreshRepo.SaveChangesAsync();

    //     return Ok(new { accessToken = newAccess, refreshToken = rawRefresh, refreshTokenExpiry = newExpires });
    // }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh()
    {
        var rawToken = Request.Cookies["refreshToken"];
        if (string.IsNullOrEmpty(rawToken)) return Unauthorized("No refresh token cookie.");

        var hash = JwtService.ComputeSha256Hash(rawToken);
        var stored = await _refreshRepo.GetByTokenHashAsync(hash);

        if (stored == null || !stored.IsActive)
            return Unauthorized("Invalid or expired refresh token.");

        // rotate: revoke old, issue new
        stored.Revoked = DateTime.UtcNow;
        await _refreshRepo.UpdateAsync(stored);

        var user = stored.User!;
        var (newAccess, newRefresh) = await CreateAndStoreTokensAsync(user);

        return Ok(new { accessToken = newAccess });
    }
    // [HttpPost("revoke")]
    //  public async Task<IActionResult> Revoke([FromBody] RevokeRequest request)
    // {
    //   if (string.IsNullOrWhiteSpace(request.RefreshToken)) return BadRequest();
    //     var hash = JwtService.ComputeSha256Hash(request.RefreshToken);
    //     var stored = await _refreshRepo.GetByTokenHashAsync(hash);
    //     if (stored == null) return NotFound();
    //     stored.Revoked = DateTime.UtcNow;
    //     await _refreshRepo.UpdateAsync(stored);
    //     await _refreshRepo.SaveChangesAsync();

    //     return Ok();
    // }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var rawToken = Request.Cookies["refreshToken"];
        if (string.IsNullOrEmpty(rawToken))
            return Ok(); // already logged out

        var hash = JwtService.ComputeSha256Hash(rawToken);
        var stored = await _refreshRepo.GetByTokenHashAsync(hash);
        if (stored != null)
        {
            stored.Revoked = DateTime.UtcNow;
            await _refreshRepo.UpdateAsync(stored);
            await _refreshRepo.SaveChangesAsync();
        }

        // remove cookie
        Response.Cookies.Delete("refreshToken", new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None
        });

        return Ok(new { message = "Logged out" });
    }
    //COMMON TOKEN ISSUANCE LOGIC
    private async Task<IActionResult> IssueTokensAsync(User user)
    {
        var (access, refresh) = await CreateAndStoreTokensAsync(user);

        // return only access token to frontend
        return Ok(new { accessToken = access,role=user.Role.ToString() });
    }


    private async Task<(string accessToken, string refreshToken)> CreateAndStoreTokensAsync(User user)
    {
        var accessToken = _jwtService.GenerateAccessToken(user);
        var (rawRefresh, hash, expires) = _jwtService.GenerateRefreshToken();

        var rt = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = hash,
            Expires = expires,
            Created = DateTime.UtcNow
        };

        await _refreshRepo.AddAsync(rt);
        await _refreshRepo.SaveChangesAsync();

        // send refresh token as HttpOnly cookie
        Response.Cookies.Append("refreshToken", rawRefresh, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Expires = expires
        });

        return (accessToken, rawRefresh);
    }
}
public class LoginRequest
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}
// public class RefreshRequest {
// public string RefreshToken { get; set; } = null!;
//   }
// public class RevokeRequest { public string RefreshToken { get; set; } = null!; }
