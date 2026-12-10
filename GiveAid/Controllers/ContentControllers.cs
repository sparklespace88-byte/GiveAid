using GiveAid.Data;
using GiveAid.Models;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Controllers;

public class NgosController : Controller
{
    private readonly GiveAidDbContext _db;

    public NgosController(GiveAidDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Partner NGOs";
        var ngos = await _db.Ngos
            .AsNoTracking()
            .Where(n => n.IsActive)
            .OrderBy(n => n.Name)
            .Include(n => n.Programmes)
            .ToListAsync();
        return View(ngos);
    }

    public async Task<IActionResult> Details(int id)
    {
        var ngo = await _db.Ngos
            .AsNoTracking()
            .Include(n => n.Programmes)
            .FirstOrDefaultAsync(n => n.Id == id && n.IsActive);
        if (ngo is null) return NotFound();

        ViewData["Title"] = ngo.Name;
        return View(ngo);
    }
}

public class PartnersController : Controller
{
    private readonly GiveAidDbContext _db;

    public PartnersController(GiveAidDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Our partners";
        var partners = await _db.Partners
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.DisplayOrder)
            .ThenBy(p => p.Name)
            .ToListAsync();
        return View(partners);
    }
}

public class GalleryController : Controller
{
    private readonly GiveAidDbContext _db;

    public GalleryController(GiveAidDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? category)
    {
        var query = _db.GalleryItems.AsNoTracking().Where(g => g.IsPublished);
        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(g => g.Category == category);
        }

        ViewData["Title"] = "Gallery";
        ViewBag.Categories = await _db.GalleryItems
            .Where(g => g.IsPublished && g.Category != null)
            .Select(g => g.Category!)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();
        ViewBag.Category = category;

        return View(await query.OrderBy(g => g.DisplayOrder).ThenByDescending(g => g.CreatedAt).ToListAsync());
    }
}

public class AboutController : Controller
{
    private readonly GiveAidDbContext _db;

    public AboutController(GiveAidDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "About us";
        var sections = await _db.AboutSections
            .AsNoTracking()
            .Where(a => a.IsActive)
            .OrderBy(a => a.DisplayOrder)
            .ToListAsync();

        ViewBag.PartnerCount = await _db.Partners.CountAsync(p => p.IsActive);
        ViewBag.NgoCount = await _db.Ngos.CountAsync(n => n.IsActive);
        ViewBag.ProgrammeCount = await _db.Programmes.CountAsync();

        return View(sections);
    }
}

public class HelpController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Help centre";
        return View();
    }
}

public class ContactController : Controller
{
    private readonly GiveAidDbContext _db;
    private readonly ILogger<ContactController> _logger;

    public ContactController(GiveAidDbContext db, ILogger<ContactController> logger)
    {
        _db = db;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index()
    {
        ViewData["Title"] = "Contact us";
        return View(new ContactFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ContactFormViewModel model)
    {
        ViewData["Title"] = "Contact us";

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _db.ContactMessages.Add(new ContactMessage
        {
            FullName = model.FullName.Trim(),
            Email = model.Email.Trim().ToLowerInvariant(),
            Subject = model.Subject.Trim(),
            Message = model.Message.Trim(),
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        _logger.LogInformation("Contact message received from {Email}.", model.Email);

        TempData["Success"] = "Thank you for contacting Give-AID. Your message has been saved and our team will respond within two working days.";
        return RedirectToAction(nameof(Index));
    }
}
