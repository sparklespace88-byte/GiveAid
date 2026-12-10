using System.Security.Cryptography;
using System.Text;
using GiveAid.Data;
using GiveAid.Models;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Services;

public interface IAuthService
{
    Task<(bool Succeeded, string? Error, User? User)> RegisterAsync(RegisterViewModel model);
    Task<(bool Succeeded, string? Error, User? User)> ValidateCredentialsAsync(string email, string password);
    Task<(bool Succeeded, string? Error, User? User, bool Created)> SignInWithGoogleAsync(string email, string fullName);
    Task<User?> FindByEmailAsync(string email);
    Task<User?> GetByIdAsync(int id);
    Task<bool> UpdateProfileAsync(int userId, ProfileViewModel model);
    Task<(bool Succeeded, string? Error)> ChangePasswordAsync(int userId, ChangePasswordViewModel model);
    Task<(bool Succeeded, string? Error)> SetPasswordAsync(int userId, SetPasswordViewModel model);
}

public class AuthService : IAuthService
{
    private readonly GiveAidDbContext _db;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly ILogger<AuthService> _logger;

    public AuthService(GiveAidDbContext db, IPasswordHasher<User> passwordHasher, ILogger<AuthService> logger)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task<(bool Succeeded, string? Error, User? User)> RegisterAsync(RegisterViewModel model)
    {
        var email = model.Email.Trim().ToLowerInvariant();

        if (await _db.Users.AnyAsync(u => u.Email == email))
        {
            return (false, "An account with this email address already exists. Please log in instead.", null);
        }

        var memberRole = await _db.Roles.FirstOrDefaultAsync(r => r.Name == Roles.Member);
        if (memberRole is null)
        {
            _logger.LogError("Registration failed: the Member role has not been seeded.");
            return (false, "Registration is temporarily unavailable. Please try again later.", null);
        }

        var user = new User
        {
            FullName = model.FullName.Trim(),
            Email = email,
            RoleId = memberRole.Id,
            TermsAccepted = model.AcceptTerms,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        // PBKDF2 via ASP.NET Core Identity (HMAC-SHA512, 100k iterations).
        user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return (true, null, user);
    }

    public async Task<(bool Succeeded, string? Error, User? User)> ValidateCredentialsAsync(string email, string password)
    {
        var normalised = (email ?? string.Empty).Trim().ToLowerInvariant();
        var user = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == normalised);

        if (user is null)
        {
            return (false, "Invalid email address or password.", null);
        }

        if (string.IsNullOrEmpty(user.PasswordHash))
        {
            return (false, "Invalid email address or password.", null);
        }

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password ?? string.Empty);
        if (result == PasswordVerificationResult.Failed)
        {
            return (false, "Invalid email address or password.", null);
        }

        if (!user.IsActive)
        {
            return (false, "Your account has been deactivated. Please contact the Give-AID administrator.", null);
        }

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _passwordHasher.HashPassword(user, password!);
        }

        user.LastLoginAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return (true, null, user);
    }

    public async Task<(bool Succeeded, string? Error, User? User, bool Created)> SignInWithGoogleAsync(string email, string fullName)
    {
        var normalised = (email ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(normalised))
        {
            return (false, "Google did not share an email address for this account.", null, false);
        }

        var user = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == normalised);
        var created = false;

        if (user is null)
        {
            var memberRole = await _db.Roles.FirstOrDefaultAsync(r => r.Name == Roles.Member);
            if (memberRole is null)
            {
                _logger.LogError("Google sign-in failed: the Member role has not been seeded.");
                return (false, "Google sign-in is temporarily unavailable. Please try again later.", null, false);
            }

            user = new User
            {
                FullName = string.IsNullOrWhiteSpace(fullName) ? normalised : fullName.Trim(),
                Email = normalised,
                RoleId = memberRole.Id,
                Role = memberRole,
                IsActive = true,
                // Google sign-in counts as accepting the registration terms.
                TermsAccepted = true,
                CreatedAt = DateTime.UtcNow
            };

            // Google members start without a password (empty hash can never match a login).
            // They may choose one later with "Set password" on their profile.
            user.PasswordHash = string.Empty;

            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            created = true;
        }

        if (!user.IsActive)
        {
            return (false, "Your account has been deactivated. Please contact the Give-AID administrator.", null, false);
        }

        user.LastLoginAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return (true, null, user, created);
    }

    public Task<User?> FindByEmailAsync(string email)
    {
        var normalised = (email ?? string.Empty).Trim().ToLowerInvariant();
        return _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == normalised);
    }

    public Task<User?> GetByIdAsync(int id) =>
        _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id);

    public async Task<bool> UpdateProfileAsync(int userId, ProfileViewModel model)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null) return false;

        user.FullName = model.FullName.Trim();
        user.PhoneNumber = model.PhoneNumber?.Trim();
        user.Address = model.Address?.Trim();
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<(bool Succeeded, string? Error)> ChangePasswordAsync(int userId, ChangePasswordViewModel model)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null) return (false, "Account not found.");

        if (string.IsNullOrEmpty(user.PasswordHash))
        {
            return (false, "You have not set a password yet. Please use \"Set password\" instead.");
        }

        var verify = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.CurrentPassword);
        if (verify == PasswordVerificationResult.Failed)
        {
            return (false, "Your current password is incorrect.");
        }

        user.PasswordHash = _passwordHasher.HashPassword(user, model.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Succeeded, string? Error)> SetPasswordAsync(int userId, SetPasswordViewModel model)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null) return (false, "Account not found.");

        if (!string.IsNullOrEmpty(user.PasswordHash))
        {
            return (false, "A password is already set. Please use \"Change password\" instead.");
        }

        user.PasswordHash = _passwordHasher.HashPassword(user, model.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return (true, null);
    }
}
