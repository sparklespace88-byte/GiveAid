using System.Diagnostics;
using GiveAid.Data;
using GiveAid.Models;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Controllers;

public class HomeController : Controller
{
    private readonly GiveAidDbContext _db;
    private readonly ILogger<HomeController> _logger;

    public HomeController(GiveAidDbContext db, ILogger<HomeController> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel
        {
            FeaturedCauses = await _db.DonationCauses
                .Where(c => c.IsActive)
                .OrderByDescending(c => c.IsFeatured)
                .ThenBy(c => c.Id)
                .Take(3)
                .ToListAsync(),
            FeaturedProgrammes = await _db.Programmes
                .Include(p => p.Category)
                .Include(p => p.Ngo)
                .Where(p => p.Status == ProgrammeStatuses.Ongoing || p.Status == ProgrammeStatuses.Upcoming)
                .OrderBy(p => p.StartDate)
                .Take(3)
                .ToListAsync(),
            Partners = await _db.Partners
                .Where(p => p.IsActive)
                .OrderBy(p => p.DisplayOrder)
                .Take(6)
                .ToListAsync(),
            GalleryItems = await _db.GalleryItems
                .Where(g => g.IsPublished)
                .OrderBy(g => g.DisplayOrder)
                .Take(6)
                .ToListAsync(),
            AboutPreview = await _db.AboutSections
                .Where(a => a.IsActive)
                .OrderBy(a => a.DisplayOrder)
                .FirstOrDefaultAsync(),
            TotalRaised = await _db.Donations
                .Where(d => d.Status == DonationStatuses.Succeeded)
                .SumAsync(d => (decimal?)d.Amount) ?? 0m,
            DonationCount = await _db.Donations.CountAsync(d => d.Status == DonationStatuses.Succeeded),
            ActiveProgrammeCount = await _db.Programmes.CountAsync(p => p.Status == ProgrammeStatuses.Ongoing || p.Status == ProgrammeStatuses.Upcoming),
            PartnerNgoCount = await _db.Ngos.CountAsync(n => n.IsActive),
            MembersHelped = await _db.ProgrammeInterests.CountAsync()
        };

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(int? code)
    {
        if (code == 404)
        {
            Response.StatusCode = 404;
            ViewData["Title"] = "Page not found";
            return View("NotFound");
        }

        ViewData["Title"] = "Something went wrong";
        ViewData["RequestId"] = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        _logger.LogWarning("Error page rendered. RequestId: {RequestId}", ViewData["RequestId"]);
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Privacy()
    {
        ViewData["Title"] = "Privacy policy";
        return View();
    }
}
