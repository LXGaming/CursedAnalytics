using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LXGaming.CursedAnalytics.Storage.Models;

public class ProjectPopularity {

    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; init; }

    [Required]
    public long ProjectId { get; init; }

    [Required]
    public DateTime Timestamp { get; init; }

    [Required]
    public long Rank { get; init; }

    [Obsolete]
    [Required]
    [Precision(26, 16)]
    public decimal Score { get; init; }

    [Required]
    public long ThumbsUp { get; init; }

    public virtual Project Project { get; init; } = null!;
}