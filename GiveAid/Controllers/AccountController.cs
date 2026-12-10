using System.Security.Claims;
using GiveAid.Models;
using GiveAid.Services;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiveAid.Controllers;

public class AccountController : Controller
{
    private readonly IAuthService _authService;
    private readonly IAuditService _auditService;
    private readonly IAuthenticationSchemeProvider _schemeProvider;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        IAuthService authService,
        IAuditService auditService,
        IAuthenticationSchemeProvider schemeProvider,
        ILogger<AccountController> logger)
    {
        _authService = authService;
        _auditService = auditService;
        _schemeProvider = schemeProvider;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Dashboard");
        ViewData["Title"] = "Create your account";
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        ViewData["Title"] = "Create your account";

        if (!ModelState.IsValid) return View(model);

        var result = await _authService.RegisterAsync(model);
        if (!result.Succeeded || result.User is null)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Registration failed. Please try again.");
            return View(model);
        }

        await SignInAsync(result.User, isPersistent: false);
        await _auditService.LogAsync("Registered a new member account", "User", result.User.Id.ToString());

        TempData["Success"] = "Welcome to Give-AID! Your member account has been created.";
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        ViewData["Title"] = "Log in";
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        ViewData["Title"] = "Log in";

        if (!ModelState.IsValid) return View(model);

        var result = await _authService.ValidateCredentialsAsync(model.Email, model.Password);
        if (!result.Succeeded || result.User is null)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Invalid email address or password.");
            return View(model);
        }

        await SignInAsync(result.User, model.RememberMe);
        await _auditService.LogAsync("Signed in", "Account", result.User.Id.ToString());

        if (result.User.Role.Name == Roles.Admin)
        {
            TempData["Success"] = $"Welcome back, {result.User.FullName}. You are signed in as an administrator.";
            // Honour the page they were sent here from (for example the donation form) for admins too.
            if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        }

        TempData["Success"] = $"Welcome back, {result.User.FullName}.";

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return Redirect(model.ReturnUrl);
        }

        return RedirectToAction("Index", "Dashboard");
    }

    // Starts the "Continue with Google" flow from the login and registration pages.
    [HttpGet]
    public async Task<IActionResult> ExternalLogin(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");

        var scheme = await _schemeProvider.GetSchemeAsync(ExternalAuthSchemes.Google);
        if (scheme is null)
        {
            TempData["Error"] = "Google sign-in is not available yet. Add the Google client id and secret in the project configuration, then try again.";
            return RedirectToAction(nameof(Login), new { returnUrl });
        }

        var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
        var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
        return Challenge(properties, ExternalAuthSchemes.Google);
    }

    // Google's redirect lands here. Signs the member in and creates the account on first use.
    [HttpGet]
    public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
    {
        ViewData["Title"] = "Log in";

        if (remoteError is not null)
        {
            TempData["Error"] = "Google sign-in was cancelled before it finished. Please try again.";
            return RedirectToAction(nameof(Login), new { returnUrl });
        }

        var external = await HttpContext.AuthenticateAsync(ExternalAuthSchemes.Cookie);
        var principal = external.Succeeded ? external.Principal : null;

        // The intermediate cookie is single use, whatever the outcome.
        await HttpContext.SignOutAsync(ExternalAuthSchemes.Cookie);

        var email = principal?.FindFirstValue(ClaimTypes.Email);
        var displayName = principal?.FindFirstValue(ClaimTypes.Name);

        if (string.IsNullOrWhiteSpace(email))
        {
            TempData["Error"] = "Google sign-in could not be completed. Please try again or log in with your password.";
            return RedirectToAction(nameof(Login), new { returnUrl });
        }

        var result = await _authService.SignInWithGoogleAsync(email, displayName ?? email);
        if (!result.Succeeded || result.User is null)
        {
            TempData["Error"] = result.Error ?? "Google sign-in could not be completed. Please try again.";
            return RedirectToAction(nameof(Login), new { returnUrl });
        }

        await SignInAsync(result.User, isPersistent: true);
        await _auditService.LogAsync(
            result.Created ? "Registered via Google sign-in" : "Signed in with Google",
            "User", result.User.Id.ToString());

        TempData["Success"] = result.Created
            ? $"Welcome to Give-AID, {result.User.FullName}! Your member account was created with Google."
            : $"Welcome back, {result.User.FullName}. You are signed in with Google.";

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return result.User.Role.Name == Roles.Admin
            ? RedirectToAction("Index", "Dashboard", new { area = "Admin" })
            : RedirectToAction("Index", "Dashboard");
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _auditService.LogAsync("Signed out", "Account");
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["Success"] = "You have been logged out.";
        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var user = await _authService.GetByIdAsync(CurrentUserId());
        if (user is null) return NotFound();

        ViewData["Title"] = "My profile";
        ViewData["HasPassword"] = !string.IsNullOrEmpty(user.PasswordHash);
        return View(new ProfileViewModel
        {
            FullName = user.FullName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Address = user.Address
        });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileViewModel model)
    {
        ViewData["Title"] = "My profile";
        if (!ModelState.IsValid)
        {
            ViewData["HasPassword"] = await CurrentUserHasPasswordAsync();
            return View(model);
        }

        var updated = await _authService.UpdateProfileAsync(CurrentUserId(), model);
        if (!updated) return NotFound();

        var user = await _authService.GetByIdAsync(CurrentUserId());
        if (user is not null)
        {
            await SignInAsync(user, isPersistent: false);
        }

        await _auditService.LogAsync("Updated own profile", "User", CurrentUserId().ToString());
        TempData["Success"] = "Your profile has been updated.";
        return RedirectToAction(nameof(Profile));
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> ChangePassword()
    {
        if (!await CurrentUserHasPasswordAsync()) return RedirectToAction(nameof(SetPassword));

        ViewData["Title"] = "Change password";
        return View(new ChangePasswordViewModel());
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!await CurrentUserHasPasswordAsync()) return RedirectToAction(nameof(SetPassword));

        ViewData["Title"] = "Change password";
        if (!ModelState.IsValid) return View(model);

        var result = await _authService.ChangePasswordAsync(CurrentUserId(), model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "The password could not be changed.");
            return View(model);
        }

        await _auditService.LogAsync("Changed own password", "User", CurrentUserId().ToString());
        TempData["Success"] = "Your password has been changed.";
        return RedirectToAction(nameof(Profile));
    }

    // For members who signed up with Google and have no password yet.
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> SetPassword()
    {
        if (await CurrentUserHasPasswordAsync()) return RedirectToAction(nameof(ChangePassword));

        ViewData["Title"] = "Set password";
        return View(new SetPasswordViewModel());
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetPassword(SetPasswordViewModel model)
    {
        ViewData["Title"] = "Set password";
        if (!ModelState.IsValid) return View(model);

        var result = await _authService.SetPasswordAsync(CurrentUserId(), model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "The password could not be set.");
            return View(model);
        }

        await _auditService.LogAsync("Set own password", "User", CurrentUserId().ToString());
        TempData["Success"] = "Your password has been set. You can now also log in with your email and password.";
        return RedirectToAction(nameof(Profile));
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        ViewData["Title"] = "Access denied";
        return View();
    }

    private async Task<bool> CurrentUserHasPasswordAsync()
    {
        var user = await _authService.GetByIdAsync(CurrentUserId());
        return user is not null && !string.IsNullOrEmpty(user.PasswordHash);
    }

    private int CurrentUserId() =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    private async Task SignInAsync(User user, bool isPersistent)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Email),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.GivenName, user.FullName),
            new(ClaimTypes.Role, user.Role.Name)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = isPersistent,
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(isPersistent ? 60 * 24 * 14 : 60),
                AllowRefresh = true
            });

        _logger.LogInformation("User {UserId} authenticated with role {Role}.", user.Id, user.Role.Name);
    }
}
