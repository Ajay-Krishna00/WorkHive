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
public class JobsController : ControllerBase
{
  private readonly WorkHiveDbContext _context;

  public JobsController(WorkHiveDbContext context)
  {
    _context = context;
  }

  [HttpGet]
  public async Task<ActionResult<JobListResponseDto>> GetJobs(
      [FromQuery] string? search,
      [FromQuery] string? jobType,
      [FromQuery] string? dateRange)
  {
    var query = _context.Jobs
        .AsNoTracking()
        .Where(j => j.IsActive);

    if (!string.IsNullOrWhiteSpace(search))
    {
      var pattern = $"%{search.Trim()}%";
      query = query.Where(j =>
          (j.Title != null && EF.Functions.Like(j.Title, pattern)) ||
          (j.Description != null && EF.Functions.Like(j.Description, pattern)) ||
          (j.Company != null && j.Company.Name != null && EF.Functions.Like(j.Company.Name, pattern)));
    }

    if (!string.IsNullOrWhiteSpace(jobType))
    {
      query = query.Where(j => j.Type != null && j.Type == jobType);
    }

    DateTime? threshold = dateRange switch
    {
      "last7" => DateTime.UtcNow.Date.AddDays(-7),
      "last30" => DateTime.UtcNow.Date.AddDays(-30),
      "last90" => DateTime.UtcNow.Date.AddDays(-90),
      "last365" => DateTime.UtcNow.Date.AddDays(-365),
      _ => null
    };

    if (threshold.HasValue)
    {
      query = query.Where(j => j.PostedDate != null && j.PostedDate >= threshold.Value);
    }

    var savedJobIds = new HashSet<int>();
    if (User.Identity?.IsAuthenticated ?? false)
    {
      var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
      if (User.IsInRole("User") && int.TryParse(userIdValue, out var userId))
      {
        var savedIds = await _context.Bookmarks
            .AsNoTracking()
            .Where(b => b.UserId == userId)
            .Select(b => b.JobId)
            .ToListAsync();

        savedJobIds = savedIds.ToHashSet();
      }
    }

    var jobEntities = await query
        .Include(j => j.Company)
        .Include(j => j.Source)
        .OrderByDescending(j => j.PostedDate ?? DateTime.MaxValue)
        .ToListAsync();

    var jobs = jobEntities
        .Select(j => new JobDto
        {
          Id = j.Id,
          Title = j.Title ?? string.Empty,
          Description = j.Description ?? string.Empty,
          Location = j.Location,
          Type = j.Type,
          PostedDate = j.PostedDate,
          Duration = j.Duration,
          ApplyUrl = j.ApplyUrl ?? string.Empty,
          CompanyName = j.Company?.Name,
          SalaryRange = j.SalaryRange,
          IsActive = j.IsActive,
          SourceName = j.Source?.Name,
          IsSaved = savedJobIds.Contains(j.Id)
        })
        .ToList();

    var availableTypes = await _context.Jobs
        .AsNoTracking()
        .Where(j => j.IsActive && j.Type != null && j.Type != "")
        .Select(j => j.Type!)
        .Distinct()
        .OrderBy(t => t)
        .ToListAsync();

    return Ok(new JobListResponseDto
    {
      Jobs = jobs,
      AvailableTypes = availableTypes,
      SearchTerm = search,
      SelectedType = jobType,
      SelectedDateRange = dateRange
    });
  }

  [HttpGet("{id}")]
  public async Task<ActionResult<JobDto>> GetJob(int id)
  {
    var job = await _context.Jobs
        .Include(j => j.Company)
        .Include(j => j.Source)
        .FirstOrDefaultAsync(j => j.Id == id);

    if (job == null)
    {
      return NotFound();
    }

    return Ok(new JobDto
    {
      Id = job.Id,
      Title = job.Title ?? string.Empty,
      Description = job.Description ?? string.Empty,
      Location = job.Location,
      Type = job.Type,
      PostedDate = job.PostedDate,
      Duration = job.Duration,
      ApplyUrl = job.ApplyUrl ?? string.Empty,
      CompanyName = job.Company?.Name,
      SalaryRange = job.SalaryRange,
      IsActive = job.IsActive,
      SourceName = job.Source?.Name
    });
  }

