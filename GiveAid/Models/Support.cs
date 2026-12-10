using System.ComponentModel.DataAnnotations;

namespace GiveAid.Models;

public class Query
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [Required, StringLength(150)]
    public string Subject { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Message { get; set; } = string.Empty;

    [Required, StringLength(40)]
    public string Status { get; set; } = QueryStatuses.Open;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<QueryReply> Replies { get; set; } = new List<QueryReply>();
}

public class QueryReply
{
    public int Id { get; set; }

    public int QueryId { get; set; }
    public Query Query { get; set; } = null!;

    public int AdminUserId { get; set; }
    public User AdminUser { get; set; } = null!;

    [Required, StringLength(2000)]
    public string Message { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Invitation
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [DataType(DataType.DateTime)]
    public DateTime EventDate { get; set; } = DateTime.Today.AddDays(14);

    [StringLength(200)]
    public string? Location { get; set; }

    // Null means the invitation goes to every active member.
    public int? UserId { get; set; }
    public User? User { get; set; }

    [Required, StringLength(40)]
    public string Status { get; set; } = InvitationStatuses.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? RespondedAt { get; set; }
}

public class AuditLog
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    [StringLength(160)]
    public string? UserEmail { get; set; }

    [Required, StringLength(120)]
    public string Action { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string EntityName { get; set; } = string.Empty;

    [StringLength(40)]
    public string? EntityId { get; set; }

    [StringLength(1000)]
    public string? Details { get; set; }

    [StringLength(60)]
    public string? IpAddress { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
