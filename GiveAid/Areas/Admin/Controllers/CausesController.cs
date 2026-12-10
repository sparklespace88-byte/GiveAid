using GiveAid.Data;
using GiveAid.Models;
using GiveAid.Services;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Areas.Admin.Controllers;

public class CausesController : AdminBaseController
{
    private readonly GiveAidDbContext _db;
    private readonly IFileUploadService _uploads;
    private readonly IAuditService _audit;

    public CausesController(GiveAidDbContext db, IFileUploadService uploads, IAuditService audit)
    {
        _db = db;
        _uploads = uploads;
        _audit = audit;
    }

    public async Task<IActionResult> Index(string? search, string? category, string? status, int page = 1)
    {
        ViewData["Title"] = "Manage causes";
        var query = _db.DonationCauses.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(c => c.Title.Contains(term) || c.ShortDescription.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(category) && CauseCategories.All.Contains(category))
        {
            query = query.Where(c => c.Category == category);
        }

        if (status == "active") query = query.Where(c => c.IsActive);
        else if (status == "inactive") query = query.Where(c => !c.IsActive);

        ViewBag.Search = search;
        ViewBag.Category = category;
        ViewBag.Status = status;
        ViewBag.Categories = CauseCategories.All;

        return View(await PagedList<DonationCause>.CreateAsync(
            query.OrderByDescending(c => c.CreatedAt), page, 10));
    }

    [HttpGet]
    public IActionResult Create() => View("Form", new CauseFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CauseFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", model);

        var cause = new DonationCause
        {
            Title = model.Title.Trim(),
            ShortDescription = model.ShortDescription.Trim(),
            Description = model.Description.Trim(),
            Category = model.Category,
            TargetAmount = model.TargetAmount,
            RaisedAmount = model.RaisedAmount,
            IsActive = model.IsActive,
            IsFeatured = model.IsFeatured,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            if (model.ImageFile is not null)
                cause.ImagePath = await _uploads.SaveImageAsync(model.ImageFile, "causes");
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.ImageFile), ex.Message);
            return View("Form", model);
        }

        _db.DonationCauses.Add(cause);
        await _db.SaveChangesAsync();
        await _audit.LogAsync("Created cause", "DonationCause", cause.Id.ToString(), cause.Title);

        TempData["Success"] = $"The cause “{cause.Title}” was created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var cause = await _db.DonationCauses.FindAsync(id);
        if (cause is null) return NotFound();

        return View("Form", new CauseFormViewModel
        {
            Id = cause.Id,
            Title = cause.Title,
            ShortDescription = cause.ShortDescription,
            Description = cause.Description,
            Category = cause.Category,
            TargetAmount = cause.TargetAmount,
            RaisedAmount = cause.RaisedAmount,
            ExistingImagePath = cause.ImagePath,
            IsActive = cause.IsActive,
            IsFeatured = cause.IsFeatured
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CauseFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var cause = await _db.DonationCauses.FindAsync(id);
        if (cause is null) return NotFound();

        if (!ModelState.IsValid)
        {
            model.ExistingImagePath = cause.ImagePath;
            return View("Form", model);
        }

        cause.Title = model.Title.Trim();
        cause.ShortDescription = model.ShortDescription.Trim();
        cause.Description = model.Description.Trim();
        cause.Category = model.Category;
        cause.TargetAmount = model.TargetAmount;
        cause.RaisedAmount = model.RaisedAmount;
        cause.IsActive = model.IsActive;
        cause.IsFeatured = model.IsFeatured;
        cause.UpdatedAt = DateTime.UtcNow;

        if (model.ImageFile is not null)
        {
            try
            {
                var newPath = await _uploads.SaveImageAsync(model.ImageFile, "causes");
                _uploads.DeleteImage(cause.ImagePath);
                cause.ImagePath = newPath;
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.ImageFile), ex.Message);
                model.ExistingImagePath = cause.ImagePath;
                return View("Form", model);
            }
        }

        await _db.SaveChangesAsync();
        await _audit.LogAsync("Updated cause", "DonationCause", cause.Id.ToString(), cause.Title);

        TempData["Success"] = $"The cause “{cause.Title}” was updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var cause = await _db.DonationCauses.FindAsync(id);
        if (cause is null) return NotFound();

        cause.IsActive = !cause.IsActive;
        cause.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await _audit.LogAsync(cause.IsActive ? "Activated cause" : "Deactivated cause",
            "DonationCause", cause.Id.ToString(), cause.Title);

        TempData["Success"] = cause.IsActive
            ? $"“{cause.Title}” is now visible on the public site."
            : $"“{cause.Title}” has been deactivated and is hidden from the public site. Existing donations are unchanged.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var cause = await _db.DonationCauses.FirstOrDefaultAsync(c => c.Id == id);
        if (cause is null) return NotFound();

        var donationCount = await _db.Donations.CountAsync(d => d.CauseId == id);
        if (donationCount > 0)
        {
            TempData["Error"] = $"“{cause.Title}” has {donationCount} donation record{(donationCount == 1 ? "" : "s")} and cannot be deleted. Deactivate it instead so the donation history stays intact.";
            return RedirectToAction(nameof(Index));
        }

        var title = cause.Title;
        var imagePath = cause.ImagePath;

        _db.DonationCauses.Remove(cause);
        await _db.SaveChangesAsync();
        _uploads.DeleteImage(imagePath);
        await _audit.LogAsync("Deleted cause", "DonationCause", id.ToString(), title);

        TempData["Success"] = $"The cause “{title}” was permanently deleted.";
        return RedirectToAction(nameof(Index));
    }
}
