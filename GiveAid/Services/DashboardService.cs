using GiveAid.Data;
using GiveAid.Models;
using GiveAid.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Services;

public interface IDashboardService
{
    Task<AdminDashboardViewModel> GetAdminDashboardAsync();
    Task<MemberDashboardViewModel> GetMemberDashboardAsync(int userId);
}

public class DashboardService : IDashboardService
{
    private readonly GiveAidDbContext _db;

    public DashboardService(GiveAidDbContext db)
    {
        _db = db;
    }

    public async Task<AdminDashboardViewModel> GetAdminDashboardAsync()
    {
        var sixMonthsAgo = DateTime.UtcNow.AddMonths(-5);
        var chartStart = new DateTime(sixMonthsAgo.Year, sixMonthsAgo.Month, 1);

        var monthly = await _db.Donations
            .Where(d => d.Status == DonationStatuses.Succeeded && d.CreatedAt >= chartStart)
            .GroupBy(d => new { d.CreatedAt.Year, d.CreatedAt.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Total = g.Sum(d => d.Amount) })
            .ToListAsync();

        var categoryTotals = await _db.Donations
            .Where(d => d.Status == DonationStatuses.Succeeded)
            .GroupBy(d => d.Cause.Category)
            .Select(g => new { Category = g.Key, Total = g.Sum(d => d.Amount) })
            .ToListAsync();

        var model = new AdminDashboardViewModel
        {
            TotalMembers = await _db.Users.CountAsync(u => u.Role.Name == Roles.Member),
            ActiveMembers = await _db.Users.CountAsync(u => u.Role.Name == Roles.Member && u.IsActive),
            TotalDonations = await _db.Donations.CountAsync(),
            TotalDonationAmount = await _db.Donations
                .Where(d => d.Status == DonationStatuses.Succeeded)
                .SumAsync(d => (decimal?)d.Amount) ?? 0m,
            SuccessfulDonations = await _db.Donations.CountAsync(d => d.Status == DonationStatuses.Succeeded),
            ActiveNgos = await _db.Ngos.CountAsync(n => n.IsActive),
            TotalPartners = await _db.Partners.CountAsync(),
            TotalProgrammes = await _db.Programmes.CountAsync(),
            ActiveCauses = await _db.DonationCauses.CountAsync(c => c.IsActive),
            PendingQueries = await _db.Queries.CountAsync(q => q.Status == QueryStatuses.Open || q.Status == QueryStatuses.InProgress),
            UnreadMessages = await _db.ContactMessages.CountAsync(c => !c.IsRead),
            GalleryItems = await _db.GalleryItems.CountAsync(),
            PendingInterests = await _db.ProgrammeInterests.CountAsync(i => i.Status == InterestStatuses.Pending),
            RecentDonations = await _db.Donations
                .Include(d => d.Cause)
                .OrderByDescending(d => d.CreatedAt)
                .Take(8)
                .ToListAsync(),
            RecentMembers = await _db.Users
                .Include(u => u.Role)
                .Where(u => u.Role.Name == Roles.Member)
                .OrderByDescending(u => u.CreatedAt)
                .Take(6)
                .ToListAsync(),
            PendingQueryList = await _db.Queries
                .Include(q => q.User)
                .Where(q => q.Status == QueryStatuses.Open)
                .OrderByDescending(q => q.CreatedAt)
                .Take(6)
                .ToListAsync()
        };

        for (var i = 0; i < 6; i++)
        {
            var month = chartStart.AddMonths(i);
            model.MonthLabels.Add(month.ToString("MMM"));
            model.MonthAmounts.Add(monthly
                .Where(m => m.Year == month.Year && m.Month == month.Month)
                .Select(m => m.Total)
                .FirstOrDefault());
        }

        foreach (var item in categoryTotals.OrderByDescending(c => c.Total))
        {
            model.CategoryLabels.Add(item.Category);
            model.CategoryAmounts.Add(item.Total);
        }

        return model;
    }

    public async Task<MemberDashboardViewModel> GetMemberDashboardAsync(int userId)
    {
        var donations = await _db.Donations
            .Include(d => d.Cause)
            .Where(d => d.UserId == userId)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();

        var interests = await _db.ProgrammeInterests
            .Include(i => i.Programme).ThenInclude(p => p.Category)
            .Where(i => i.UserId == userId)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

        var queries = await _db.Queries
            .Include(q => q.Replies)
            .Where(q => q.UserId == userId)
            .OrderByDescending(q => q.CreatedAt)
            .ToListAsync();

        var invitations = await _db.Invitations
            .Where(i => i.UserId == null || i.UserId == userId)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

        return new MemberDashboardViewModel
        {
            TotalDonated = donations.Where(d => d.Status == DonationStatuses.Succeeded).Sum(d => d.Amount),
            DonationCount = donations.Count(d => d.Status == DonationStatuses.Succeeded),
            InterestCount = interests.Count,
            PendingQueryCount = queries.Count(q => q.Status != QueryStatuses.Resolved && q.Status != QueryStatuses.Closed),
            InvitationCount = invitations.Count,
            PendingInvitationCount = invitations.Count(i => i.Status == InvitationStatuses.Pending),
            RecentDonations = donations.Take(5).ToList(),
            Interests = interests,
            Queries = queries,
            Invitations = invitations
        };
    }
}
