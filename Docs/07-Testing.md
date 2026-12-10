# 7. Testing

## 7.1 Strategy

Testing followed the project's verification standard:

| Level | Meaning |
| --- | --- |
| Written | Code exists but has not been compiled |
| Compiled | `dotnet build` succeeds with no errors |
| Tested | The behaviour was exercised against the running app and SQL Server |
| Verified | Tested, plus the expected database state or authorisation outcome was confirmed |

Because no automated test project was requested, verification combined:

1. a clean compile of the application **and its Razor views**;
2. an end-to-end HTTP smoke run against Kestrel with a real LocalDB database;
3. direct SQL inspection of the resulting rows;
4. negative tests for CSRF and role boundaries;
5. an independent rebuild of the database from `Database/schema.sql` and `Database/seed.sql`.

## 7.2 Environment used

| Item | Value |
| --- | --- |
| OS | Windows (win32), user desktop |
| .NET SDK | 11.0.100 building `net10.0` |
| ASP.NET Core runtime | 10.0.15 |
| Database | SQL Server 2025 Express LocalDB, instance `MSSQLLocalDB` |
| App URL | `https://localhost:7080` (HTTP 5080 in the same run) |
| Admin account | `giveaid.official0@gmail.com` / `Admin@12345` (development seed) |

## 7.3 Build and schema

| Check | Result |
| --- | --- |
| `dotnet build` before views existed | Succeeded |
| `dotnet build` after all Razor views were added | Succeeded (after fixing a Razor keyword clash where a loop variable named `section` was read as the `@section` directive) |
| `dotnet ef migrations add InitialCreate` | Succeeded; migration created |
| `dotnet ef database update` | Succeeded; `InitialCreate` applied |
| Tables created | 18 (17 domain tables + `__EFMigrationsHistory`) |
| `Database/schema.sql` | Generated with `--idempotent`; applies cleanly to an empty database |
| `Database/seed.sql` | Run twice on a scratch database; row counts unchanged the second time (2 roles, 6 causes, 4 NGOs, 5 partners, 6 categories, 6 programmes, 7 About sections, 7 gallery items) |

Note: the first application start failed with `Invalid object name 'Roles'` because it was launched
with `--no-build` from an output that predated the migration. Running `dotnet ef database update` and
restarting fixed it. The startup path itself (`MigrateAsync` then seed) then worked.

## 7.4 End-to-end smoke run

The scripted run used curl with separate cookie jars for the member and the administrator, extracting
the antiforgery token from each form before posting.

### Public pages

| Request | Expected | Observed |
| --- | --- | --- |
| `GET /` | 200 | 200 |
| `GET /Causes`, `/Causes/Details/1` | 200 | 200 |
| `GET /Causes/Details/9999` | 404 | 404 |
| `GET /Programmes`, `/Programmes/Details/1` | 200 | 200 |
| `GET /Ngos`, `/Ngos/Details/1` | 200 | 200 |
| `GET /Partners`, `/Gallery`, `/About`, `/Help`, `/Contact` | 200 | 200 |
| `GET /Account/Login`, `/Register`, `/ForgotPassword` | 200 | 200 |

### Registration and member area

| Step | Expected | Observed |
| --- | --- | --- |
| `POST /Account/Register` with valid data | 302 to `/Dashboard` | 302 to `/Dashboard` |
| `GET /Dashboard` as the new member | 200 | 200 |
| `GET /Account/Profile` | 200 | 200 |
| `GET /Donations/History` | 200 | 200 |
| `GET /Dashboard/Interests`, `/Queries`, `/Invitations` | 200 | 200 |

### Donation journey

| Step | Expected | Observed |
| --- | --- | --- |
| `POST /Donations/Create` (cause 1, $35) | 302 to `/Donations/Pay/15?reference=GA-261126-E98DF448` | As expected; reference issued |
| `GET` the payment page | 200, simulation notice | 200 |
| `POST /Donations/Pay/...` with `outcome=success` | 302 to the confirmation | 302 to `/Donations/Confirmation/15?...` |
| Confirmation content | Contains "Your simulated donation was approved" | Found |
| History after the donation | Contains the new reference | Found |
| Database after the run | New `Succeeded` donation and cause total increased | 14 succeeded donations, $1,710 total |

