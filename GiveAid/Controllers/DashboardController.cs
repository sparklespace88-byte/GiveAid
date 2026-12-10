using System.Security.Claims;
using GiveAid.Data;
using GiveAid.Models;
using GiveAid.Services;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Controllers;

[Authorize(Policy = "MemberArea")]
public class DashboardController : Controller
{
    private readonly GiveAidDbContext _db;
    private readonly IDashboardService _dashboardService;

    public DashboardController(GiveAidDbContext db, IDashboardService dashboardService)
    {
        _db = db;
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index()
    {
        if (User.IsInRole(Roles.Admin))
        {
            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        }

        ViewData["Title"] = "My dashboard";
        var model = await _dashboardService.GetMemberDashboardAsync(CurrentUserId());
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Donations()
    {
        ViewData["Title"] = "My donations";
        var donations = await _db.Donations
            .AsNoTracking()
            .Include(d => d.Cause)
            .Include(d => d.Transaction)
            .Where(d => d.UserId == CurrentUserId())
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();

        return View(donations);
    }

    [HttpGet]
    public async Task<IActionResult> Interests()
    {
        ViewData["Title"] = "My programme interests";
        var interests = await _db.ProgrammeInterests
            .AsNoTracking()
            .Include(i => i.Programme).ThenInclude(p => p.Category)
            .Include(i => i.Programme).ThenInclude(p => p.Ngo)
            .Where(i => i.UserId == CurrentUserId())
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

        return View(interests);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelInterest(int id)
    {
        var interest = await _db.ProgrammeInterests
            .FirstOrDefaultAsync(i => i.Id == id && i.UserId == CurrentUserId());

        if (interest is null) return NotFound();

        interest.Status = InterestStatuses.Cancelled;
        interest.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        TempData["Success"] = "Your interest registration has been cancelled.";
        return RedirectToAction(nameof(Interests));
    }

    [HttpGet]
    public async Task<IActionResult> Queries()
    {
        ViewData["Title"] = "My queries";
        return View(new MyQueriesViewModel
        {
            Queries = await MemberQueriesAsync(),
            Form = new QueryFormViewModel()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateQuery(QueryFormViewModel model)
    {
        ViewData["Title"] = "My queries";

        if (!ModelState.IsValid)
        {
            return View("Queries", new MyQueriesViewModel
            {
                Queries = await MemberQueriesAsync(),
                Form = model
            });
        }

        _db.Queries.Add(new Query
        {
            UserId = CurrentUserId(),
            Subject = model.Subject.Trim(),
            Message = model.Message.Trim(),
            Status = QueryStatuses.Open,
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        TempData["Success"] = "Your query has been submitted. Our team will respond in your dashboard.";
        return RedirectToAction(nameof(Queries));
    }

    [HttpGet]
    public async Task<IActionResult> QueryDetails(int id)
    {
        var query = await _db.Queries
            .AsNoTracking()
            .Include(q => q.Replies).ThenInclude(r => r.AdminUser)
            .FirstOrDefaultAsync(q => q.Id == id && q.UserId == CurrentUserId());

        if (query is null) return NotFound();

        ViewData["Title"] = "Query details";
        return View(query);
    }

    [HttpGet]
    public async Task<IActionResult> Invitations()
    {
        ViewData["Title"] = "My invitations";
        var invitations = await _db.Invitations
            .AsNoTracking()
            .Where(i => i.UserId == null || i.UserId == CurrentUserId())
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

        return View(invitations);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RespondToInvitation(int id, string response)
    {
        var invitation = await _db.Invitations
            .FirstOrDefaultAsync(i => i.Id == id && (i.UserId == null || i.UserId == CurrentUserId()));

        if (invitation is null) return NotFound();

        if (invitation.UserId is null)
        {
            // Broadcast invitations are shared; responding creates a personal copy so that
            // one member's answer does not change another member's invitation.
            _db.Invitations.Add(new Invitation
            {
                Title = invitation.Title,
                Description = invitation.Description,
                EventDate = invitation.EventDate,
                Location = invitation.Location,
                UserId = CurrentUserId(),
                Status = InvitationStatuses.Pending,
                CreatedAt = DateTime.UtcNow
            });
            await _db.SaveChangesAsync();

            TempData["Info"] = "A personal copy of this invitation has been added to your dashboard so you can respond to it.";
            return RedirectToAction(nameof(Invitations));
        }

        invitation.Status = string.Equals(response, "accept", StringComparison.OrdinalIgnoreCase)
            ? InvitationStatuses.Accepted
            : InvitationStatuses.Declined;
        invitation.RespondedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        TempData["Success"] = invitation.Status == InvitationStatuses.Accepted
            ? "Thank you — your attendance has been confirmed."
            : "Your response has been recorded.";

        return RedirectToAction(nameof(Invitations));
    }

    private int CurrentUserId() =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    private async Task<List<Query>> MemberQueriesAsync() =>
        await _db.Queries
            .AsNoTracking()
            .Include(q => q.Replies)
            .Where(q => q.UserId == CurrentUserId())
            .OrderByDescending(q => q.CreatedAt)
            .ToListAsync();
}
