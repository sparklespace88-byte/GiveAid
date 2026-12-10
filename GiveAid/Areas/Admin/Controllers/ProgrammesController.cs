using GiveAid.Data;
using GiveAid.Models;
using GiveAid.Services;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Areas.Admin.Controllers;

public class ProgrammesController : AdminBaseController
{
    private readonly GiveAidDbContext _db;
    private readonly IFileUploadService _uploads;
    private readonly IAuditService _audit;

    public ProgrammesController(GiveAidDbContext db, IFileUploadService uploads, IAuditService audit)
    {
        _db = db;
        _uploads = uploads;
        _audit = audit;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId, string? status, int page = 1)
    {
        ViewData["Title"] = "Manage programmes";
        var query = _db.Programmes
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Ngo)
            .Include(p => p.Interests)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.Title.Contains(term) || p.Location.Contains(term));
        }

        if (categoryId is > 0) query = query.Where(p => p.CategoryId == categoryId);
        if (!string.IsNullOrWhiteSpace(status) && ProgrammeStatuses.All.Contains(status))
            query = query.Where(p => p.Status == status);

        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.Status = status;
        ViewBag.Statuses = ProgrammeStatuses.All;
        ViewBag.Categories = await _db.ProgrammeCategories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();

        return View(await PagedList<Programme>.CreateAsync(query.OrderByDescending(p => p.StartDate), page, 10));
    }

    public async Task<IActionResult> Details(int id)
    {
        var programme = await _db.Programmes
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Ngo)
            .Include(p => p.Interests).ThenInclude(i => i.User)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (programme is null) return NotFound();

        ViewData["Title"] = programme.Title;
        return View(programme);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new ProgrammeFormViewModel();
        await PopulateLookupsAsync(model);
        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProgrammeFormViewModel model)
    {
        await PopulateLookupsAsync(model);
        ValidateProgramme(model);

        if (!ModelState.IsValid) return View("Form", model);

        var programme = new Programme
        {
            Title = model.Title.Trim(),
            Description = model.Description.Trim(),
            CategoryId = model.CategoryId,
            NgoId = model.NgoId,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            Location = model.Location.Trim(),
            Status = model.Status,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            if (model.ImageFile is not null)
                programme.ImagePath = await _uploads.SaveImageAsync(model.ImageFile, "programmes");
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.ImageFile), ex.Message);
            return View("Form", model);
        }

        _db.Programmes.Add(programme);
        await _db.SaveChangesAsync();
        await _audit.LogAsync("Created programme", "Programme", programme.Id.ToString(), programme.Title);

        TempData["Success"] = $"The programme “{programme.Title}” was created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var programme = await _db.Programmes.FindAsync(id);
        if (programme is null) return NotFound();

        var model = new ProgrammeFormViewModel
        {
            Id = programme.Id,
            Title = programme.Title,
            Description = programme.Description,
            CategoryId = programme.CategoryId,
            NgoId = programme.NgoId,
            StartDate = programme.StartDate,
            EndDate = programme.EndDate,
            Location = programme.Location,
            Status = programme.Status,
            ExistingImagePath = programme.ImagePath
        };
        await PopulateLookupsAsync(model);
        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProgrammeFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var programme = await _db.Programmes.FindAsync(id);
        if (programme is null) return NotFound();

        await PopulateLookupsAsync(model);
        ValidateProgramme(model);

        if (!ModelState.IsValid)
        {
            model.ExistingImagePath = programme.ImagePath;
            return View("Form", model);
        }

        programme.Title = model.Title.Trim();
        programme.Description = model.Description.Trim();
        programme.CategoryId = model.CategoryId;
        programme.NgoId = model.NgoId;
        programme.StartDate = model.StartDate;
        programme.EndDate = model.EndDate;
        programme.Location = model.Location.Trim();
        programme.Status = model.Status;
        programme.UpdatedAt = DateTime.UtcNow;

        if (model.ImageFile is not null)
        {
            try
            {
                var newPath = await _uploads.SaveImageAsync(model.ImageFile, "programmes");
                _uploads.DeleteImage(programme.ImagePath);
                programme.ImagePath = newPath;
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.ImageFile), ex.Message);
                model.ExistingImagePath = programme.ImagePath;
                return View("Form", model);
            }
        }

        await _db.SaveChangesAsync();
        await _audit.LogAsync("Updated programme", "Programme", programme.Id.ToString(), programme.Title);

        TempData["Success"] = $"The programme “{programme.Title}” was updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, string status)
    {
        var programme = await _db.Programmes.FindAsync(id);
        if (programme is null) return NotFound();

        if (!ProgrammeStatuses.All.Contains(status))
        {
            TempData["Error"] = "That programme status is not recognised.";
            return RedirectToAction(nameof(Index));
        }

        programme.Status = status;
        programme.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await _audit.LogAsync($"Changed programme status to {status}", "Programme", programme.Id.ToString(), programme.Title);

        TempData["Success"] = $"“{programme.Title}” is now marked as {status}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var programme = await _db.Programmes.FirstOrDefaultAsync(p => p.Id == id);
        if (programme is null) return NotFound();

        var interestCount = await _db.ProgrammeInterests.CountAsync(i => i.ProgrammeId == id);
        if (interestCount > 0)
        {
            TempData["Error"] = $"“{programme.Title}” has {interestCount} member interest record{(interestCount == 1 ? "" : "s")} and cannot be deleted. Change its status instead so members keep their registration history.";
            return RedirectToAction(nameof(Index));
        }

        var title = programme.Title;
        var imagePath = programme.ImagePath;

        _db.Programmes.Remove(programme);
        await _db.SaveChangesAsync();
        _uploads.DeleteImage(imagePath);
        await _audit.LogAsync("Deleted programme", "Programme", id.ToString(), title);

        TempData["Success"] = $"The programme “{title}” was permanently deleted.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Categories()
    {
        ViewData["Title"] = "Programme categories";
        return View(await _db.ProgrammeCategories
            .AsNoTracking()
            .Include(c => c.Programmes)
            .OrderBy(c => c.Name)
            .ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveCategory(ProgrammeCategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please provide a category name between 3 and 80 characters.";
            return RedirectToAction(nameof(Categories));
        }

        var name = model.Name.Trim();
        if (await _db.ProgrammeCategories.AnyAsync(c => c.Name == name && c.Id != model.Id))
        {
            TempData["Error"] = "A category with that name already exists.";
            return RedirectToAction(nameof(Categories));
        }

        if (model.Id > 0)
        {
            var existing = await _db.ProgrammeCategories.FindAsync(model.Id);
            if (existing is null) return NotFound();

            existing.Name = name;
            existing.Description = model.Description?.Trim();
            await _db.SaveChangesAsync();
            await _audit.LogAsync("Updated programme category", "ProgrammeCategory", existing.Id.ToString(), existing.Name);
            TempData["Success"] = $"The category “{name}” was updated.";
        }
        else
        {
            var category = new ProgrammeCategory { Name = name, Description = model.Description?.Trim() };
            _db.ProgrammeCategories.Add(category);
            await _db.SaveChangesAsync();
            await _audit.LogAsync("Created programme category", "ProgrammeCategory", category.Id.ToString(), category.Name);
            TempData["Success"] = $"The category “{name}” was created.";
        }

        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _db.ProgrammeCategories.FindAsync(id);
        if (category is null) return NotFound();

        var programmeCount = await _db.Programmes.CountAsync(p => p.CategoryId == id);
        if (programmeCount > 0)
        {
            TempData["Error"] = $"The category “{category.Name}” is used by {programmeCount} programme{(programmeCount == 1 ? "" : "s")} and cannot be deleted. Move those programmes to another category first.";
            return RedirectToAction(nameof(Categories));
        }

        var name = category.Name;
        _db.ProgrammeCategories.Remove(category);
        await _db.SaveChangesAsync();
        await _audit.LogAsync("Deleted programme category", "ProgrammeCategory", id.ToString(), name);

        TempData["Success"] = $"The category “{name}” was deleted.";
        return RedirectToAction(nameof(Categories));
    }

    private async Task PopulateLookupsAsync(ProgrammeFormViewModel model)
    {
        model.Categories = await _db.ProgrammeCategories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        model.Ngos = await _db.Ngos.AsNoTracking().Where(n => n.IsActive).OrderBy(n => n.Name).ToListAsync();

        if (model.CategoryId == 0 && model.Categories.Count > 0)
        {
            model.CategoryId = model.Categories[0].Id;
        }
    }

    private void ValidateProgramme(ProgrammeFormViewModel model)
    {
        if (!model.Categories.Any(c => c.Id == model.CategoryId))
            ModelState.AddModelError(nameof(model.CategoryId), "Please choose a valid category.");

        if (model.NgoId is > 0 && !model.Ngos.Any(n => n.Id == model.NgoId))
            ModelState.AddModelError(nameof(model.NgoId), "Please choose a valid NGO.");

        if (model.EndDate < model.StartDate)
            ModelState.AddModelError(nameof(model.EndDate), "The end date cannot be before the start date.");

        if (!ProgrammeStatuses.All.Contains(model.Status))
            ModelState.AddModelError(nameof(model.Status), "Please choose a valid status.");
    }
}
