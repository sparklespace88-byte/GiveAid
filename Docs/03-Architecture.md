# 3. Architecture

## 3.1 Architectural style

Give-AID uses the **Model–View–Controller** pattern of ASP.NET Core MVC with a thin service layer.
The application is a single deployable web app (a monolith), which is appropriate for the size of
the organisation and keeps transactions and authorisation simple to reason about.

```
Browser
  │  HTTPS / HTML forms
  ▼
ASP.NET Core request pipeline
  SecurityHeaders → StaticFiles → Routing → Authentication → Authorization → MVC
  │
  ▼
Controllers (public, account, donations, member, Admin area)
  │  validation, authorisation, orchestration
  ▼
Services (Auth, Donation, Upload, Audit, Dashboard)
  │  business rules, transactions
  ▼
EF Core DbContext
  │  LINQ, migrations, change tracking
  ▼
Microsoft SQL Server (GiveAidDb)
```

Views are Razor files with strongly typed view models. There is no separate JavaScript framework;
Bootstrap supplies layout and interactive components, and a single vanilla JavaScript file supplies
the site's own behaviour.

## 3.2 Layers and responsibilities

| Layer | Location | Responsibility |
| --- | --- | --- |
| Presentation | `Views/`, `Areas/Admin/Views/` | Render HTML, show validation messages, collect input |
| Controllers | `Controllers/`, `Areas/Admin/Controllers/` | Authorise, validate, call services, choose responses |
| View models | `ViewModels/` | Shape form and page data, carry data-annotation validation |
| Domain model | `Models/` | Entities, relationships, status constants |
| Services | `Services/` | Business rules that span entities (auth, payments, uploads, dashboards, audit) |
| Data access | `Data/GiveAidDbContext.cs` | Mapping, indexes, delete behaviour, precision |
| Middleware | `Middleware/` | Cross-cutting response headers |
| Composition | `Program.cs` | DI registration, authentication, routing, migration and seeding |

Keeping business rules in services means the same rule applies whether it is triggered from a
public controller or an admin controller. For example, both the public interest form and the
administrator's interest screen depend on the `ProgrammeInterest` unique index rather than on a
view-level check.

## 3.3 Project structure

```
GiveAid/
├── Program.cs
├── GiveAid.csproj
├── appsettings.json
├── appsettings.Development.json
├── Areas/Admin/
│   ├── Controllers/        AdminBase, Dashboard, Causes, Members, Donations, Ngos,
│   │                       Partners, Programmes, ProgrammeInterests, Gallery,
│   │                       AboutSections, ContactMessages, Queries, Invitations, AuditLogs
│   └── Views/              _ViewImports, _ViewStart, Shared/_AdminLayout, one folder per module
├── Controllers/            Home, Causes, Programmes, ContentControllers (Ngos, Partners,
│                           Gallery, About, Help, Contact), Account, Donations, Dashboard
├── Data/                   GiveAidDbContext, DbSeeder
├── Middleware/             SecurityHeadersMiddleware
├── Migrations/             InitialCreate + model snapshot
├── Models/                 Role, User, DonationCause, Donation, DonationTransaction, Ngo,
│                           Partner, Programme, ProgrammeCategory, ProgrammeInterest,
│                           GalleryItem, AboutSection, ContactMessage, Query, QueryReply,
│                           Invitation, AuditLog, Constants
├── Services/               AuthService, DonationService, FileUploadService, AuditService,
│                           DashboardService, DevelopmentEmailService, PagedList
├── ViewModels/             Account, Public, Dashboard, AdminForm
├── Views/                  Public, Account, Donations, Dashboard, Shared
└── wwwroot/                css, js, lib (Bootstrap + Icons), images, uploads
```

## 3.4 Request pipeline

`Program.cs` configures the pipeline in this order:

1. **Developer exception page** in Development, or a branded exception handler plus HSTS in
   Production.
2. **Security headers** middleware (`X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`,
   `Referrer-Policy: strict-origin-when-cross-origin`, `X-XSS-Protection: 0`,
   `Permissions-Policy` disabling geolocation, microphone and camera).
3. **HTTPS redirection** outside Development only, so a loopback HTTP preview works without the
   untrusted developer certificate. Production always redirects and sends HSTS.
4. **Static files**.
5. **Routing**.
6. **Authentication** (cookie scheme `GiveAid.Auth`).
7. **Authorization**.
8. **MVC** with two routes: `{area:exists}/{controller=Dashboard}/{action=Index}/{id?}` and the
   default `{controller=Home}/{action=Index}/{id?}`.

Antiforgery validation is applied globally through
`options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute())`, so a POST without a valid token
is rejected with HTTP 400 even if an action forgets an attribute. This was verified during testing.

## 3.5 Authentication and session design

- Authentication uses cookies, not tokens or third-party identity providers.
- On successful login, claims are issued for name identifier, name, email, given name and role.
- The cookie is `HttpOnly`, `SameSite=Lax`, named `GiveAid.Auth`, with a 60-minute sliding
  expiration; "remember me" sets `IsPersistent` and a 14-day expiry.
- Logout is a POST action, so a link cannot be prefetched to end a session.
- Password hashing uses `PasswordHasher<User>` (PBKDF2-HMAC-SHA512), part of the shared framework.
- Password-reset tokens are random 32-byte values; only their SHA-256 hash is stored, with a
  60-minute expiry. A used or expired token fails.

