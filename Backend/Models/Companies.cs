using System.ComponentModel.DataAnnotations;

namespace WorkHive2.Api.Models;

public class Companies
{
  [Key]
  public int Id { get; set; }
  public string? Name { get; set; }
  public string? Description { get; set; }
  public string? LogoUrl { get; set; }
  public string? WebsiteUrl { get; set; }
  public string? Industry { get; set; }

  public ICollection<Jobs>? Jobs { get; set; }
}
