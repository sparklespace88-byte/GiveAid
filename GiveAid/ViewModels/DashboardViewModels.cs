using System.ComponentModel.DataAnnotations;
using GiveAid.Models;

namespace GiveAid.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalMembers { get; set; }
    public int ActiveMembers { get; set; }
    public int TotalDonations { get; set; }
    public decimal TotalDonationAmount { get; set; }
    public int SuccessfulDonations { get; set; }
    public int ActiveNgos { get; set; }
    public int TotalPartners { get; set; }
    public int TotalProgrammes { get; set; }
    public int ActiveCauses { get; set; }
    public int PendingQueries { get; set; }
    public int UnreadMessages { get; set; }
    public int GalleryItems { get; set; }
    public int PendingInterests { get; set; }

    public List<string> MonthLabels { get; set; } = new();
    public List<decimal> MonthAmounts { get; set; } = new();
    public List<string> CategoryLabels { get; set; } = new();
    public List<decimal> CategoryAmounts { get; set; } = new();

    public List<Donation> RecentDonations { get; set; } = new();
    public List<User> RecentMembers { get; set; } = new();
    public List<Query> PendingQueryList { get; set; } = new();
}

public class MemberDashboardViewModel
{
    public decimal TotalDonated { get; set; }
    public int DonationCount { get; set; }
    public int InterestCount { get; set; }
    public int PendingQueryCount { get; set; }
    public int InvitationCount { get; set; }
    public int PendingInvitationCount { get; set; }

    public List<Donation> RecentDonations { get; set; } = new();
    public List<ProgrammeInterest> Interests { get; set; } = new();
    public List<Query> Queries { get; set; } = new();
    public List<Invitation> Invitations { get; set; } = new();
}

public class AdminQueryReplyViewModel
{
    public int QueryId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Status { get; set; } = QueryStatuses.Open;
    public string MemberName { get; set; } = string.Empty;
    public string MemberEmail { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<QueryReply> Replies { get; set; } = new();

    [Required(ErrorMessage = "Please write a reply.")]
    [StringLength(2000, MinimumLength = 5, ErrorMessage = "The reply must be at least 5 characters.")]
    [Display(Name = "Reply")]
    public string ReplyMessage { get; set; } = string.Empty;

    [Required]
    public string NewStatus { get; set; } = QueryStatuses.InProgress;
}
