using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkHive2.Api.Data;
using WorkHive2.Api.DTOs;
using WorkHive2.Api.Models;

namespace WorkHive2.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "User")]
public class BookmarksController : ControllerBase
{
  private readonly WorkHiveDbContext _context;

  public BookmarksController(WorkHiveDbContext context)
  {
    _context = context;
  }

  [HttpGet]
  public async Task<ActionResult<List<BookmarkDto>>> GetBookmarks()
  {
    var userId = GetCurrentUserId();
    if (userId == null)
    {
      return Unauthorized();
    }

    var bookmarks = await _context.Bookmarks
        .AsNoTracking()
        .Where(b => b.UserId == userId.Value)
        .Include(b => b.Job)
            .ThenInclude(j => j!.Company)
        .Include(b => b.Job)
            .ThenInclude(j => j!.Source)
        .OrderByDescending(b => b.Id)
        .ToListAsync();

    var result = bookmarks
        .Where(b => b.Job != null)
        .Select(b => new BookmarkDto
        {
          BookmarkId = b.Id,
          JobId = b.JobId,
          Title = b.Job!.Title ?? string.Empty,
          Company = b.Job.Company?.Name ?? string.Empty,
          Location = b.Job.Location ?? string.Empty,
          Type = b.Job.Type ?? string.Empty,
          PostedDate = b.Job.PostedDate,
          ApplyUrl = b.Job.ApplyUrl ?? string.Empty,
          SourceName = b.Job.Source?.Name ?? string.Empty
        })
        .ToList();

    return Ok(result);
  }

  [HttpPost]
  public async Task<ActionResult<BookmarkResponseDto>> SaveBookmark([FromBody] SaveBookmarkDto model)
  {
    var userId = GetCurrentUserId();
    if (userId == null)
    {
      return Unauthorized();
    }

    var jobExists = await _context.Jobs.AnyAsync(j => j.Id == model.JobId && j.IsActive);
    if (!jobExists)
    {
      return BadRequest(new BookmarkResponseDto
      {
        Success = false,
        Message = "Unable to save job because it could not be found."
      });
    }

    var alreadySaved = await _context.Bookmarks.AnyAsync(b => b.JobId == model.JobId && b.UserId == userId.Value);
    if (alreadySaved)
    {
      return Ok(new BookmarkResponseDto
      {
        Success = true,
        Message = "Job already saved."
      });
    }

    var bookmark = new Bookmarks
    {
      JobId = model.JobId,
      UserId = userId.Value
    };

    _context.Bookmarks.Add(bookmark);
    await _context.SaveChangesAsync();

    return Ok(new BookmarkResponseDto
    {
      Success = true,
      Message = "Job saved."
    });
  }

  [HttpDelete("{bookmarkId}")]
  public async Task<ActionResult<BookmarkResponseDto>> RemoveBookmark(int bookmarkId)
  {
    var userId = GetCurrentUserId();
    if (userId == null)
    {
      return Unauthorized();
    }

    var bookmark = await _context.Bookmarks.FirstOrDefaultAsync(b => b.Id == bookmarkId && b.UserId == userId.Value);
    if (bookmark == null)
    {
      return NotFound(new BookmarkResponseDto
      {
        Success = false,
        Message = "Bookmark not found."
      });
    }

    _context.Bookmarks.Remove(bookmark);
    await _context.SaveChangesAsync();

    return Ok(new BookmarkResponseDto
    {
      Success = true,
      Message = "Job removed from saved list."
    });
  }

  private int? GetCurrentUserId()
  {
    if (!(User.Identity?.IsAuthenticated ?? false))
    {
      return null;
    }

    var idValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
    return int.TryParse(idValue, out var id) ? id : null;
  }
}