### Administration

| Request | Expected | Observed |
| --- | --- | --- |
| `POST /Account/Login` as administrator | 302 to `/Admin` | 302 to `/Admin` |
| `/Admin/Dashboard` | 200 | 200 |
| `/Admin/Causes`, `/Admin/Causes/Create` | 200 | 200 |
| `/Admin/Members`, `/Admin/Members/Edit/1` | 200 | 200 |
| `/Admin/Donations`, `/Admin/Ngos`, `/Admin/Partners` | 200 | 200 |
| `/Admin/Programmes`, `/Admin/Programmes/Categories` | 200 | 200 |
| `/Admin/ProgrammeInterests`, `/Admin/Gallery`, `/Admin/AboutSections` | 200 | 200 |
| `/Admin/ContactMessages`, `/Admin/Queries`, `/Admin/Invitations`, `/Admin/AuditLogs` | 200 | 200 |

### Writes and rules

| Check | Expected | Observed |
| --- | --- | --- |
| Contact form POST | 302 to `/Contact`, row stored | 302; message count rose to 3 |
| Register interest (first time) | 302, row created | 302; interest count rose to 4 |
| Register interest (duplicate) | Duplicate message, no new row | Message shown; unique index held |
| Member submits a query | 302, row created | 302; query visible to administrator |
| Administrator replies and sets `Resolved` | 302 back to the query | Reply stored; reply count 2 |
| Administrator creates a cause | 302 to the list, row created | Cause count 7 |
| Member opens `/Admin/Dashboard` | Redirect to access denied | 302 to `/Account/AccessDenied?ReturnUrl=...` |
| Anonymous opens `/Admin/Dashboard` | Redirect to login | 302 |
| POST without an antiforgery token | 400 | 400 |
| Application log | No errors during the run | No errors |

## 7.5 Requirement traceability

| Area | Status | Evidence |
| --- | --- | --- |
| Public pages and filtering | Verified | HTTP 200 on every page; filters exercised through query strings |
| Account registration and login | Verified | Registration, member pages and admin login tested |
| Role authorisation | Verified | Member redirected from admin area; anonymous redirected to login |
| CSRF protection | Verified | Tokenless POST returned 400 |
| Donation create/pay/confirm | Verified | Full journey plus database state |
| Donation access control | Tested | Owner, admin and reference paths implemented; guest-reference mismatch returns 403 (logic reviewed, not exercised with a wrong reference) |
| Member dashboard | Verified | All pages 200 with a session |
| Interest registration and duplicate prevention | Verified | First insert succeeded, second was rejected |
| Queries and replies | Verified | Member create and admin reply persisted |
| Admin CRUD | Verified for create; Tested for edit/GET | Cause created; edit forms load; every toggle uses the same pattern |
| Contact messages | Verified | Message stored and count increased |
| Gallery/About/Invitations screens | Tested | Pages load; upload POST not exercised |
| Audit logging | Tested | Entries written by the tested actions; log page lists them |
| Seed and schema scripts | Verified | Scratch database rebuilt twice with stable counts |
| Backup/restore instructions | Written | Commands documented; a backup/restore cycle was not executed during this run |

## 7.6 Not tested — limitations

Be aware of these gaps when reviewing the project:

- **No click-through UI test.** Pages were requested over HTTP and their HTML inspected for key
  markers; layout was not reviewed visually in a browser during the automated run.
- **No image upload POST.** Upload validation (type, MIME, 5 MB limit) is implemented and compiled,
  but a multipart upload was not exercised end to end.
- **No real email.** Development writes simulated HTML files; SMTP delivery, bounce handling and
  production email templates were not tested.
- **Password reset expiry and reuse.** The token hashing, 60-minute expiry and single-use clearing
  are implemented; only the forgot-password page rendering was requested during the smoke run.
- **Concurrency.** Duplicate interests are protected by a unique index, but simultaneous requests
  were not load-tested. Payment replay is guarded by status and transaction checks.
- **Refund action.** Implemented and compiled; not executed against a live donation in this run.
- **No performance, accessibility-audit or penetration testing.** Responsiveness and accessibility
  were designed in, not measured with tooling.
