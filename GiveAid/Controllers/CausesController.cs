using GiveAid.Data;
using GiveAid.Models;
using GiveAid.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Controllers;

public class CausesController : Controller
{
    private readonly GiveAidDbContext _db;

    public CausesController(GiveAidDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? category, string? search, int page = 1)
    {
        var query = _db.DonationCauses.AsNoTracking().Where(c => c.IsActive);

        if (!string.IsNullOrWhiteSpace(category) && CauseCategories.All.Contains(category))
        {
            query = query.Where(c => c.Category == category);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(c => c.Title.Contains(term) || c.ShortDescription.Contains(term));
        }

        ViewData["Title"] = "Our causes";
        ViewBag.Category = category;
        ViewBag.Search = search;
        ViewBag.Categories = CauseCategories.All;

        var model = await PagedList<DonationCause>.CreateAsync(
            query.OrderByDescending(c => c.IsFeatured).ThenByDescending(c => c.CreatedAt), page, 9);

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var cause = await _db.DonationCauses.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id && c.IsActive);
        if (cause is null) return NotFound();

        ViewData["Title"] = cause.Title;
        ViewBag.RelatedCauses = await _db.DonationCauses
            .AsNoTracking()
            .Where(c => c.IsActive && c.Id != id && c.Category == cause.Category)
            .Take(3)
            .ToListAsync();

        return View(cause);
    }
}
