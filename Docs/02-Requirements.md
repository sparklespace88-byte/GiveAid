# 2. Requirements

## 2.1 Actors

| Actor | Description | Authentication |
| --- | --- | --- |
| Visitor | Anonymous user browsing public content | None |
| Guest donor | Visitor who completes the donation form without an account | None; receipt access via reference |
| Member | Registered donor and programme participant | Cookie session, role `Member` |
| Administrator | Staff user with full management access | Cookie session, role `Admin` |
| System | Background behaviour: startup migration, seeding, audit writes | Not applicable |

## 2.2 Functional requirements

Each requirement lists the implementation point so that it can be traced during review.

### A. Public content

| ID | Requirement | Implementation |
| --- | --- | --- |
| FR-01 | The home page shows live totals, featured causes, active programmes, gallery highlights, partners and an About preview | `HomeController.Index`, `Views/Home/Index.cshtml` |
| FR-02 | Visitors can browse active causes, filter by the six categories, search by title/description, and paginate | `CausesController.Index`, `_Pagination` |
| FR-03 | A cause page shows the full description, funding progress, remaining amount and related causes | `CausesController.Details` |
| FR-04 | Visitors can browse programmes, filter by category and status, search by title/location | `ProgrammesController.Index` |
| FR-05 | A programme page shows dates, location, delivery NGO and interest count | `ProgrammesController.Details` |
| FR-06 | Signed-in members can register interest in a programme, with an optional message | `ProgrammesController.RegisterInterest` |
| FR-07 | A member cannot register interest in the same programme twice (server check **and** unique index) | duplicate check + `IX_ProgrammeInterests_UserId_ProgrammeId` |
| FR-08 | Visitors can browse active NGOs and open an NGO profile with its programmes and contact details | `NgosController` |
| FR-09 | Visitors can browse active partners with logos and websites | `PartnersController` |
| FR-10 | The gallery supports category filtering and a keyboard-dismissible lightbox | `GalleryController`, `site.js` |
| FR-11 | The About page renders the seven active, ordered sections from the database | `AboutController`, `AboutSections` table |
| FR-12 | The help centre answers common questions and links to contact and member queries | `HelpController` |
| FR-13 | Visitors can submit a contact message, which is stored and marked unread | `ContactController.Index` (POST) |
| FR-14 | 404 and unexpected-error pages are branded and show a request reference | `HomeController.Error`, `NotFound.cshtml` |

### B. Accounts and security

| ID | Requirement | Implementation |
| --- | --- | --- |
| FR-15 | A visitor can register with name, unique email, password (min 8) and terms acceptance | `AccountController.Register`, `AuthService` |
| FR-16 | Passwords are stored only as salted PBKDF2 hashes | `PasswordHasher<User>` |
| FR-17 | Registration signs the new member in automatically | `AccountController.SignInAsync` |
| FR-18 | Members can log in with email and password; invalid credentials produce one generic message | `AccountController.Login` |
| FR-19 | "Remember me" issues a persistent cookie (14 days) instead of a session cookie (60 minutes) | `AuthenticationProperties` |
| FR-20 | Members and administrators can log out (POST only) | `AccountController.Logout` |
| FR-21 | A forgotten password sends a single-use link that expires after 60 minutes | `AuthService.CreatePasswordResetTokenAsync` |
| FR-22 | The reset token is stored only as a SHA-256 hash | `User.PasswordResetTokenHash` |
| FR-23 | The forgot-password response never reveals whether an account exists | `AccountController.ForgotPassword` |
| FR-24 | Members can update name, phone and address; email is read-only in the UI | `AccountController.Profile` |
| FR-25 | Members can change their password by supplying the current one | `AuthService.ChangePasswordAsync` |
| FR-26 | Inactive accounts cannot sign in | `AuthService.ValidateCredentialsAsync` |
| FR-27 | The administrator area requires the `Admin` role on the server | `AdminBaseController` + `AdminOnly` policy |
| FR-28 | Member-only pages reject anonymous users and non-members | `MemberArea` policy |
| FR-29 | Every state-changing request requires a valid antiforgery token | global `AutoValidateAntiforgeryTokenAttribute` |
| FR-30 | Responses include security headers (`X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy`, `X-XSS-Protection: 0`, `Permissions-Policy`) | `SecurityHeadersMiddleware` |

### C. Donations

