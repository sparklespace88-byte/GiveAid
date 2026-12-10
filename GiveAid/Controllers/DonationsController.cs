using System.Security.Claims;
using GiveAid.Data;
using GiveAid.Models;
using GiveAid.Services;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Controllers;

public class DonationsController : Controller
{
    private readonly GiveAidDbContext _db;
    private readonly IDonationService _donationService;
    private readonly IAuditService _auditService;

    public DonationsController(GiveAidDbContext db, IDonationService donationService, IAuditService auditService)
    {
        _db = db;
        _donationService = donationService;
        _auditService = auditService;
    }

    // Donating needs an account, so every gift stays traceable in the donor's own history.
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Create(int? causeId)
    {
        if (User.IsInRole(Roles.Admin)) return AdminCannotDonate();

        ViewData["Title"] = "Make a donation";
        var model = new DonateViewModel
        {
            Causes = await ActiveCausesAsync(),
            CauseId = causeId ?? 0
        };

        if (User.Identity?.IsAuthenticated == true)
        {
            var user = await CurrentUserAsync();
            if (user is not null)
            {
                model.DonorName = user.FullName;
                model.DonorEmail = user.Email;
            }
        }

        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DonateViewModel model)
    {
        if (User.IsInRole(Roles.Admin)) return AdminCannotDonate();

        ViewData["Title"] = "Make a donation";
        model.Causes = await ActiveCausesAsync();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var causeExists = await _db.DonationCauses.AnyAsync(c => c.Id == model.CauseId && c.IsActive);
        if (!causeExists)
        {
            ModelState.AddModelError(nameof(model.CauseId), "Please choose an active cause.");
            return View(model);
        }

        int? userId = User.Identity?.IsAuthenticated == true ? CurrentUserId() : null;
        var donation = await _donationService.CreatePendingDonationAsync(model, userId);

        return RedirectToAction(nameof(Pay), new { id = donation.Id, reference = donation.Reference });
    }

    // Admins manage the platform and cannot donate, so send them back to the admin panel.
    private IActionResult AdminCannotDonate()
    {
        TempData["Info"] = "Admin accounts cannot make donations.";
        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
    }

    [HttpGet]
    public async Task<IActionResult> Pay(int id, string? reference)
    {
        var donation = await _donationService.GetDonationAsync(id);
        if (donation is null) return NotFound();
        if (!CanAccess(donation, reference)) return Forbid();

        if (donation.Status != DonationStatuses.Pending)
        {
            return RedirectToAction(nameof(Confirmation), new { id = donation.Id, reference = donation.Reference });
        }

        ViewData["Title"] = "Simulated payment";
        return View(donation);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Pay(int id, string? reference, string outcome)
    {
        var donation = await _donationService.GetDonationAsync(id);
        if (donation is null) return NotFound();
        if (!CanAccess(donation, reference)) return Forbid();

        if (donation.Status != DonationStatuses.Pending)
        {
            TempData["Error"] = "This donation has already been processed.";
            return RedirectToAction(nameof(Confirmation), new { id = donation.Id, reference = donation.Reference });
        }

        var simulateSuccess = string.Equals(outcome, "success", StringComparison.OrdinalIgnoreCase);
        var result = await _donationService.ProcessSimulatedPaymentAsync(id, simulateSuccess);

        if (!result.Succeeded)
        {
            TempData["Error"] = result.Message;
        }
        else if (simulateSuccess)
        {
            TempData["Success"] = "Simulated payment approved. Thank you for supporting Give-AID!";
            await _auditService.LogAsync("Donation completed (simulated payment)", "Donation", id.ToString(),
                $"Amount {donation.Amount:0.00}, reference {donation.Reference}");
        }
        else
        {
            TempData["Error"] = "The simulated payment was declined. The donation has been recorded as failed.";
        }

        return RedirectToAction(nameof(Confirmation), new { id, reference = donation.Reference });
    }

    [HttpGet]
    public async Task<IActionResult> Confirmation(int id, string? reference)
    {
        var donation = await _donationService.GetDonationAsync(id);
        if (donation is null) return NotFound();
        if (!CanAccess(donation, reference)) return Forbid();

        ViewData["Title"] = donation.Status == DonationStatuses.Succeeded ? "Donation confirmed" : "Donation receipt";
        return View(donation);
    }

    [Authorize(Policy = "MemberArea")]
    [HttpGet]
    public async Task<IActionResult> History()
    {
        ViewData["Title"] = "My donations";
        var userId = CurrentUserId();
        var donations = await _donationService.GetMemberDonationsAsync(userId);
        return View(new DonationHistoryViewModel { Donations = donations });
    }

    [Authorize(Policy = "MemberArea")]
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var donation = await _donationService.GetDonationAsync(id);
        if (donation is null) return NotFound();

        var isAdmin = User.IsInRole(Roles.Admin);
        if (!isAdmin && donation.UserId != CurrentUserId()) return Forbid();

        ViewData["Title"] = "Donation details";
        return View(donation);
    }

    private async Task<List<DonationCause>> ActiveCausesAsync() =>
        await _db.DonationCauses
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderByDescending(c => c.IsFeatured)
            .ThenBy(c => c.Title)
            .ToListAsync();

    private int CurrentUserId() =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    private async Task<User?> CurrentUserAsync() =>
        await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == CurrentUserId());

    // Visible to the owner, to admins, or to a guest holding the reference from checkout.
    private bool CanAccess(Donation donation, string? reference)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            if (User.IsInRole(Roles.Admin)) return true;
            if (donation.UserId == CurrentUserId()) return true;
        }

        return !string.IsNullOrWhiteSpace(reference) &&
               string.Equals(reference, donation.Reference, StringComparison.Ordinal);
    }
}
