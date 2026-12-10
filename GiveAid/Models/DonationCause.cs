using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GiveAid.Models;

public class DonationCause
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(1000)]
    public string ShortDescription { get; set; } = string.Empty;

    [Required, StringLength(4000)]
    public string Description { get; set; } = string.Empty;

    [Required, StringLength(40)]
    public string Category { get; set; } = CauseCategories.Children;

    [StringLength(300)]
    public string? ImagePath { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Range(1, 100000000, ErrorMessage = "Target amount must be greater than zero.")]
    public decimal TargetAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Range(0, 100000000)]
    public decimal RaisedAmount { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<Donation> Donations { get; set; } = new List<Donation>();

    [NotMapped]
    public decimal ProgressPercent => TargetAmount <= 0
        ? 0
        : Math.Round(Math.Min(100m, RaisedAmount / TargetAmount * 100m), 1);

    [NotMapped]
    public decimal RemainingAmount => Math.Max(0, TargetAmount - RaisedAmount);
}
