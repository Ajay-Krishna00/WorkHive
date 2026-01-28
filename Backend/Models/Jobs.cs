using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkHive2.Api.Models;

public class Jobs
{
  [Key]
  public int Id { get; set; }

  [Required(ErrorMessage = "Job title is required")]
  public string? Title { get; set; }

  [Required(ErrorMessage = "Job description is required")]
  public string? Description { get; set; }

  public string? Location { get; set; }
  public string? Type { get; set; }
  public DateTime? PostedDate { get; set; }
  public string? Duration { get; set; }

  [Required(ErrorMessage = "Application URL is required")]
  public string? ApplyUrl { get; set; }

  public int? CompanyId { get; set; }
  [ForeignKey(nameof(CompanyId))]
  public Companies? Company { get; set; }

  public string? SalaryRange { get; set; }
  public bool IsActive { get; set; } = true;

  public int? SourceId { get; set; }
  [ForeignKey(nameof(SourceId))]
  public Sources? Source { get; set; }

  public ICollection<Bookmarks>? Bookmarks { get; set; }
}
