using System.ComponentModel.DataAnnotations;
using GiveAid.Models;
using Microsoft.AspNetCore.Http;

namespace GiveAid.ViewModels;

public class CauseFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(150, MinimumLength = 4)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(1000, MinimumLength = 10)]
    [Display(Name = "Short description")]
    public string ShortDescription { get; set; } = string.Empty;

    [Required, StringLength(4000, MinimumLength = 20)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Category")]
    public string Category { get; set; } = CauseCategories.Children;

    [Range(1, 100000000, ErrorMessage = "Target amount must be greater than zero.")]
    [Display(Name = "Target amount")]
    public decimal TargetAmount { get; set; } = 10000;

    [Range(0, 100000000)]
    [Display(Name = "Raised amount")]
    public decimal RaisedAmount { get; set; }

    public string? ExistingImagePath { get; set; }

    [Display(Name = "Cause image")]
    public IFormFile? ImageFile { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Featured on home page")]
    public bool IsFeatured { get; set; }
}

public class NgoFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(150, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(2000, MinimumLength = 20)]
    public string Description { get; set; } = string.Empty;

    [EmailAddress, StringLength(160)]
    public string? Email { get; set; }

    [StringLength(30)]
    public string? Phone { get; set; }

    [StringLength(250)]
    public string? Address { get; set; }

    [Url, StringLength(250)]
    [Display(Name = "Website URL")]
    public string? WebsiteUrl { get; set; }

    public string? ExistingLogoPath { get; set; }

    [Display(Name = "Logo")]
    public IFormFile? LogoFile { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}

public class PartnerFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(1000, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;

    [Url, StringLength(250)]
    [Display(Name = "Website URL")]
    public string? WebsiteUrl { get; set; }

    [Range(0, 100)]
    [Display(Name = "Display order")]
    public int DisplayOrder { get; set; }

    public string? ExistingLogoPath { get; set; }

    [Display(Name = "Logo")]
    public IFormFile? LogoFile { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}

public class ProgrammeFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(150, MinimumLength = 4)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(4000, MinimumLength = 20)]
    public string Description { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Please select a category.")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Display(Name = "Delivering NGO")]
    public int? NgoId { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Start date")]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "End date")]
    public DateTime EndDate { get; set; } = DateTime.Today.AddMonths(3);

    [Required, StringLength(200)]
    public string Location { get; set; } = string.Empty;

    [Required]
    public string Status { get; set; } = ProgrammeStatuses.Upcoming;

    public string? ExistingImagePath { get; set; }

    [Display(Name = "Programme image")]
    public IFormFile? ImageFile { get; set; }

    public List<ProgrammeCategory> Categories { get; set; } = new();
    public List<Ngo> Ngos { get; set; } = new();
}

public class GalleryFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(120, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Caption { get; set; }

    [StringLength(60)]
    public string? Category { get; set; }

    [Range(0, 100)]
    [Display(Name = "Display order")]
    public int DisplayOrder { get; set; }

    [Display(Name = "Published")]
    public bool IsPublished { get; set; } = true;

    public string? ExistingImagePath { get; set; }

    [Display(Name = "Image")]
    public IFormFile? ImageFile { get; set; }
}

public class InvitationFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(150, MinimumLength = 4)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(2000, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;

    [DataType(DataType.DateTime)]
    [Display(Name = "Event date")]
    public DateTime EventDate { get; set; } = DateTime.Today.AddDays(14).AddHours(10);

    [StringLength(200)]
    public string? Location { get; set; }

    [Display(Name = "Send to")]
    public int? UserId { get; set; }

    [Required]
    public string Status { get; set; } = InvitationStatuses.Pending;

    public List<User> Members { get; set; } = new();
}

public class MemberFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(120, MinimumLength = 3)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(160)]
    [Display(Name = "Email address")]
    public string Email { get; set; } = string.Empty;

    [Phone, StringLength(30)]
    [Display(Name = "Phone number")]
    public string? PhoneNumber { get; set; }

    [StringLength(250)]
    public string? Address { get; set; }

    [Display(Name = "Active account")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Role")]
    public int RoleId { get; set; }

    [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string? Password { get; set; }

    public List<Role> Roles { get; set; } = new();
}

public class AboutSectionFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(120, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [StringLength(160)]
    public string? Subtitle { get; set; }

    [Required, StringLength(4000, MinimumLength = 20)]
    public string Content { get; set; } = string.Empty;

    [StringLength(60)]
    [Display(Name = "Icon name (Bootstrap Icons, e.g. heart)")]
    public string? Icon { get; set; }

    [Range(0, 100)]
    [Display(Name = "Display order")]
    public int DisplayOrder { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}

public class ProgrammeCategoryFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(80, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }
}
