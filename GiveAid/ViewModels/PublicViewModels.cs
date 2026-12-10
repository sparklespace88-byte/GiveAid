using System.ComponentModel.DataAnnotations;
using GiveAid.Models;

namespace GiveAid.ViewModels;

public class HomeViewModel
{
    public IReadOnlyList<DonationCause> FeaturedCauses { get; set; } = new List<DonationCause>();
    public IReadOnlyList<Programme> FeaturedProgrammes { get; set; } = new List<Programme>();
    public IReadOnlyList<Partner> Partners { get; set; } = new List<Partner>();
    public IReadOnlyList<GalleryItem> GalleryItems { get; set; } = new List<GalleryItem>();
    public AboutSection? AboutPreview { get; set; }

    public decimal TotalRaised { get; set; }
    public int DonationCount { get; set; }
    public int ActiveProgrammeCount { get; set; }
    public int PartnerNgoCount { get; set; }
    public int MembersHelped { get; set; }
}

public class MyQueriesViewModel
{
    public IReadOnlyList<Query> Queries { get; set; } = new List<Query>();
    public QueryFormViewModel Form { get; set; } = new();
}

public class DonateViewModel
{
    [Required(ErrorMessage = "Please select a cause.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a cause.")]
    [Display(Name = "Cause")]
    public int CauseId { get; set; }

    [Required(ErrorMessage = "Please enter the donor name.")]
    [StringLength(120, MinimumLength = 2)]
    [Display(Name = "Full name")]
    public string DonorName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter the donor email.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(160)]
    [Display(Name = "Email address")]
    public string DonorEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter a donation amount.")]
    [Range(1, 1000000, ErrorMessage = "Donation amount must be between 1 and 1,000,000.")]
    [DataType(DataType.Currency)]
    public decimal Amount { get; set; } = 50;

    [StringLength(500, ErrorMessage = "The message cannot exceed 500 characters.")]
    [Display(Name = "Message (optional)")]
    public string? Message { get; set; }

    [Display(Name = "Donate anonymously (hide my name from public lists)")]
    public bool IsAnonymous { get; set; }

    public IReadOnlyList<DonationCause> Causes { get; set; } = new List<DonationCause>();
}

public class DonationHistoryViewModel
{
    public IReadOnlyList<Donation> Donations { get; set; } = new List<Donation>();
    public decimal TotalDonated => Donations.Where(d => d.Status == DonationStatuses.Succeeded).Sum(d => d.Amount);
}

public class QueryFormViewModel
{
    [Required(ErrorMessage = "Please enter a subject.")]
    [StringLength(150, MinimumLength = 4)]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please describe your query.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Please provide at least 10 characters.")]
    public string Message { get; set; } = string.Empty;
}

public class ContactFormViewModel
{
    [Required(ErrorMessage = "Please enter your full name.")]
    [StringLength(120, MinimumLength = 3)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your email address.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(160)]
    [Display(Name = "Email address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter a subject.")]
    [StringLength(150, MinimumLength = 4)]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your message.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Please provide at least 10 characters.")]
    public string Message { get; set; } = string.Empty;
}
