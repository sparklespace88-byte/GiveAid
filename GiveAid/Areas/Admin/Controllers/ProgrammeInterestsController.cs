using GiveAid.Data;
using GiveAid.Models;
using GiveAid.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Areas.Admin.Controllers;

public class ProgrammeInterestsController : AdminBaseController
{
    private readonly GiveAidDbContext _db;
    private readonly IAuditService _audit;

    public ProgrammeInterestsController(GiveAidDbContext db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<IActionResult> Index(string? search, string? status, int page = 1)
    {
        ViewData["Title"] = "Programme interests";
        var query = _db.ProgrammeInterests
            .AsNoTracking()
            .Include(i => i.Programme)
            .Include(i => i.User)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(i => i.User.FullName.Contains(term) ||
                                     i.User.Email.Contains(term) ||
                                     i.Programme.Title.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status) && InterestStatuses.All.Contains(status))
            query = query.Where(i => i.Status == status);

        ViewBag.Search = search;
        ViewBag.Status = status;
        ViewBag.Statuses = InterestStatuses.All;

        return View(await PagedList<ProgrammeInterest>.CreateAsync(
            query.OrderByDescending(i => i.CreatedAt), page, 12));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        var interest = await _db.ProgrammeInterests
            .Include(i => i.User)
            .Include(i => i.Programme)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (interest is null) return NotFound();

        if (!InterestStatuses.All.Contains(status))
        {
            TempData["Error"] = "That interest status is not recognised.";
            return RedirectToAction(nameof(Index));
        }

        interest.Status = status;
        interest.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await _audit.LogAsync($"Set programme interest to {status}", "ProgrammeInterest",
            interest.Id.ToString(), $"{interest.User.Email} → {interest.Programme.Title}");

        TempData["Success"] = $"Interest from {interest.User.FullName} is now {status}.";
        return RedirectToAction(nameof(Index));
    }
}
