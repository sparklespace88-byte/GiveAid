using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GiveAid.Models;

public class Donation
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string DonorName { get; set; } = string.Empty;

    [Required, StringLength(160), EmailAddress]
    public string DonorEmail { get; set; } = string.Empty;

    public int? UserId { get; set; }
    public User? User { get; set; }

    public int CauseId { get; set; }
    public DonationCause Cause { get; set; } = null!;

    [Column(TypeName = "decimal(18,2)")]
    [Range(1, 1000000, ErrorMessage = "Donation amount must be between 1 and 1,000,000.")]
    public decimal Amount { get; set; }

    [StringLength(500)]
    public string? Message { get; set; }

    public bool IsAnonymous { get; set; }

    [Required, StringLength(40)]
    public string Status { get; set; } = DonationStatuses.Pending;

    [Required, StringLength(40)]
    public string Reference { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public DonationTransaction? Transaction { get; set; }
}

// Outcome of the simulated payment gateway. No card data is stored anywhere.
public class DonationTransaction
{
    public int Id { get; set; }

    public int DonationId { get; set; }
    public Donation Donation { get; set; } = null!;

    [Required, StringLength(60)]
    public string ProviderReference { get; set; } = string.Empty;

    [Required, StringLength(40)]
    public string Status { get; set; } = DonationStatuses.Pending;

    [Required, StringLength(60)]
    public string PaymentMethod { get; set; } = "Simulated Card";

    [StringLength(250)]
    public string? FailureReason { get; set; }

    public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
}
