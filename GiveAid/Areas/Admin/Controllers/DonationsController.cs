using GiveAid.Data;
using GiveAid.Models;
using GiveAid.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Areas.Admin.Controllers;

public class DonationsController : AdminBaseController
{
    private readonly GiveAidDbContext _db;
    private readonly IAuditService _audit;

    public DonationsController(GiveAidDbContext db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<IActionResult> Index(string? search, string? status, int? causeId, int page = 1)
    {
        ViewData["Title"] = "Manage donations";
        var query = _db.Donations
            .AsNoTracking()
            .Include(d => d.Cause)
            .Include(d => d.User)
            .Include(d => d.Transaction)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(d => d.DonorName.Contains(term) || d.DonorEmail.Contains(term) || d.Reference.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status) && DonationStatuses.All.Contains(status))
        {
            query = query.Where(d => d.Status == status);
        }

        if (causeId is > 0)
        {
            query = query.Where(d => d.CauseId == causeId);
        }

        ViewBag.Search = search;
        ViewBag.Status = status;
        ViewBag.CauseId = causeId;
        ViewBag.Statuses = DonationStatuses.All;
        ViewBag.Causes = await _db.DonationCauses.AsNoTracking().OrderBy(c => c.Title).ToListAsync();

        return View(await PagedList<Donation>.CreateAsync(query.OrderByDescending(d => d.CreatedAt), page, 12));
    }

    public async Task<IActionResult> Details(int id)
    {
        var donation = await _db.Donations
            .AsNoTracking()
            .Include(d => d.Cause)
            .Include(d => d.User)
            .Include(d => d.Transaction)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (donation is null) return NotFound();

        ViewData["Title"] = "Donation details";
        return View(donation);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRefunded(int id)
    {
        var donation = await _db.Donations.Include(d => d.Cause).FirstOrDefaultAsync(d => d.Id == id);
        if (donation is null) return NotFound();

        if (donation.Status != DonationStatuses.Succeeded)
        {
            TempData["Error"] = "Only a successful donation can be marked as refunded.";
            return RedirectToAction(nameof(Details), new { id });
        }

        donation.Status = DonationStatuses.Refunded;
        donation.UpdatedAt = DateTime.UtcNow;
        donation.Cause.RaisedAmount = Math.Max(0, donation.Cause.RaisedAmount - donation.Amount);
        donation.Cause.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        await _audit.LogAsync("Marked donation refunded", "Donation", donation.Id.ToString(),
            $"Reference {donation.Reference}, amount {donation.Amount:0.00}");

        TempData["Success"] = $"Donation {donation.Reference} is now marked as refunded and the cause total was reduced.";
        return RedirectToAction(nameof(Details), new { id });
    }
}
