using System.ComponentModel.DataAnnotations;

namespace GiveAid.Models;

public class User
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(160), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string PasswordHash { get; set; } = string.Empty;

    [StringLength(30)]
    public string? PhoneNumber { get; set; }

    [StringLength(250)]
    public string? Address { get; set; }

    [StringLength(300)]
    public string? ProfileImagePath { get; set; }

    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;

    public bool IsActive { get; set; } = true;

    public bool TermsAccepted { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }

    // SHA-256 of the single-use reset token. The raw token is never stored.
    [StringLength(128)]
    public string? PasswordResetTokenHash { get; set; }
    public DateTime? PasswordResetExpiresAt { get; set; }

    public ICollection<Donation> Donations { get; set; } = new List<Donation>();
    public ICollection<ProgrammeInterest> ProgrammeInterests { get; set; } = new List<ProgrammeInterest>();
    public ICollection<Query> Queries { get; set; } = new List<Query>();
    public ICollection<Invitation> Invitations { get; set; } = new List<Invitation>();
}
