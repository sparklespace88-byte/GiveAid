using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiveAid.Areas.Admin.Controllers;

// All admin controllers inherit this, so the role check happens on the server for every
// action instead of relying on hidden menu links.
[Area("Admin")]
[Authorize(Policy = "AdminOnly")]
public abstract class AdminBaseController : Controller
{
    protected int CurrentUserId =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    protected string CurrentUserEmail => User.FindFirstValue(ClaimTypes.Email) ?? "unknown";
}
