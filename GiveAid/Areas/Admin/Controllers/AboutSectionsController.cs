using GiveAid.Data;
using GiveAid.Models;
using GiveAid.Services;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Areas.Admin.Controllers;

public class AboutSectionsController : AdminBaseController
{
    private readonly GiveAidDbContext _db;
    private readonly IAuditService _audit;

    public AboutSectionsController(GiveAidDbContext db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "About page sections";
        return View(await _db.AboutSections
            .AsNoTracking()
            .OrderBy(a => a.DisplayOrder)
            .ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var nextOrder = await _db.AboutSections.AnyAsync()
            ? await _db.AboutSections.MaxAsync(a => a.DisplayOrder) + 1
            : 1;

        return View("Form", new AboutSectionFormViewModel { DisplayOrder = nextOrder });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AboutSectionFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", model);

        var section = new AboutSection
        {
            Title = model.Title.Trim(),
            Subtitle = model.Subtitle?.Trim(),
            Content = model.Content.Trim(),
            Icon = model.Icon?.Trim(),
            DisplayOrder = model.DisplayOrder,
            IsActive = model.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        _db.AboutSections.Add(section);
        await _db.SaveChangesAsync();
        await _audit.LogAsync("Created about section", "AboutSection", section.Id.ToString(), section.Title);

        TempData["Success"] = $"The “{section.Title}” section was created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var section = await _db.AboutSections.FindAsync(id);
        if (section is null) return NotFound();

        return View("Form", new AboutSectionFormViewModel
        {
            Id = section.Id,
            Title = section.Title,
            Subtitle = section.Subtitle,
            Content = section.Content,
            Icon = section.Icon,
            DisplayOrder = section.DisplayOrder,
            IsActive = section.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AboutSectionFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var section = await _db.AboutSections.FindAsync(id);
        if (section is null) return NotFound();

        if (!ModelState.IsValid) return View("Form", model);

        section.Title = model.Title.Trim();
        section.Subtitle = model.Subtitle?.Trim();
        section.Content = model.Content.Trim();
        section.Icon = model.Icon?.Trim();
        section.DisplayOrder = model.DisplayOrder;
        section.IsActive = model.IsActive;
        section.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        await _audit.LogAsync("Updated about section", "AboutSection", section.Id.ToString(), section.Title);

        TempData["Success"] = $"The “{section.Title}” section was updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var section = await _db.AboutSections.FindAsync(id);
        if (section is null) return NotFound();

        section.IsActive = !section.IsActive;
        section.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await _audit.LogAsync(section.IsActive ? "Activated about section" : "Deactivated about section",
            "AboutSection", section.Id.ToString(), section.Title);

        TempData["Success"] = section.IsActive
            ? $"“{section.Title}” is visible on the About page."
            : $"“{section.Title}” is hidden from the About page.";
        return RedirectToAction(nameof(Index));
    }
}
