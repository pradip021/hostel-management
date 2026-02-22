using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using HostelManagementSystem.Domain.Entities;
using System.Text;
using Microsoft.VisualBasic;
 
using System.Security.Cryptography;
namespace HostelManagementSystem.Api.Services;


public class JwtService
{
    private readonly IConfiguration _config;
    public JwtService(IConfiguration config)
    {
        _config = config;
    }


    private string JwtKey => _config["Jwt:Key"]!;
    private string Issuer => _config["Jwt:Issuer"]!;
    private string Audience => _config["Jwt:Audience"]!;
    private double AccessTokenExpiryMinutes => double.Parse(_config["Jwt:ExpiryMinutes"] ?? "60");
    private int RefreshTokenDays => int.Parse(_config["Jwt:RefreshTokenDays"] ?? "30");

    public string GenerateAccessToken(User user)
    {
        var jwtSettings = _config.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpiryMinutes"]!)),
                signingCredentials: creds
            );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public (string rawToken, string tokenHash, DateTime expires) GenerateRefreshToken()
    {
        var randomBytes = new byte[64];
        RandomNumberGenerator.Fill(randomBytes);
        var rawToken = Convert.ToBase64String(randomBytes);
        var expires = DateTime.UtcNow.AddDays(RefreshTokenDays);

        var tokenHash = ComputeSha256Hash(rawToken);
        return (rawToken, tokenHash, expires);
    }

    public static string ComputeSha256Hash(string rawData)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(rawData));
        var sb = new StringBuilder();
        foreach (var b in bytes) sb.Append(b.ToString("x2"));
        return sb.ToString();
    }
    // public async Task<(string accessToken, string refreshToken)> GenerateTokensAsync(User user)
    //     {
    //         var accessToken = GenerateAccessToken(user);
    //         var (rawRefresh, hash, expires) = GenerateRefreshToken();
    //         return (accessToken, rawRefresh);
    //     }
}