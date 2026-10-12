using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LXGaming.CursedAnalytics.Storage.Models;

public class ProjectDownload {

    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; init; }

    [Required]
    public long ProjectId { get; init; }

    [Required]
    public DateTime Timestamp { get; init; }

    [Required]
    public long Value { get; init; }

    public virtual Project Project { get; init; } = null!;
}