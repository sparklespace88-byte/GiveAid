using GiveAid.Data;
using GiveAid.Models;
using GiveAid.Services;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Areas.Admin.Controllers;

public class MembersController : AdminBaseController
{
    private readonly GiveAidDbContext _db;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IAuditService _audit;

    public MembersController(GiveAidDbContext db, IPasswordHasher<User> passwordHasher, IAuditService audit)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _audit = audit;
    }

    public async Task<IActionResult> Index(string? search, string? role, string? status, int page = 1)
    {
        ViewData["Title"] = "Manage members";
        var query = _db.Users.AsNoTracking().Include(u => u.Role).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(u => u.FullName.Contains(term) || u.Email.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(role))
        {
            query = query.Where(u => u.Role.Name == role);
        }

        if (status == "active") query = query.Where(u => u.IsActive);
        else if (status == "inactive") query = query.Where(u => !u.IsActive);

        ViewBag.Search = search;
        ViewBag.Role = role;
        ViewBag.Status = status;
        ViewBag.Roles = await _db.Roles.AsNoTracking().OrderBy(r => r.Name).ToListAsync();

        return View(await PagedList<User>.CreateAsync(query.OrderByDescending(u => u.CreatedAt), page, 10));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var user = await _db.Users
            .AsNoTracking()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id);
        if (user is null) return NotFound();

        ViewData["Title"] = "Member details";
        ViewBag.DonationTotal = await _db.Donations
            .Where(d => d.UserId == id && d.Status == DonationStatuses.Succeeded)
            .SumAsync(d => (decimal?)d.Amount) ?? 0m;
        ViewBag.DonationCount = await _db.Donations.CountAsync(d => d.UserId == id);
        ViewBag.QueryCount = await _db.Queries.CountAsync(q => q.UserId == id);
        ViewBag.InterestCount = await _db.ProgrammeInterests.CountAsync(i => i.UserId == id);

        return View(user);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new MemberFormViewModel
        {
            RoleId = (await _db.Roles.FirstOrDefaultAsync(r => r.Name == Roles.Member))?.Id ?? 0,
            Roles = await _db.Roles.AsNoTracking().OrderBy(r => r.Name).ToListAsync()
        };
        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MemberFormViewModel model)
    {
        model.Roles = await _db.Roles.AsNoTracking().OrderBy(r => r.Name).ToListAsync();

        if (string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.AddModelError(nameof(model.Password), "Please set an initial password for the new account.");
        }

        var email = model.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Email == email))
        {
            ModelState.AddModelError(nameof(model.Email), "An account with this email address already exists.");
        }

        if (!await _db.Roles.AnyAsync(r => r.Id == model.RoleId))
        {
            ModelState.AddModelError(nameof(model.RoleId), "Please choose a valid role.");
        }

        if (!ModelState.IsValid) return View("Form", model);

        var user = new User
        {
            FullName = model.FullName.Trim(),
            Email = email,
            PhoneNumber = model.PhoneNumber?.Trim(),
            Address = model.Address?.Trim(),
            RoleId = model.RoleId,
            IsActive = model.IsActive,
            TermsAccepted = true,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, model.Password!);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        await _audit.LogAsync("Created member account", "User", user.Id.ToString(), user.Email);

        TempData["Success"] = $"The account for {user.FullName} was created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        if (user is null) return NotFound();

        return View("Form", new MemberFormViewModel
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Address = user.Address,
            IsActive = user.IsActive,
            RoleId = user.RoleId,
            Roles = await _db.Roles.AsNoTracking().OrderBy(r => r.Name).ToListAsync()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MemberFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var user = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id);
        if (user is null) return NotFound();

        model.Roles = await _db.Roles.AsNoTracking().OrderBy(r => r.Name).ToListAsync();

        var email = model.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Email == email && u.Id != id))
        {
            ModelState.AddModelError(nameof(model.Email), "Another account already uses this email address.");
        }

        var selectedRole = await _db.Roles.FirstOrDefaultAsync(r => r.Id == model.RoleId);
        if (selectedRole is null)
        {
            ModelState.AddModelError(nameof(model.RoleId), "Please choose a valid role.");
        }

        if (user.Id == CurrentUserId && !model.IsActive)
        {
            ModelState.AddModelError(nameof(model.IsActive), "You cannot deactivate your own account.");
        }

        if (user.Id == CurrentUserId && selectedRole?.Name != Roles.Admin)
        {
            ModelState.AddModelError(nameof(model.RoleId), "You cannot remove your own administrator role.");
        }

        if (!ModelState.IsValid) return View("Form", model);

        user.FullName = model.FullName.Trim();
        user.Email = email;
        user.PhoneNumber = model.PhoneNumber?.Trim();
        user.Address = model.Address?.Trim();
        user.IsActive = model.IsActive;
        user.RoleId = model.RoleId;
        user.UpdatedAt = DateTime.UtcNow;

        if (!string.IsNullOrWhiteSpace(model.Password))
        {
            user.PasswordHash = _passwordHasher.HashPassword(user, model.Password!);
        }

        await _db.SaveChangesAsync();
        await _audit.LogAsync("Updated member account", "User", user.Id.ToString(), user.Email);

        TempData["Success"] = $"The account for {user.FullName} was updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var user = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id);
        if (user is null) return NotFound();

        if (user.Id == CurrentUserId)
        {
            TempData["Error"] = "You cannot deactivate your own account.";
            return RedirectToAction(nameof(Index));
        }

        user.IsActive = !user.IsActive;
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await _audit.LogAsync(user.IsActive ? "Activated member account" : "Deactivated member account",
            "User", user.Id.ToString(), user.Email);

        TempData["Success"] = user.IsActive
            ? $"{user.FullName} can sign in again."
            : $"{user.FullName} can no longer sign in. Existing donation records were kept.";
        return RedirectToAction(nameof(Index));
    }
}
