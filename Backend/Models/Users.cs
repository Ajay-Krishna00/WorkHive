using System.ComponentModel.DataAnnotations;

namespace WorkHive2.Api.Models;

public class Users
{
  [Key]
  public int Id { get; set; }

  [Required(ErrorMessage = "Name is required")]
  [RegularExpression("[a-zA-Z ]*", ErrorMessage = "Enter only characters")]
  public string? Name { get; set; }

  [Required(ErrorMessage = "Email is required")]
  public string? Email { get; set; }

  public string? Phone { get; set; }

  [Required(ErrorMessage = "Password is required")]
  [DataType(DataType.Password)]
  public string? PasswordHash { get; set; }

  public string? Role { get; set; }

  public ICollection<Bookmarks>? Bookmarks { get; set; }
}
