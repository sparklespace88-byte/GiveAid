using GiveAid.Data;
using GiveAid.Models;
using GiveAid.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Services;

public interface IDonationService
{
    Task<Donation> CreatePendingDonationAsync(DonateViewModel model, int? userId);
    Task<(bool Succeeded, string Message, Donation? Donation)> ProcessSimulatedPaymentAsync(int donationId, bool simulateSuccess);
    Task<Donation?> GetDonationAsync(int id);
    Task<IReadOnlyList<Donation>> GetMemberDonationsAsync(int userId);
}

public class DonationService : IDonationService
{
    private readonly GiveAidDbContext _db;
    private readonly ILogger<DonationService> _logger;

    public DonationService(GiveAidDbContext db, ILogger<DonationService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<Donation> CreatePendingDonationAsync(DonateViewModel model, int? userId)
    {
        var cause = await _db.DonationCauses.FirstOrDefaultAsync(c => c.Id == model.CauseId && c.IsActive)
                    ?? throw new InvalidOperationException("The selected cause is not available for donations.");

        var donation = new Donation
        {
            CauseId = cause.Id,
            UserId = userId,
            DonorName = model.DonorName.Trim(),
            DonorEmail = model.DonorEmail.Trim().ToLowerInvariant(),
            Amount = model.Amount,
            Message = model.Message?.Trim(),
            IsAnonymous = model.IsAnonymous,
            Status = DonationStatuses.Pending,
            Reference = GenerateReference(),
            CreatedAt = DateTime.UtcNow
        };

        _db.Donations.Add(donation);
        await _db.SaveChangesAsync();
        return donation;
    }

    public async Task<(bool Succeeded, string Message, Donation? Donation)> ProcessSimulatedPaymentAsync(int donationId, bool simulateSuccess)
    {
        var donation = await _db.Donations
            .Include(d => d.Cause)
            .Include(d => d.Transaction)
            .FirstOrDefaultAsync(d => d.Id == donationId);

        if (donation is null)
            return (false, "The donation could not be found.", null);

        if (donation.Status != DonationStatuses.Pending || donation.Transaction is not null)
            return (false, "This donation has already been processed and cannot be paid again.", donation);

        var now = DateTime.UtcNow;
        donation.Status = simulateSuccess ? DonationStatuses.Succeeded : DonationStatuses.Failed;
        donation.UpdatedAt = now;

        donation.Transaction = new DonationTransaction
        {
            DonationId = donation.Id,
            ProviderReference = $"DEMO-{Guid.NewGuid():N}"[..20].ToUpperInvariant(),
            Status = donation.Status,
            PaymentMethod = "Simulated Card (demo gateway)",
            FailureReason = simulateSuccess ? null : "The simulated payment gateway declined this transaction (test decline).",
            ProcessedAt = now
        };

        if (simulateSuccess)
        {
            donation.Cause.RaisedAmount += donation.Amount;
            donation.Cause.UpdatedAt = now;
        }

        await _db.SaveChangesAsync();

        _logger.LogInformation("Donation {Reference} processed with simulated outcome {Status}.",
            donation.Reference, donation.Status);

        return (true, simulateSuccess
            ? "Simulated payment approved. Thank you for your support!"
            : "The simulated payment was declined. No money was taken and the donation is marked as failed.", donation);
    }

    public Task<Donation?> GetDonationAsync(int id) =>
        _db.Donations
            .Include(d => d.Cause)
            .Include(d => d.Transaction)
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.Id == id);

    public async Task<IReadOnlyList<Donation>> GetMemberDonationsAsync(int userId) =>
        await _db.Donations
            .Include(d => d.Cause)
            .Include(d => d.Transaction)
            .Where(d => d.UserId == userId)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();

    private static string GenerateReference() =>
        $"GA-{DateTime.UtcNow:yyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
}
