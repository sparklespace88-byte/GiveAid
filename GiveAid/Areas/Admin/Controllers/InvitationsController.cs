using GiveAid.Data;
using GiveAid.Models;
using GiveAid.Services;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Areas.Admin.Controllers;

public class InvitationsController : AdminBaseController
{
    private readonly GiveAidDbContext _db;
    private readonly IAuditService _audit;

    public InvitationsController(GiveAidDbContext db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<IActionResult> Index(string? status, int page = 1)
    {
        ViewData["Title"] = "Invitations";
        var query = _db.Invitations.AsNoTracking().Include(i => i.User).AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && InvitationStatuses.All.Contains(status))
            query = query.Where(i => i.Status == status);

        ViewBag.Status = status;
        ViewBag.Statuses = InvitationStatuses.All;

        return View(await PagedList<Invitation>.CreateAsync(query.OrderByDescending(i => i.CreatedAt), page, 10));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new InvitationFormViewModel();
        await PopulateMembersAsync(model);
        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InvitationFormViewModel model)
    {
        await PopulateMembersAsync(model);

        if (!ModelState.IsValid) return View("Form", model);

        var invitation = new Invitation
        {
            Title = model.Title.Trim(),
            Description = model.Description.Trim(),
            EventDate = model.EventDate,
            Location = model.Location?.Trim(),
            UserId = model.UserId is > 0 ? model.UserId : null,
            Status = InvitationStatuses.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _db.Invitations.Add(invitation);
        await _db.SaveChangesAsync();
        await _audit.LogAsync("Created invitation", "Invitation", invitation.Id.ToString(), invitation.Title);

        TempData["Success"] = invitation.UserId is null
            ? $"“{invitation.Title}” was sent to all members."
            : $"“{invitation.Title}” was sent to the selected member.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var invitation = await _db.Invitations.FindAsync(id);
        if (invitation is null) return NotFound();

        var model = new InvitationFormViewModel
        {
            Id = invitation.Id,
            Title = invitation.Title,
            Description = invitation.Description,
            EventDate = invitation.EventDate,
            Location = invitation.Location,
            UserId = invitation.UserId,
            Status = invitation.Status
        };
        await PopulateMembersAsync(model);
        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, InvitationFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var invitation = await _db.Invitations.FindAsync(id);
        if (invitation is null) return NotFound();

        await PopulateMembersAsync(model);

        if (!ModelState.IsValid) return View("Form", model);

        invitation.Title = model.Title.Trim();
        invitation.Description = model.Description.Trim();
        invitation.EventDate = model.EventDate;
        invitation.Location = model.Location?.Trim();
        invitation.UserId = model.UserId is > 0 ? model.UserId : null;
        if (InvitationStatuses.All.Contains(model.Status))
            invitation.Status = model.Status;

        await _db.SaveChangesAsync();
        await _audit.LogAsync("Updated invitation", "Invitation", invitation.Id.ToString(), invitation.Title);

        TempData["Success"] = $"“{invitation.Title}” was updated.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateMembersAsync(InvitationFormViewModel model)
    {
        model.Members = await _db.Users
            .AsNoTracking()
            .Include(u => u.Role)
            .Where(u => u.Role.Name == Roles.Member && u.IsActive)
            .OrderBy(u => u.FullName)
            .ToListAsync();
    }
}
