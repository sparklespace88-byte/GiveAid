using GiveAid.Data;
using GiveAid.Models;
using GiveAid.Services;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Areas.Admin.Controllers;

public class GalleryController : AdminBaseController
{
    private readonly GiveAidDbContext _db;
    private readonly IFileUploadService _uploads;
    private readonly IAuditService _audit;

    public GalleryController(GiveAidDbContext db, IFileUploadService uploads, IAuditService audit)
    {
        _db = db;
        _uploads = uploads;
        _audit = audit;
    }

    public async Task<IActionResult> Index(string? search, string? status, int page = 1)
    {
        ViewData["Title"] = "Manage gallery";
        var query = _db.GalleryItems.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(g => g.Title.Contains(term) || (g.Category != null && g.Category.Contains(term)));
        }

        if (status == "published") query = query.Where(g => g.IsPublished);
        else if (status == "hidden") query = query.Where(g => !g.IsPublished);

        ViewBag.Search = search;
        ViewBag.Status = status;

        return View(await PagedList<GalleryItem>.CreateAsync(
            query.OrderBy(g => g.DisplayOrder).ThenByDescending(g => g.CreatedAt), page, 12));
    }

    [HttpGet]
    public IActionResult Create() => View("Form", new GalleryFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GalleryFormViewModel model)
    {
        if (model.ImageFile is null)
        {
            ModelState.AddModelError(nameof(model.ImageFile), "Please choose an image to upload.");
        }

        if (!ModelState.IsValid) return View("Form", model);

        var item = new GalleryItem
        {
            Title = model.Title.Trim(),
            Caption = model.Caption?.Trim(),
            Category = model.Category?.Trim(),
            DisplayOrder = model.DisplayOrder,
            IsPublished = model.IsPublished,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            item.ImagePath = await _uploads.SaveImageAsync(model.ImageFile!, "gallery");
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.ImageFile), ex.Message);
            return View("Form", model);
        }

        _db.GalleryItems.Add(item);
        await _db.SaveChangesAsync();
        await _audit.LogAsync("Added gallery item", "GalleryItem", item.Id.ToString(), item.Title);

        TempData["Success"] = $"“{item.Title}” was added to the gallery.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.GalleryItems.FindAsync(id);
        if (item is null) return NotFound();

        return View("Form", new GalleryFormViewModel
        {
            Id = item.Id,
            Title = item.Title,
            Caption = item.Caption,
            Category = item.Category,
            DisplayOrder = item.DisplayOrder,
            IsPublished = item.IsPublished,
            ExistingImagePath = item.ImagePath
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, GalleryFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var item = await _db.GalleryItems.FindAsync(id);
        if (item is null) return NotFound();

        if (!ModelState.IsValid)
        {
            model.ExistingImagePath = item.ImagePath;
            return View("Form", model);
        }

        item.Title = model.Title.Trim();
        item.Caption = model.Caption?.Trim();
        item.Category = model.Category?.Trim();
        item.DisplayOrder = model.DisplayOrder;
        item.IsPublished = model.IsPublished;
        item.UpdatedAt = DateTime.UtcNow;

        if (model.ImageFile is not null)
        {
            try
            {
                var newPath = await _uploads.SaveImageAsync(model.ImageFile, "gallery");
                _uploads.DeleteImage(item.ImagePath);
                item.ImagePath = newPath;
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.ImageFile), ex.Message);
                model.ExistingImagePath = item.ImagePath;
                return View("Form", model);
            }
        }

        await _db.SaveChangesAsync();
        await _audit.LogAsync("Updated gallery item", "GalleryItem", item.Id.ToString(), item.Title);

        TempData["Success"] = $"“{item.Title}” was updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TogglePublished(int id)
    {
        var item = await _db.GalleryItems.FindAsync(id);
        if (item is null) return NotFound();

        item.IsPublished = !item.IsPublished;
        item.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await _audit.LogAsync(item.IsPublished ? "Published gallery item" : "Unpublished gallery item",
            "GalleryItem", item.Id.ToString(), item.Title);

        TempData["Success"] = item.IsPublished
            ? $"“{item.Title}” is now visible in the public gallery."
            : $"“{item.Title}” is hidden from the public gallery.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.GalleryItems.FirstOrDefaultAsync(g => g.Id == id);
        if (item is null) return NotFound();

        var title = item.Title;
        var imagePath = item.ImagePath;

        _db.GalleryItems.Remove(item);
        await _db.SaveChangesAsync();
        _uploads.DeleteImage(imagePath);
        await _audit.LogAsync("Deleted gallery item", "GalleryItem", id.ToString(), title);

        TempData["Success"] = $"“{title}” was deleted from the gallery.";
        return RedirectToAction(nameof(Index));
    }
}
