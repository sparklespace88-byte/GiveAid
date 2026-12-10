using System.ComponentModel.DataAnnotations;

namespace GiveAid.Models;

public class ProgrammeCategory
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }

    public ICollection<Programme> Programmes { get; set; } = new List<Programme>();
}

public class Programme
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(4000)]
    public string Description { get; set; } = string.Empty;

    public int CategoryId { get; set; }
    public ProgrammeCategory Category { get; set; } = null!;

    public int? NgoId { get; set; }
    public Ngo? Ngo { get; set; }

    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; } = DateTime.Today.AddMonths(3);

    [Required, StringLength(200)]
    public string Location { get; set; } = string.Empty;

    [StringLength(300)]
    public string? ImagePath { get; set; }

    [Required, StringLength(40)]
    public string Status { get; set; } = ProgrammeStatuses.Upcoming;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<ProgrammeInterest> Interests { get; set; } = new List<ProgrammeInterest>();
}

public class ProgrammeInterest
{
    public int Id { get; set; }

    public int ProgrammeId { get; set; }
    public Programme Programme { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [StringLength(500)]
    public string? Message { get; set; }

    [Required, StringLength(40)]
    public string Status { get; set; } = InterestStatuses.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