| ID | Requirement | Implementation |
| --- | --- | --- |
| FR-31 | A donor selects an active cause, an amount between 1 and 1,000,000, name, email, optional message and anonymity | `DonateViewModel`, `DonationsController.Create` |
| FR-32 | Donations work for guests and signed-in members; members are linked by `UserId` | `DonationService.CreatePendingDonationAsync` |
| FR-33 | Each donation receives a unique human-readable reference (`GA-yyMMdd-XXXXXXXX`) | `DonationService.GenerateReference` |
| FR-34 | The payment page is clearly labelled as a simulation and never asks for card data | `Views/Donations/Pay.cshtml` |
| FR-35 | The payment step can be completed as approved or declined, producing `Succeeded` or `Failed` | `ProcessSimulatedPaymentAsync` |
| FR-36 | A successful donation increases the cause's raised amount exactly once | transaction guard + `RaisedAmount +=` |
| FR-37 | A processed donation cannot be paid again | status/transaction guard |
| FR-38 | A guest can open the receipt only with the matching unguessable reference | `DonationsController.CanAccess` |
| FR-39 | A member can see only their own donations; administrators can see all | `History`, `Details`, ownership checks |
| FR-40 | Members cannot edit or delete donation records | No member-facing write actions exist |
| FR-41 | A confirmation page shows reference, amount, cause, status, gateway reference and date | `Confirmation.cshtml` |

### D. Member area

| ID | Requirement | Implementation |
| --- | --- | --- |
| FR-42 | The dashboard shows total donated, successful donation count, interest count and open queries | `DashboardService.GetMemberDashboardAsync` |
| FR-43 | The dashboard lists recent donations, interests, queries and invitations | same |
| FR-44 | Members can list all their donations and open a read-only detail view | `DashboardController.Donations` |
| FR-45 | Members can cancel a programme interest, which sets its status to `Cancelled` | `CancelInterest` |
| FR-46 | Members can submit a query and read administrator replies in the dashboard | `Queries`, `QueryDetails` |
| FR-47 | Members see broadcast invitations and their own, and can accept or decline | `Invitations`, `RespondToInvitation` |
| FR-48 | Responding to a broadcast invitation creates a personal copy so members do not overwrite each other | `RespondToInvitation` |
| FR-49 | Administrators who open the member dashboard are redirected to the admin dashboard | `DashboardController.Index` |

### E. Administration

| ID | Requirement | Implementation |
| --- | --- | --- |
| FR-50 | The admin dashboard shows real counts and sums derived from the database, plus a six-month donations chart and category breakdown | `DashboardService.GetAdminDashboardAsync` |
| FR-51 | Administrators can create, edit and activate/deactivate causes, including image upload | `Areas/Admin/Controllers/CausesController` |
| FR-52 | Administrators can create, edit and deactivate member and administrator accounts, and reset a password by entering a new one | `MembersController` |
| FR-53 | An administrator cannot deactivate their own account or remove their own admin role | `MembersController.Edit/ToggleActive` |
| FR-54 | Administrators can search/filter donations and open a donation record | `Admin/DonationsController` |
| FR-55 | A successful donation can be marked refunded, which reduces the cause total | `MarkRefunded` |
| FR-56 | Administrators can manage NGOs, partners, programmes and programme categories | corresponding controllers |
| FR-57 | Administrators can change a programme's status | `ProgrammesController.ChangeStatus` |
| FR-58 | Administrators can confirm or cancel programme interest registrations | `ProgrammeInterestsController.UpdateStatus` |
| FR-59 | Administrators can add, edit, publish and hide gallery images (upload required on create) | `GalleryController` |
| FR-60 | Administrators can add, edit, show and hide About sections and control their order | `AboutSectionsController` |
| FR-61 | Administrators can read contact messages, add internal notes and toggle read state | `ContactMessagesController` |
| FR-62 | Administrators can reply to member queries and change their status | `QueriesController` |
| FR-63 | Administrators can create broadcast or targeted invitations and edit them | `InvitationsController` |
| FR-64 | The audit log is read-only, searchable and filterable by entity | `AuditLogsController` |
| FR-65 | Every administrative create/update/deactivate writes an audit entry | `IAuditService` calls in each action |
| FR-66 | Lists support search, filters and pagination; destructive actions ask for confirmation | view models, `_Pagination`, `data-confirm` |

### F. Data and operations

| ID | Requirement | Implementation |
| --- | --- | --- |
| FR-67 | The schema is created by EF Core migrations on startup | `Database.MigrateAsync()` |
| FR-68 | On an empty database the system seeds roles, an administrator, demo members, causes, NGOs, partners, programmes, gallery, About content, donations, interests, queries, invitations and messages | `DbSeeder` |
| FR-69 | Idempotent DDL and reference data scripts are provided | `Database/schema.sql`, `Database/seed.sql` |
| FR-70 | Backup, verify, restore and rebuild procedures are documented | `Database/backup-restore.md` |

## 2.3 Non-functional requirements

