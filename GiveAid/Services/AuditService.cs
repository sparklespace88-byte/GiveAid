using System.Security.Claims;
using GiveAid.Data;
using GiveAid.Models;

namespace GiveAid.Services;

public interface IAuditService
{
    Task LogAsync(string action, string entityName, string? entityId = null, string? details = null);
}

public class AuditService : IAuditService
{
    private readonly GiveAidDbContext _db;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<AuditService> _logger;

    public AuditService(GiveAidDbContext db, IHttpContextAccessor httpContextAccessor, ILogger<AuditService> logger)
    {
        _db = db;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task LogAsync(string action, string entityName, string? entityId = null, string? details = null)
    {
        var context = _httpContextAccessor.HttpContext;
        var user = context?.User;

        int? userId = int.TryParse(user?.FindFirstValue(ClaimTypes.NameIdentifier), out var parsed) ? parsed : null;

        var log = new AuditLog
        {
            UserId = userId,
            UserEmail = user?.FindFirstValue(ClaimTypes.Email),
            Action = action.Length > 120 ? action[..120] : action,
            EntityName = entityName.Length > 80 ? entityName[..80] : entityName,
            EntityId = entityId,
            Details = details is { Length: > 1000 } ? details[..1000] : details,
            IpAddress = context?.Connection.RemoteIpAddress?.ToString(),
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            _db.AuditLogs.Add(log);
            await _db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            // Audit logging must never break the user's request.
            _logger.LogError(ex, "Failed to write audit log for {Action} on {Entity}.", action, entityName);
        }
    }
}
