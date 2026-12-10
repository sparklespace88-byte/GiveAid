using GiveAid.Data;
using GiveAid.Models;
using GiveAid.Services;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Areas.Admin.Controllers;

public class NgosController : AdminBaseController
{
    private readonly GiveAidDbContext _db;
    private readonly IFileUploadService _uploads;
    private readonly IAuditService _audit;

    public NgosController(GiveAidDbContext db, IFileUploadService uploads, IAuditService audit)
    {
        _db = db;
        _uploads = uploads;
        _audit = audit;
    }

    public async Task<IActionResult> Index(string? search, string? status, int page = 1)
    {
        ViewData["Title"] = "Manage NGOs";
        var query = _db.Ngos.AsNoTracking().Include(n => n.Programmes).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(n => n.Name.Contains(term) || n.Description.Contains(term));
        }

        if (status == "active") query = query.Where(n => n.IsActive);
        else if (status == "inactive") query = query.Where(n => !n.IsActive);

        ViewBag.Search = search;
        ViewBag.Status = status;

        return View(await PagedList<Ngo>.CreateAsync(query.OrderBy(n => n.Name), page, 10));
    }

    public async Task<IActionResult> Details(int id)
    {
        var ngo = await _db.Ngos
            .AsNoTracking()
            .Include(n => n.Programmes).ThenInclude(p => p.Category)
            .FirstOrDefaultAsync(n => n.Id == id);

        if (ngo is null) return NotFound();

        ViewData["Title"] = ngo.Name;
        return View(ngo);
    }

    [HttpGet]
    public IActionResult Create() => View("Form", new NgoFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(NgoFormViewModel model)
    {
        if (await _db.Ngos.AnyAsync(n => n.Name == model.Name.Trim()))
        {
            ModelState.AddModelError(nameof(model.Name), "An NGO with this name already exists.");
        }

        if (!ModelState.IsValid) return View("Form", model);

        var ngo = new Ngo
        {
            Name = model.Name.Trim(),
            Description = model.Description.Trim(),
            Email = model.Email?.Trim().ToLowerInvariant(),
            Phone = model.Phone?.Trim(),
            Address = model.Address?.Trim(),
            WebsiteUrl = model.WebsiteUrl?.Trim(),
            IsActive = model.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            if (model.LogoFile is not null)
                ngo.LogoPath = await _uploads.SaveImageAsync(model.LogoFile, "ngos");
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.LogoFile), ex.Message);
            return View("Form", model);
        }

        _db.Ngos.Add(ngo);
        await _db.SaveChangesAsync();
        await _audit.LogAsync("Created NGO", "Ngo", ngo.Id.ToString(), ngo.Name);

        TempData["Success"] = $"The NGO “{ngo.Name}” was created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var ngo = await _db.Ngos.FindAsync(id);
        if (ngo is null) return NotFound();

        return View("Form", new NgoFormViewModel
        {
            Id = ngo.Id,
            Name = ngo.Name,
            Description = ngo.Description,
            Email = ngo.Email,
            Phone = ngo.Phone,
            Address = ngo.Address,
            WebsiteUrl = ngo.WebsiteUrl,
            ExistingLogoPath = ngo.LogoPath,
            IsActive = ngo.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, NgoFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var ngo = await _db.Ngos.FindAsync(id);
        if (ngo is null) return NotFound();

        if (await _db.Ngos.AnyAsync(n => n.Name == model.Name.Trim() && n.Id != id))
        {
            ModelState.AddModelError(nameof(model.Name), "Another NGO already uses this name.");
        }

        if (!ModelState.IsValid)
        {
            model.ExistingLogoPath = ngo.LogoPath;
            return View("Form", model);
        }

        ngo.Name = model.Name.Trim();
        ngo.Description = model.Description.Trim();
        ngo.Email = model.Email?.Trim().ToLowerInvariant();
        ngo.Phone = model.Phone?.Trim();
        ngo.Address = model.Address?.Trim();
        ngo.WebsiteUrl = model.WebsiteUrl?.Trim();
        ngo.IsActive = model.IsActive;
        ngo.UpdatedAt = DateTime.UtcNow;

        if (model.LogoFile is not null)
        {
            try
            {
                var newPath = await _uploads.SaveImageAsync(model.LogoFile, "ngos");
                _uploads.DeleteImage(ngo.LogoPath);
                ngo.LogoPath = newPath;
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.LogoFile), ex.Message);
                model.ExistingLogoPath = ngo.LogoPath;
                return View("Form", model);
            }
        }

        await _db.SaveChangesAsync();
        await _audit.LogAsync("Updated NGO", "Ngo", ngo.Id.ToString(), ngo.Name);

        TempData["Success"] = $"The NGO “{ngo.Name}” was updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var ngo = await _db.Ngos.FindAsync(id);
        if (ngo is null) return NotFound();

        ngo.IsActive = !ngo.IsActive;
        ngo.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await _audit.LogAsync(ngo.IsActive ? "Activated NGO" : "Deactivated NGO",
            "Ngo", ngo.Id.ToString(), ngo.Name);

        TempData["Success"] = ngo.IsActive
            ? $"{ngo.Name} is visible on the public site."
            : $"{ngo.Name} has been deactivated. Its programmes are retained.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var ngo = await _db.Ngos.FirstOrDefaultAsync(n => n.Id == id);
        if (ngo is null) return NotFound();

        var programmeCount = await _db.Programmes.CountAsync(p => p.NgoId == id);
        if (programmeCount > 0)
        {
            TempData["Error"] = $"“{ngo.Name}” is linked to {programmeCount} programme{(programmeCount == 1 ? "" : "s")} and cannot be deleted. Reassign or delete those programmes first, or deactivate the NGO.";
            return RedirectToAction(nameof(Index));
        }

        var name = ngo.Name;
        var logoPath = ngo.LogoPath;

        _db.Ngos.Remove(ngo);
        await _db.SaveChangesAsync();
        _uploads.DeleteImage(logoPath);
        await _audit.LogAsync("Deleted NGO", "Ngo", id.ToString(), name);

        TempData["Success"] = $"The NGO “{name}” was permanently deleted.";
        return RedirectToAction(nameof(Index));
    }
}
