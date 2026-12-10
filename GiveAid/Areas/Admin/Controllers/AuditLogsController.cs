using GiveAid.Data;
using GiveAid.Models;
using GiveAid.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Areas.Admin.Controllers;

public class AuditLogsController : AdminBaseController
{
    private readonly GiveAidDbContext _db;

    public AuditLogsController(GiveAidDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? search, string? entity, int page = 1)
    {
        ViewData["Title"] = "Audit log";
        var query = _db.AuditLogs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(a => a.Action.Contains(term) ||
                                     (a.UserEmail != null && a.UserEmail.Contains(term)) ||
                                     (a.Details != null && a.Details.Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(entity))
            query = query.Where(a => a.EntityName == entity);

        ViewBag.Search = search;
        ViewBag.Entity = entity;
        ViewBag.Entities = await _db.AuditLogs
            .Select(a => a.EntityName)
            .Distinct()
            .OrderBy(e => e)
            .ToListAsync();

        return View(await PagedList<AuditLog>.CreateAsync(query.OrderByDescending(a => a.CreatedAt), page, 20));
    }
}
