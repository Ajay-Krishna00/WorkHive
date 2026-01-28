using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using WorkHive2.Api.Data;
using WorkHive2.Api.DTOs;
using WorkHive2.Api.Models;

namespace WorkHive2.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
  private readonly WorkHiveDbContext _context;
  private readonly IConfiguration _configuration;
  private readonly PasswordHasher<string> _passwordHasher = new();
  private const string AdminRegistrationCode = "ADMIN-2025";

  public AuthController(WorkHiveDbContext context, IConfiguration configuration)
  {
    _context = context;
    _configuration = configuration;
  }

  [HttpPost("login")]
  public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto model)
  {
    if (!ModelState.IsValid)
    {
      return BadRequest(new AuthResponseDto { Success = false, Message = "Invalid input" });
    }

    var normalizedRole = model.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase) ? "Admin" : "User";

    if (normalizedRole == "Admin")
    {
      var admin = await _context.Admins.FirstOrDefaultAsync(a =>
          a.Username == model.EmailOrUsername || a.Email == model.EmailOrUsername);

      if (admin == null || string.IsNullOrWhiteSpace(admin.PasswordHash) ||
          _passwordHasher.VerifyHashedPassword("Admin", admin.PasswordHash, model.Password) == PasswordVerificationResult.Failed)
      {
        return Unauthorized(new AuthResponseDto { Success = false, Message = "Invalid admin credentials." });
      }

      var token = GenerateJwtToken(admin.AdminID.ToString(), admin.AdminName ?? admin.Username ?? admin.Email ?? "Admin", "Admin");
      return Ok(new AuthResponseDto
      {
        Success = true,
        Token = token,
        User = new UserDto
        {
          Id = admin.AdminID,
          Name = admin.AdminName ?? admin.Username ?? "Admin",
          Email = admin.Email ?? "",
          Role = "Admin"
        }
      });
    }
    else
    {
      var user = await _context.Users.FirstOrDefaultAsync(u =>
          u.Email == model.EmailOrUsername || u.Name == model.EmailOrUsername);

      if (user == null || string.IsNullOrWhiteSpace(user.PasswordHash) ||
          _passwordHasher.VerifyHashedPassword("User", user.PasswordHash, model.Password) == PasswordVerificationResult.Failed)
      {
        return Unauthorized(new AuthResponseDto { Success = false, Message = "Invalid user credentials." });
      }

      var token = GenerateJwtToken(user.Id.ToString(), user.Name ?? user.Email ?? "User", "User");
      return Ok(new AuthResponseDto
      {
        Success = true,
        Token = token,
        User = new UserDto
        {
          Id = user.Id,
          Name = user.Name ?? "User",
          Email = user.Email ?? "",
          Role = "User"
        }
      });
    }
  }

  [HttpPost("register")]
  public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto model)
  {
    if (!ModelState.IsValid)
    {
      return BadRequest(new AuthResponseDto { Success = false, Message = "Invalid input" });
    }

    var normalizedRole = model.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase) ? "Admin" : "User";

    if (normalizedRole == "Admin")
    {
      if (!string.Equals(model.AdminAccessCode, AdminRegistrationCode, StringComparison.Ordinal))
      {
        return BadRequest(new AuthResponseDto { Success = false, Message = "Invalid admin access code." });
      }

      if (await _context.Admins.AnyAsync(a => a.Email == model.Email || a.Username == model.Email))
      {
        return BadRequest(new AuthResponseDto { Success = false, Message = "An admin account with that email already exists." });
      }

      var admin = new Admin
      {
        AdminName = model.Name,
        Email = model.Email,
        Username = model.Email,
        Phone = model.Phone,
        PasswordHash = _passwordHasher.HashPassword("Admin", model.Password)
      };

      _context.Admins.Add(admin);
      await _context.SaveChangesAsync();

      return Ok(new AuthResponseDto { Success = true, Message = "Admin account created successfully." });
    }
    else
    {
      if (await _context.Users.AnyAsync(u => u.Email == model.Email))
      {
        return BadRequest(new AuthResponseDto { Success = false, Message = "That email is already registered." });
      }

      var user = new Users
      {
        Name = model.Name,
        Email = model.Email,
        Phone = model.Phone,
        PasswordHash = _passwordHasher.HashPassword("User", model.Password),
        Role = "User"
      };

      _context.Users.Add(user);
      await _context.SaveChangesAsync();

      return Ok(new AuthResponseDto { Success = true, Message = "Account created successfully." });
    }
  }

  [HttpGet("me")]
  public ActionResult<UserDto> GetCurrentUser()
  {
    if (!(User.Identity?.IsAuthenticated ?? false))
    {
      return Unauthorized();
    }

    var idValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
    var name = User.FindFirstValue(ClaimTypes.Name);
    var role = User.FindFirstValue(ClaimTypes.Role);

    return Ok(new UserDto
    {
      Id = int.TryParse(idValue, out var id) ? id : 0,
      Name = name ?? "",
      Email = "",
      Role = role ?? "User"
    });
  }

  private string GenerateJwtToken(string userId, string name, string role)
  {
    var key = _configuration["Jwt:Key"] ?? "WorkHive2SecretKey2025!@#$%^&*()";
    var issuer = _configuration["Jwt:Issuer"] ?? "WorkHive2";
    var audience = _configuration["Jwt:Audience"] ?? "WorkHive2Users";
    var expirationMinutes = int.Parse(_configuration["Jwt:ExpirationInMinutes"] ?? "1440");

    var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Name, name),
            new Claim(ClaimTypes.Role, role)
        };

    var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
    var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

    var token = new JwtSecurityToken(
        issuer: issuer,
        audience: audience,
        claims: claims,
        expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
        signingCredentials: credentials
    );

    return new JwtSecurityTokenHandler().WriteToken(token);
  }
}
