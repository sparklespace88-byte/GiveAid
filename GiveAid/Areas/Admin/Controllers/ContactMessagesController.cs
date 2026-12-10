using GiveAid.Data;
using GiveAid.Models;
using GiveAid.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Areas.Admin.Controllers;

public class ContactMessagesController : AdminBaseController
{
    private readonly GiveAidDbContext _db;
    private readonly IAuditService _audit;

    public ContactMessagesController(GiveAidDbContext db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<IActionResult> Index(string? search, string? status, int page = 1)
    {
        ViewData["Title"] = "Contact messages";
        var query = _db.ContactMessages.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(m => m.FullName.Contains(term) || m.Email.Contains(term) ||
                                     m.Subject.Contains(term) || m.Message.Contains(term));
        }

        if (status == "unread") query = query.Where(m => !m.IsRead);
        else if (status == "read") query = query.Where(m => m.IsRead);

        ViewBag.Search = search;
        ViewBag.Status = status;
        ViewBag.UnreadCount = await _db.ContactMessages.CountAsync(m => !m.IsRead);

        return View(await PagedList<ContactMessage>.CreateAsync(
            query.OrderByDescending(m => m.CreatedAt), page, 10));
    }

    public async Task<IActionResult> Details(int id)
    {
        var message = await _db.ContactMessages.FirstOrDefaultAsync(m => m.Id == id);
        if (message is null) return NotFound();

        if (!message.IsRead)
        {
            message.IsRead = true;
            await _db.SaveChangesAsync();
        }

        ViewData["Title"] = "Message details";
        return View(message);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveNotes(int id, string? adminNotes)
    {
        var message = await _db.ContactMessages.FirstOrDefaultAsync(m => m.Id == id);
        if (message is null) return NotFound();

        var notes = adminNotes?.Trim();
        message.AdminNotes = notes is { Length: > 1000 } ? notes[..1000] : notes;
        message.IsRead = true;
        await _db.SaveChangesAsync();
        await _audit.LogAsync("Added notes to contact message", "ContactMessage", message.Id.ToString(), message.Subject);

        TempData["Success"] = "Your internal note was saved.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleRead(int id)
    {
        var message = await _db.ContactMessages.FirstOrDefaultAsync(m => m.Id == id);
        if (message is null) return NotFound();

        message.IsRead = !message.IsRead;
        await _db.SaveChangesAsync();

        TempData["Success"] = message.IsRead ? "The message is marked as read." : "The message is marked as unread.";
        return RedirectToAction(nameof(Index));
    }
}