| ID | Category | Requirement | How it is met |
| --- | --- | --- | --- |
| NFR-01 | Security | Passwords never stored in plain text | PBKDF2 via `PasswordHasher<User>` |
| NFR-02 | Security | All state-changing requests CSRF-protected | Global antiforgery validation; verified 400 without a token |
| NFR-03 | Security | Authorisation enforced server-side | Role policies on controllers/actions; verified 302 to access-denied for a member |
| NFR-04 | Security | Uploaded files restricted by type and size, stored outside executable paths | Extension + MIME + 5 MB checks, GUID filenames under `wwwroot/uploads` |
| NFR-05 | Security | No real payment data collected | Simulation only; documented on every payment screen |
| NFR-06 | Security | Sensitive responses not cached | `NoStore` on error pages; personalised pages rendered per request |
| NFR-07 | Security | Security headers on every response | `SecurityHeadersMiddleware` |
| NFR-08 | Integrity | Financial records are append-only for members | Member UI has no write path; refunds are admin-only and audited |
| NFR-09 | Integrity | One donation cannot be paid twice | Status and transaction existence guard |
| NFR-10 | Integrity | One interest per member per programme | Application check + unique database index |
| NFR-11 | Integrity | Referential integrity across all relationships | Foreign keys with explicit delete behaviour |
| NFR-12 | Usability | Responsive from 360 px to desktop | Bootstrap grid + custom responsive CSS |
| NFR-13 | Accessibility | Keyboard navigation, visible focus, skip link, labelled controls, ARIA where needed | Layout, forms, `aria-*` attributes |
| NFR-14 | Accessibility | Motion respects `prefers-reduced-motion` | `site.js` checks the media query before animating |
| NFR-15 | Performance | Lists do not load unbounded rows | Server-side paging (9–20 per page), `AsNoTracking()` on reads |
| NFR-16 | Performance | Images lazy-loaded below the fold | `loading="lazy"` |
| NFR-17 | Maintainability | Clear separation of controllers, services, data and views | Folder structure in section 3 |
| NFR-18 | Maintainability | Centralised domain constants | `Models/Constants.cs` |
| NFR-19 | Reliability | Transient SQL failures retried | `EnableRetryOnFailure(3)` |
| NFR-20 | Reliability | Startup fails loudly if the database cannot be prepared | try/catch logs and rethrows in `Program.cs` |
| NFR-21 | Auditability | Administrative actions and logins are recorded | `AuditLog` table |
| NFR-22 | Portability | Runs on Windows with LocalDB or a full SQL Server instance | Standard connection string configuration |
| NFR-23 | Consistency | One visual language and colour palette | `wwwroot/css/site.css` design tokens |
| NFR-24 | Testability | Business logic isolated in services | `Services/*.cs` with interfaces |

## 2.4 Key use cases

### UC-01 Register an account

- **Actor:** Visitor
- **Precondition:** The email address is not already registered.
- **Main flow:** Open Register → enter name, email, password, confirmation → accept terms → submit.
- **Alternate flows:** Validation errors are shown inline; an existing email is rejected; a password
  under eight characters is rejected.
- **Postcondition:** A `Member` user exists, the member is signed in and an audit entry is written.

### UC-02 Make a donation

- **Actor:** Visitor or Member
- **Precondition:** At least one active cause exists.
- **Main flow:** Choose cause → enter amount and donor details → submit → simulated payment page →
  approve → confirmation shows the reference and `Succeeded`.
- **Alternate flows:** Declining produces `Failed` and no change to the cause total; an invalid
  amount or cause is rejected; replaying the payment redirects to the confirmation.
- **Postcondition:** A `Donation` row exists with a `DonationTransaction`; a successful donation
  increases `RaisedAmount` once.

### UC-03 Register programme interest

- **Actor:** Member
- **Precondition:** Signed in as a member; the programme exists.
- **Main flow:** Open programme → write an optional message → submit.
- **Alternate flows:** A duplicate attempt is rejected with a clear message and no new row.
- **Postcondition:** A `ProgrammeInterest` with status `Pending` is created.

### UC-04 Submit and answer a query

- **Actors:** Member, Administrator
- **Main flow:** Member submits a query → administrator opens it, writes a reply and sets a status →
  member reads the reply in the dashboard.
- **Postcondition:** `Query` and `QueryReply` rows exist; the status reflects the administrator's
  choice; an audit entry records the reply.

### UC-05 Manage content

- **Actor:** Administrator
- **Main flow:** Open a module → search or filter → create or edit an item → save.
- **Alternate flows:** Validation errors keep the form open with the entered values; an image that
  is too large or of the wrong type is rejected; deactivating hides the item publicly without
  deleting history.
- **Postcondition:** The record is created or updated, and an audit entry is written.

### UC-06 Recover a forgotten password

- **Actor:** Visitor / Member
- **Main flow:** Enter email → receive a single-use link → choose a new password → log in.
- **Alternate flows:** Unknown email yields the same neutral message; an expired or reused token is
  rejected.
- **Postcondition:** The password hash is replaced and the reset token is cleared.
