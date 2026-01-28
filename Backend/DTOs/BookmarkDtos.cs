namespace WorkHive2.Api.DTOs;

public class BookmarkDto
{
  public int BookmarkId { get; set; }
  public int JobId { get; set; }
  public string Title { get; set; } = string.Empty;
  public string Company { get; set; } = string.Empty;
  public string Location { get; set; } = string.Empty;
  public string Type { get; set; } = string.Empty;
  public DateTime? PostedDate { get; set; }
  public string ApplyUrl { get; set; } = string.Empty;
  public string SourceName { get; set; } = string.Empty;
}

public class SaveBookmarkDto
{
  public int JobId { get; set; }
}

public class BookmarkResponseDto
{
  public bool Success { get; set; }
  public string? Message { get; set; }
}
