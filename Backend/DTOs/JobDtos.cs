using System.ComponentModel.DataAnnotations;

namespace WorkHive2.Api.DTOs;

public class JobDto
{
  public int Id { get; set; }
  public string Title { get; set; } = string.Empty;
  public string Description { get; set; } = string.Empty;
  public string? Location { get; set; }
  public string? Type { get; set; }
  public DateTime? PostedDate { get; set; }
  public string? Duration { get; set; }
  public string ApplyUrl { get; set; } = string.Empty;
  public string? CompanyName { get; set; }
  public string? SalaryRange { get; set; }
  public bool IsActive { get; set; }
  public string? SourceName { get; set; }
  public bool IsSaved { get; set; }
}

public class JobCreateDto
{
  [Required]
  public string Title { get; set; } = string.Empty;

  [Required]
  public string Description { get; set; } = string.Empty;

  public string? Location { get; set; }
  public string? Type { get; set; }
  public DateTime? PostedDate { get; set; }
  public string? Duration { get; set; }

  [Required]
  [Url]
  public string ApplyUrl { get; set; } = string.Empty;

  public string? CompanyName { get; set; }
  public string? SalaryRange { get; set; }
  public string? SourceName { get; set; }
  public bool IsActive { get; set; } = true;
}

public class JobUpdateDto : JobCreateDto
{
  public int Id { get; set; }
}

public class JobListResponseDto
{
  public List<JobDto> Jobs { get; set; } = new();
  public List<string> AvailableTypes { get; set; } = new();
  public string? SearchTerm { get; set; }
  public string? SelectedType { get; set; }
  public string? SelectedDateRange { get; set; }
}
