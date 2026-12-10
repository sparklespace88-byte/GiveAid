using GiveAid.Data;
using GiveAid.Models;
using GiveAid.Services;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Areas.Admin.Controllers;

public class QueriesController : AdminBaseController
{
    private readonly GiveAidDbContext _db;
    private readonly IAuditService _audit;

    public QueriesController(GiveAidDbContext db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<IActionResult> Index(string? search, string? status, int page = 1)
    {
        ViewData["Title"] = "Member queries";
        var query = _db.Queries
            .AsNoTracking()
            .Include(q => q.User)
            .Include(q => q.Replies)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(q => q.Subject.Contains(term) ||
                                     q.Message.Contains(term) ||
                                     q.User.FullName.Contains(term) ||
                                     q.User.Email.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status) && QueryStatuses.All.Contains(status))
            query = query.Where(q => q.Status == status);

        ViewBag.Search = search;
        ViewBag.Status = status;
        ViewBag.Statuses = QueryStatuses.All;
        ViewBag.OpenCount = await _db.Queries.CountAsync(q => q.Status == QueryStatuses.Open);

        return View(await PagedList<Query>.CreateAsync(query.OrderByDescending(q => q.CreatedAt), page, 10));
    }

    public async Task<IActionResult> Details(int id)
    {
        var query = await _db.Queries
            .AsNoTracking()
            .Include(q => q.User)
            .Include(q => q.Replies).ThenInclude(r => r.AdminUser)
            .FirstOrDefaultAsync(q => q.Id == id);

        if (query is null) return NotFound();

        ViewData["Title"] = "Query details";
        return View(new AdminQueryReplyViewModel
        {
            QueryId = query.Id,
            Subject = query.Subject,
            Message = query.Message,
            Status = query.Status,
            MemberName = query.User.FullName,
            MemberEmail = query.User.Email,
            CreatedAt = query.CreatedAt,
            Replies = query.Replies.OrderBy(r => r.CreatedAt).ToList(),
            NewStatus = query.Status == QueryStatuses.Open ? QueryStatuses.InProgress : query.Status
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reply(AdminQueryReplyViewModel model)
    {
        var query = await _db.Queries
            .Include(q => q.User)
            .FirstOrDefaultAsync(q => q.Id == model.QueryId);

        if (query is null) return NotFound();

        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please write a reply of at least 5 characters.";
            return RedirectToAction(nameof(Details), new { id = model.QueryId });
        }

        _db.QueryReplies.Add(new QueryReply
        {
            QueryId = query.Id,
            AdminUserId = CurrentUserId,
            Message = model.ReplyMessage.Trim(),
            CreatedAt = DateTime.UtcNow
        });

        if (QueryStatuses.All.Contains(model.NewStatus))
        {
            query.Status = model.NewStatus;
        }

        query.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await _audit.LogAsync("Replied to member query", "Query", query.Id.ToString(), query.Subject);

        TempData["Success"] = $"Your reply was saved and the query status is “{query.Status}”.";
        return RedirectToAction(nameof(Details), new { id = query.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, string status)
    {
        var query = await _db.Queries.FirstOrDefaultAsync(q => q.Id == id);
        if (query is null) return NotFound();

        if (!QueryStatuses.All.Contains(status))
        {
            TempData["Error"] = "That query status is not recognised.";
            return RedirectToAction(nameof(Details), new { id });
        }

        query.Status = status;
        query.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await _audit.LogAsync($"Changed query status to {status}", "Query", query.Id.ToString(), query.Subject);

        TempData["Success"] = $"The query is now marked as “{status}”.";
        return RedirectToAction(nameof(Details), new { id });
    }
}
