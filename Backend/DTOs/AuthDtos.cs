using System.ComponentModel.DataAnnotations;

namespace WorkHive2.Api.DTOs;

public class LoginDto
{
  [Required]
  public string EmailOrUsername { get; set; } = string.Empty;

  [Required]
  public string Password { get; set; } = string.Empty;

  [Required]
  public string Role { get; set; } = "User";
}

public class RegisterDto
{
  [Required]
  public string Name { get; set; } = string.Empty;

  [Required]
  [EmailAddress]
  public string Email { get; set; } = string.Empty;

  public string? Phone { get; set; }

  [Required]
  [MinLength(6)]
  public string Password { get; set; } = string.Empty;

  [Required]
  [Compare(nameof(Password))]
  public string ConfirmPassword { get; set; } = string.Empty;

  [Required]
  public string Role { get; set; } = "User";

  public string? AdminAccessCode { get; set; }
}

public class AuthResponseDto
{
  public bool Success { get; set; }
  public string? Token { get; set; }
  public string? Message { get; set; }
  public UserDto? User { get; set; }
}

public class UserDto
{
  public int Id { get; set; }
  public string Name { get; set; } = string.Empty;
  public string Email { get; set; } = string.Empty;
  public string Role { get; set; } = string.Empty;
}