### Authorisation policies

| Policy | Rule | Applied to |
| --- | --- | --- |
| `AdminOnly` | `RequireRole("Admin")` | `AdminBaseController`, inherited by every admin controller |
| `MemberArea` | `RequireRole("Member", "Admin")` | `DashboardController`, donation history and member detail actions |
| Default | Authenticated user | Profile, change password, logout |

Because `AdminBaseController` is decorated with `[Area("Admin")]` and `[Authorize(Policy =
"AdminOnly")]`, a new admin controller cannot accidentally be public. Authorisation is evaluated
before any action executes, and views only *reflect* permissions; they never enforce them.

## 3.6 Donation workflow

```
Donations/Create (GET)      donor sees causes and amount presets
        │ POST (validated)
        ▼
DonationService.CreatePendingDonationAsync
        │  status = Pending, reference = GA-yyMMdd-XXXXXXXX, UserId if signed in
        ▼
Donations/Pay/{id}?reference=…   simulated gateway page
        │ POST outcome=success | failure
        ▼
DonationService.ProcessSimulatedPaymentAsync
        │  guard: status must still be Pending and no transaction may exist
        │  creates DonationTransaction (DEMO-…), sets Succeeded/Failed
        │  on success only: cause.RaisedAmount += amount
        ▼
Donations/Confirmation/{id}?reference=…   receipt
```

Access to the pay and confirmation pages is decided by `CanAccess`:

- administrators may view any donation;
- a signed-in member may view their own donation;
- a guest may view a donation only when the supplied reference matches exactly.

This keeps guest donations usable without allowing enumeration of other people's records.

## 3.7 Data access conventions

- Every read path that does not need tracking uses `AsNoTracking()`.
- Paging is performed in the database through `PagedList<T>.CreateAsync` (`CountAsync`, `Skip`,
  `Take`), never in memory.
- Decimal money columns are configured with `HasPrecision(18, 2)` and `decimal(18,2)`.
- Unique indexes protect natural keys: role name, user email, NGO name, programme category name,
  donation reference, and the pair `(UserId, ProgrammeId)` for interests.
- Delete behaviour is explicit:
  - `Restrict` for users→roles, donations→causes, donations→users and replies→admin users, so
    financial and authorship history cannot disappear;
  - `Cascade` for donation→transaction, programme→interest, user→interest, user→query,
    query→reply, user→invitation;
  - `SetNull` for programme→NGO, so a programme survives the removal of a partner.
- The application prefers **deactivation** (`IsActive`, `IsPublished`) over deletion for causes,
  members, NGOs, partners, gallery items and About sections.

## 3.8 File uploads

`FileUploadService` accepts only `.jpg`, `.jpeg`, `.png`, `.webp` and `.gif`, requires a matching
image MIME type, and rejects files larger than 5 MB. Files are renamed with a timestamp and GUID,
written under `wwwroot/uploads/{folder}`, and returned as a relative path. When an image is replaced,
the old file is deleted only if it lives under `/uploads/`, so seeded images in `/images/` are never
removed. Folder names are sanitised to letters and digits to prevent path traversal.

## 3.9 Audit logging

`AuditService` records the acting user's id and email, the action, entity name and id, optional
details, the client IP address and a UTC timestamp. Logging failures are caught and logged so that a
problem writing the audit entry never breaks a user's request. Administrative writes, logins,
password changes and completed donations call the service. The audit log has no edit or delete UI.

## 3.10 Error handling and diagnostics

- In Development the developer exception page is used; in Production `/Home/Error` renders a branded
  page with a request id.
- Unknown records return HTTP 404 through `NotFound()`; unauthorised cross-account access returns
  403 through `Forbid()`.
- Startup wraps migration and seeding in a try/catch that logs a diagnostic message and rethrows, so
  a misconfigured connection string fails fast instead of serving a broken site.
- The SQL Server provider retries transient failures up to three times.

## 3.11 Design system

The interface uses five core colours (navy `#0B2545`, emerald `#10B981`, amber `#F59E0B`, off-white
`#F8FAFB`, white) defined as CSS custom properties in `wwwroot/css/site.css`, together with spacing,
radius and shadow tokens. Shared components include the site header and footer, page hero, section
header, cause card, panel, KPI tile, progress track, pill/badge, flash message, empty state,
pagination, receipt box, authentication card and the administration shell.

JavaScript in `wwwroot/js/site.js` is progressive: it adds a scrolled header state, closes the mobile
menu, reveals sections with `IntersectionObserver`, animates counters and progress bars, renders the
admin bar chart from `data-` attributes, opens the gallery lightbox, intercepts `data-confirm`
forms, sets a loading state on submit, and toggles password visibility. Every animation checks
`prefers-reduced-motion` and falls back to the final state immediately.

## 3.12 Deployment view

For this project the app runs on Kestrel against SQL Server (LocalDB in development). A production
deployment would:

1. publish with `dotnet publish -c Release`;
2. host behind IIS or a reverse proxy with a real TLS certificate;
3. store the connection string and `Seed` settings in environment variables or a secret store, never
   in source control;
4. supply a real `IEmailService` implementation;
5. run migrations as part of a controlled release step, with a verified backup first.
