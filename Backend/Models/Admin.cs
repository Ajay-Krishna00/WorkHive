using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkHive2.Api.Models;

public class Admin
{
  [Key]
  public int AdminID { get; set; }

  [Required(ErrorMessage = "Please enter your name")]
  [RegularExpression("[a-zA-Z]*", ErrorMessage = "Enter only characters")]
  public string? AdminName { get; set; }

  public string? Email { get; set; }
  public string? Phone { get; set; }

  [Required(ErrorMessage = "Please Enter Name")]
  [Display(Name = "User Name")]
  [StringLength(191)]
  public string? Username { get; set; }

  [Required(ErrorMessage = "Please Enter Password")]
  [StringLength(200)]
  public string? PasswordHash { get; set; }

  [NotMapped]
  public string? ConfirmPassword { get; set; }

  public int? UserID { get; set; }
  public virtual Users? User { get; set; }
}
