using System.ComponentModel.DataAnnotations;

namespace WorkHive2.Api.Models;

public class Sources
{
  [Key]
  public int Id { get; set; }
  public string? Name { get; set; }
  public string? Url { get; set; }
  public string? ScrapeUrl { get; set; }
  public string? LogoUrl { get; set; }

  public ICollection<Jobs>? Jobs { get; set; }
}