  [Authorize(Roles = "Admin")]
  [HttpGet("manage")]
  public async Task<ActionResult<List<JobDto>>> GetAllJobs()
  {
    var jobs = await _context.Jobs
        .Include(j => j.Company)
        .Include(j => j.Source)
        .OrderByDescending(j => j.PostedDate ?? DateTime.MaxValue)
        .Select(j => new JobDto
        {
          Id = j.Id,
          Title = j.Title ?? string.Empty,
          Description = j.Description ?? string.Empty,
          Location = j.Location,
          Type = j.Type,
          PostedDate = j.PostedDate,
          Duration = j.Duration,
          ApplyUrl = j.ApplyUrl ?? string.Empty,
          CompanyName = j.Company != null ? j.Company.Name : null,
          SalaryRange = j.SalaryRange,
          IsActive = j.IsActive,
          SourceName = j.Source != null ? j.Source.Name : null
        })
        .ToListAsync();

    return Ok(jobs);
  }

  [Authorize(Roles = "Admin")]
  [HttpPost]
  public async Task<ActionResult<JobDto>> CreateJob([FromBody] JobCreateDto model)
  {
    if (!ModelState.IsValid)
    {
      return BadRequest(ModelState);
    }

    var job = new Jobs();
    await ApplyJobDtoAsync(job, model);

    _context.Jobs.Add(job);
    await _context.SaveChangesAsync();

    return CreatedAtAction(nameof(GetJob), new { id = job.Id }, new JobDto
    {
      Id = job.Id,
      Title = job.Title ?? string.Empty,
      Description = job.Description ?? string.Empty,
      Location = job.Location,
      Type = job.Type,
      PostedDate = job.PostedDate,
      Duration = job.Duration,
      ApplyUrl = job.ApplyUrl ?? string.Empty,
      CompanyName = job.Company?.Name,
      SalaryRange = job.SalaryRange,
      IsActive = job.IsActive,
      SourceName = job.Source?.Name
    });
  }

  [Authorize(Roles = "Admin")]
  [HttpPut("{id}")]
  public async Task<ActionResult<JobDto>> UpdateJob(int id, [FromBody] JobUpdateDto model)
  {
    if (id != model.Id)
    {
      return BadRequest("ID mismatch");
    }

    if (!ModelState.IsValid)
    {
      return BadRequest(ModelState);
    }

    var job = await _context.Jobs
        .Include(j => j.Company)
        .Include(j => j.Source)
        .FirstOrDefaultAsync(j => j.Id == id);

    if (job == null)
    {
      return NotFound();
    }

    await ApplyJobDtoAsync(job, model);
    await _context.SaveChangesAsync();

    return Ok(new JobDto
    {
      Id = job.Id,
      Title = job.Title ?? string.Empty,
      Description = job.Description ?? string.Empty,
      Location = job.Location,
      Type = job.Type,
      PostedDate = job.PostedDate,
      Duration = job.Duration,
      ApplyUrl = job.ApplyUrl ?? string.Empty,
      CompanyName = job.Company?.Name,
      SalaryRange = job.SalaryRange,
      IsActive = job.IsActive,
      SourceName = job.Source?.Name
    });
  }

  [Authorize(Roles = "Admin")]
  [HttpDelete("{id}")]
  public async Task<IActionResult> DeleteJob(int id)
  {
    var job = await _context.Jobs.FindAsync(id);
    if (job == null)
    {
      return NotFound();
    }

    _context.Jobs.Remove(job);
    await _context.SaveChangesAsync();

    return NoContent();
  }

  private async Task ApplyJobDtoAsync(Jobs job, JobCreateDto model)
  {
    job.Title = model.Title;
    job.Description = model.Description;
    job.Location = model.Location;
    job.Type = model.Type;
    job.Duration = model.Duration;
    job.SalaryRange = model.SalaryRange;
    job.ApplyUrl = model.ApplyUrl;
    job.PostedDate = model.PostedDate;
    job.IsActive = model.IsActive;

    job.Company = await ResolveCompanyAsync(model.CompanyName);
    job.CompanyId = job.Company?.Id;

    job.Source = await ResolveSourceAsync(model.SourceName);
    job.SourceId = job.Source?.Id;
  }

  private async Task<Companies?> ResolveCompanyAsync(string? name)
  {
    if (string.IsNullOrWhiteSpace(name))
    {
      return null;
    }

    var company = await _context.Companies.FirstOrDefaultAsync(c => c.Name == name);
    if (company != null)
    {
      return company;
    }

    company = new Companies { Name = name };
    _context.Companies.Add(company);
    await _context.SaveChangesAsync();
    return company;
  }

  private async Task<Sources?> ResolveSourceAsync(string? name)
  {
    if (string.IsNullOrWhiteSpace(name))
    {
      return null;
    }

    var source = await _context.Sources.FirstOrDefaultAsync(s => s.Name == name);
    if (source != null)
    {
      return source;
    }

    source = new Sources { Name = name };
    _context.Sources.Add(source);
    await _context.SaveChangesAsync();
    return source;
  }
}
