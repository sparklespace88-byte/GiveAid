using System.ComponentModel.DataAnnotations;

namespace GiveAid.Models;

public class Partner
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? LogoPath { get; set; }

    [Required, StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [StringLength(250), Url]
    public string? WebsiteUrl { get; set; }

    public bool IsActive { get; set; } = true;

    [Range(0, 100)]
    public int DisplayOrder { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