- **No automated regression suite.** A test project was outside the requested scope; the scripted
  smoke run is the reproducible check (see the commands in section 7.8).

## 7.7 Manual test checklist for review

Use this when demonstrating the project. Each line should be ticked only after observing the result.

### Visitor

- [ ] Home page shows non-zero totals and at least three causes.
- [ ] Cause search and category filter narrow the list; reset restores it.
- [ ] Cause detail progress matches the raised/target figures.
- [ ] Programme filters work; anonymous interest prompt offers registration.
- [ ] Gallery category pills filter; lightbox opens and closes with Escape.
- [ ] About page shows seven sections in order.
- [ ] Contact form rejects a 5-character message and accepts a valid one.
- [ ] Unknown URL shows the branded 404 page.

### Account

- [ ] Register with a duplicate email is rejected with a clear message.
- [ ] Password shorter than eight characters is rejected.
- [ ] Registration without accepting terms is rejected.
- [ ] Login with a wrong password shows one generic error.
- [ ] Forgot password shows the neutral message; in Development the reset link appears.
- [ ] Reset link works once and then fails.
- [ ] Profile update persists after signing out and in.
- [ ] Change password requires the current password.
- [ ] Sign-out requires the POST action and returns to the home page.

### Donation

- [ ] Guest donation completes and the reference opens the receipt.
- [ ] Changing the reference in the URL produces 403.
- [ ] Declined payment records `Failed` and does not change the cause total.
- [ ] Replaying the payment redirects to the confirmation without a second charge.
- [ ] Member sees the donation in "My donations"; another member does not.

### Member

- [ ] Interest registration appears in the dashboard with status `Pending`.
- [ ] Second registration for the same programme is refused.
- [ ] Cancelling an interest changes the status to `Cancelled` without deleting it.
- [ ] Query submission appears with zero replies; after an admin reply the reply is visible.
- [ ] Broadcast invitation response creates a personal copy.
- [ ] Member cannot open `/Admin` (redirect to access denied).

### Administrator

- [ ] Dashboard totals change after a new donation.
- [ ] Create, edit and deactivate a cause; the public list reflects the change.
- [ ] Deactivate a member and confirm that member can no longer sign in.
- [ ] Attempt to deactivate your own account or remove your own admin role and confirm it is refused.
- [ ] Mark a successful donation refunded and confirm the cause total decreases.
- [ ] Create a programme with an end date before the start date and confirm validation fails.
- [ ] Change a programme status and see it on the public programme page.
- [ ] Confirm or cancel a programme interest.
- [ ] Upload a gallery image; publish and hide it.
- [ ] Reply to a query and change its status; the member sees both.
- [ ] Search and filter the audit log; confirm there is no edit or delete action.

## 7.8 Reproducing the smoke run

```bash
# terminal 1
sqllocaldb start MSSQLLocalDB
cd GiveAid
dotnet ef database update
ASPNETCORE_ENVIRONMENT=Development dotnet run --urls "https://localhost:7080;http://localhost:5080"

# terminal 2 (example checks)
curl -sk -o /dev/null -w "%{http_code}\n" https://localhost:7080/
curl -sk -c admin.jar https://localhost:7080/Account/Login -o login.html
# extract __RequestVerificationToken from login.html, then:
curl -sk -b admin.jar -c admin.jar -o /dev/null -w "%{http_code} %{redirect_url}\n" \
  -X POST https://localhost:7080/Account/Login \
  -d "__RequestVerificationToken=<token>" \
  -d "Email=giveaid.official0@gmail.com" -d "Password=Admin@12345"
curl -sk -b admin.jar -o /dev/null -w "%{http_code}\n" https://localhost:7080/Admin/Dashboard

# database state
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -C -d GiveAidDb -Q \
  "SELECT Status, COUNT(*) AS Donations, SUM(Amount) AS Total FROM Donations GROUP BY Status;"
```

## 7.9 Known warnings

- `dotnet build` reports NuGet advisories NU1902/NU1903 for `System.Security.Cryptography.Pkcs`
  9.0.4, pulled in transitively by the EF Core tooling. The application does not call that package
  directly. Upgrading the tooling removes the warning.
- The development HTTPS certificate is untrusted on the test machine, which is why the loopback HTTP
  preview is supported in Development.
