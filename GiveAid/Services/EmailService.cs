using System.Net;
using System.Text;

namespace GiveAid.Services;

public interface IEmailService
{
    // Returns false when the message was not actually delivered.
    Task<bool> SendAsync(string toEmail, string subject, string htmlBody);
}

// No SMTP server is wired up, so messages are written to App_Data/emails and logged.
// Each one is labelled as simulated, so the app never pretends an email went out.
public class DevelopmentEmailService : IEmailService
{
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<DevelopmentEmailService> _logger;

    public DevelopmentEmailService(IWebHostEnvironment environment, ILogger<DevelopmentEmailService> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    public async Task<bool> SendAsync(string toEmail, string subject, string htmlBody)
    {
        var banner = """
            <div style="background:#FEF3C7;border:1px solid #F59E0B;padding:12px 16px;font-family:Segoe UI,Arial,sans-serif;color:#7C2D12;border-radius:8px;margin-bottom:16px;">
              <strong>SIMULATED EMAIL (development mode).</strong>
              No SMTP server is configured, so this message was not delivered to the recipient.
              It has been saved to the application's App_Data/emails folder.
            </div>
            """;

        var document = $"""
            <!DOCTYPE html>
            <html><head><meta charset="utf-8"><title>{WebUtility.HtmlEncode(subject)}</title></head>
            <body style="font-family:Segoe UI,Arial,sans-serif;background:#F8FAFB;padding:24px;">
              {banner}
              <div style="background:#fff;border:1px solid #E2E8F0;border-radius:12px;padding:24px;max-width:620px;">
                {htmlBody}
              </div>
              <p style="color:#64748B;font-size:12px;margin-top:16px;">Give-AID · Simulated transactional email</p>
            </body></html>
            """;

        try
        {
            var folder = Path.Combine(_environment.ContentRootPath, "App_Data", "emails");
            Directory.CreateDirectory(folder);
            var safeSubject = string.Concat(subject.Where(c => char.IsLetterOrDigit(c) || c == ' ' || c == '-')).Trim().Replace(' ', '-');
            var fileName = $"{DateTime.Now:yyyyMMdd-HHmmss}-{safeSubject}-{Guid.NewGuid():N}.html";
            await File.WriteAllTextAsync(Path.Combine(folder, fileName), document, Encoding.UTF8);

            _logger.LogWarning("[SIMULATED EMAIL] To: {To} | Subject: {Subject} | Saved to App_Data/emails/{File}",
                toEmail, subject, fileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to persist the simulated email.");
        }

        // Always false: this build has no delivery channel.
        return false;
    }
}
