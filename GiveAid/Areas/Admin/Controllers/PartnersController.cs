using GiveAid.Data;
using GiveAid.Models;
using GiveAid.Services;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Areas.Admin.Controllers;

public class PartnersController : AdminBaseController
{
    private readonly GiveAidDbContext _db;
    private readonly IFileUploadService _uploads;
    private readonly IAuditService _audit;

    public PartnersController(GiveAidDbContext db, IFileUploadService uploads, IAuditService audit)
    {
        _db = db;
        _uploads = uploads;
        _audit = audit;
    }

    public async Task<IActionResult> Index(string? search, string? status, int page = 1)
    {
        ViewData["Title"] = "Manage partners";
        var query = _db.Partners.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.Name.Contains(term) || p.Description.Contains(term));
        }

        if (status == "active") query = query.Where(p => p.IsActive);
        else if (status == "inactive") query = query.Where(p => !p.IsActive);

        ViewBag.Search = search;
        ViewBag.Status = status;

        return View(await PagedList<Partner>.CreateAsync(
            query.OrderBy(p => p.DisplayOrder).ThenBy(p => p.Name), page, 10));
    }

    [HttpGet]
    public IActionResult Create() => View("Form", new PartnerFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PartnerFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", model);

        var partner = new Partner
        {
            Name = model.Name.Trim(),
            Description = model.Description.Trim(),
            WebsiteUrl = model.WebsiteUrl?.Trim(),
            DisplayOrder = model.DisplayOrder,
            IsActive = model.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            if (model.LogoFile is not null)
                partner.LogoPath = await _uploads.SaveImageAsync(model.LogoFile, "partners");
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.LogoFile), ex.Message);
            return View("Form", model);
        }

        _db.Partners.Add(partner);
        await _db.SaveChangesAsync();
        await _audit.LogAsync("Created partner", "Partner", partner.Id.ToString(), partner.Name);

        TempData["Success"] = $"The partner “{partner.Name}” was created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var partner = await _db.Partners.FindAsync(id);
        if (partner is null) return NotFound();

        return View("Form", new PartnerFormViewModel
        {
            Id = partner.Id,
            Name = partner.Name,
            Description = partner.Description,
            WebsiteUrl = partner.WebsiteUrl,
            DisplayOrder = partner.DisplayOrder,
            ExistingLogoPath = partner.LogoPath,
            IsActive = partner.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PartnerFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var partner = await _db.Partners.FindAsync(id);
        if (partner is null) return NotFound();

        if (!ModelState.IsValid)
        {
            model.ExistingLogoPath = partner.LogoPath;
            return View("Form", model);
        }

        partner.Name = model.Name.Trim();
        partner.Description = model.Description.Trim();
        partner.WebsiteUrl = model.WebsiteUrl?.Trim();
        partner.DisplayOrder = model.DisplayOrder;
        partner.IsActive = model.IsActive;
        partner.UpdatedAt = DateTime.UtcNow;

        if (model.LogoFile is not null)
        {
            try
            {
                var newPath = await _uploads.SaveImageAsync(model.LogoFile, "partners");
                _uploads.DeleteImage(partner.LogoPath);
                partner.LogoPath = newPath;
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.LogoFile), ex.Message);
                model.ExistingLogoPath = partner.LogoPath;
                return View("Form", model);
            }
        }

        await _db.SaveChangesAsync();
        await _audit.LogAsync("Updated partner", "Partner", partner.Id.ToString(), partner.Name);

        TempData["Success"] = $"The partner “{partner.Name}” was updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var partner = await _db.Partners.FindAsync(id);
        if (partner is null) return NotFound();

        partner.IsActive = !partner.IsActive;
        partner.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await _audit.LogAsync(partner.IsActive ? "Activated partner" : "Deactivated partner",
            "Partner", partner.Id.ToString(), partner.Name);

        TempData["Success"] = partner.IsActive
            ? $"{partner.Name} is shown on the public site."
            : $"{partner.Name} has been deactivated and hidden from the public site.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var partner = await _db.Partners.FirstOrDefaultAsync(p => p.Id == id);
        if (partner is null) return NotFound();

        var name = partner.Name;
        var logoPath = partner.LogoPath;

        _db.Partners.Remove(partner);
        await _db.SaveChangesAsync();
        _uploads.DeleteImage(logoPath);
        await _audit.LogAsync("Deleted partner", "Partner", id.ToString(), name);

        TempData["Success"] = $"The partner “{name}” was permanently deleted.";
        return RedirectToAction(nameof(Index));
    }
}
