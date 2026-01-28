using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkHive2.Api.Models;

public class Bookmarks
{
  [Key]
  public int Id { get; set; }

  public int UserId { get; set; }
  [ForeignKey(nameof(UserId))]
  [InverseProperty(nameof(Users.Bookmarks))]
  public Users? User { get; set; }

  public int JobId { get; set; }
  [ForeignKey(nameof(JobId))]
  [InverseProperty(nameof(Jobs.Bookmarks))]
  public Jobs? Job { get; set; }
}
