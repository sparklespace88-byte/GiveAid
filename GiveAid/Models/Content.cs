using System.ComponentModel.DataAnnotations;

namespace GiveAid.Models;

public class GalleryItem
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Caption { get; set; }

    [Required, StringLength(300)]
    public string ImagePath { get; set; } = string.Empty;

    [StringLength(60)]
    public string? Category { get; set; }

    [Range(0, 100)]
    public int DisplayOrder { get; set; }

    public bool IsPublished { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

public class AboutSection
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [StringLength(160)]
    public string? Subtitle { get; set; }

    [Required, StringLength(4000)]
    public string Content { get; set; } = string.Empty;

    [StringLength(60)]
    public string? Icon { get; set; }

    [Range(0, 100)]
    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

public class ContactMessage
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(160), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Subject { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Message { get; set; } = string.Empty;

    public bool IsRead { get; set; }

    [StringLength(1000)]
    public string? AdminNotes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
