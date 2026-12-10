using System.Security.Claims;
using GiveAid.Data;
using GiveAid.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Controllers;

public class ProgrammesController : Controller
{
    private readonly GiveAidDbContext _db;

    public ProgrammesController(GiveAidDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(int? categoryId, string? status, string? search)
    {
        var query = _db.Programmes
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Ngo)
            .AsQueryable();

        if (categoryId is > 0)
        {
            query = query.Where(p => p.CategoryId == categoryId);
        }

        if (!string.IsNullOrWhiteSpace(status) && ProgrammeStatuses.All.Contains(status))
        {
            query = query.Where(p => p.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.Title.Contains(term) || p.Location.Contains(term));
        }

        ViewData["Title"] = "Our programmes";
        ViewBag.Categories = await _db.ProgrammeCategories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        ViewBag.CategoryId = categoryId;
        ViewBag.Status = status;
        ViewBag.Search = search;

        var programmes = await query.OrderBy(p => p.Status == ProgrammeStatuses.Ongoing ? 0 : 1)
            .ThenBy(p => p.StartDate)
            .ToListAsync();

        return View(programmes);
    }

    public async Task<IActionResult> Details(int id)
    {
        var programme = await _db.Programmes
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Ngo)
            .Include(p => p.Interests)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (programme is null) return NotFound();

        ViewData["Title"] = programme.Title;

        if (User.Identity?.IsAuthenticated == true && User.IsInRole(Roles.Member) &&
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            ViewBag.HasExpressedInterest = programme.Interests.Any(i => i.UserId == userId);
        }
        else
        {
            ViewBag.HasExpressedInterest = false;
        }

        ViewBag.InterestCount = programme.Interests.Count(i => i.Status != InterestStatuses.Cancelled);
        return View(programme);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Member)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegisterInterest(int id, string? message)
    {
        var programme = await _db.Programmes.FirstOrDefaultAsync(p => p.Id == id);
        if (programme is null) return NotFound();

        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Challenge();
        }

        if (await _db.ProgrammeInterests.AnyAsync(i => i.ProgrammeId == id && i.UserId == userId))
        {
            TempData["Error"] = "You have already registered interest in this programme.";
            return RedirectToAction(nameof(Details), new { id });
        }

        _db.ProgrammeInterests.Add(new ProgrammeInterest
        {
            ProgrammeId = id,
            UserId = userId,
            Message = message?.Trim(),
            Status = InterestStatuses.Pending,
            CreatedAt = DateTime.UtcNow
        });

        try
        {
            await _db.SaveChangesAsync();
            TempData["Success"] = "Thank you. Your interest has been registered and the programme team will contact you.";
        }
        catch (DbUpdateException)
        {
            // Unique index (UserId, ProgrammeId) guards against duplicate submissions.
            TempData["Error"] = "You have already registered interest in this programme.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }
}
