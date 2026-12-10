# 1. Introduction

## 1.1 Background

Non-governmental organisations depend on public trust. Donors want to know that a gift reaches a
real programme, that the organisation can account for the money, and that the people described in a
campaign are genuinely being helped. Most small and mid-sized NGOs still manage this work with
spreadsheets, messaging apps and paper receipts. The result is duplicated records, slow responses to
donors, no audit trail and a public website that cannot accept or track a donation.

Give-AID is the software response to that problem. It is a single web application that presents the
organisation's causes, programmes, partner NGOs and partners; accepts donations through a clearly
labelled **simulated** payment gateway; gives each donor a private record of their giving; and gives
administrators a single place to manage every piece of content and every support request.

The application is an academic project, built to demonstrate professional practice in requirements
analysis, database design, secure web development, testing and documentation. It is deliberately
complete rather than a prototype: authentication, authorisation, validation, audit logging,
pagination, search, image upload and database migrations are all implemented.

## 1.2 Problem statement

The organisation needs to:

1. Present trustworthy, up-to-date information about its causes and programmes.
2. Accept donations without handling real card data, and record each attempt and its outcome.
3. Let donors see their own history without allowing them to alter financial records.
4. Let members register interest in programmes without duplicate registrations.
5. Give administrators real, database-derived statistics instead of hard-coded numbers.
6. Answer member queries and contact messages in a traceable way.
7. Protect member data and administrative functions against unauthorised access.

A static website or a spreadsheet-backed process cannot satisfy these requirements. A relational
database with a transactional web application can.

## 1.3 Objectives

### General objective

Design, implement, test and document a secure, database-driven NGO management and donation website
using ASP.NET Core MVC and Microsoft SQL Server.

### Specific objectives

1. Model the domain (users, roles, causes, donations, transactions, NGOs, partners, programmes,
   interests, gallery, About content, contact messages, queries, replies, invitations, audit logs)
   as a normalised SQL Server schema managed by EF Core migrations.
2. Implement real registration, login, logout, forgotten-password and reset-password flows with
   salted password hashing, HTTP-only cookies and antiforgery protection.
3. Implement a donation journey with a simulated gateway that supports both success and failure
   outcomes, and never collects card numbers or CVV codes.
4. Provide a member dashboard with totals, donation history, programme interests, queries and
   invitations, all scoped to the signed-in member.
5. Provide an administrator panel with real dashboard statistics and create/read/update/deactivate
   operations for every content module, with search, filters, pagination and confirmation dialogs.
6. Enforce authorisation on the server for every protected action, not merely by hiding links.
7. Produce database scripts, backup/restore instructions, an ER diagram, a test checklist and user
   and administrator manuals.

## 1.4 Scope

### In scope

- Public pages: Home, Causes (list, filter, search, details), Programmes (list, filter, details,
  interest registration), NGOs (list, details), Partners, Gallery (categories, lightbox), About
  (seven managed sections), Help centre, Contact form, Privacy, 404 and error pages.
- Account: registration with terms acceptance, login with optional persistence, logout, forgot
  password, reset password, profile update, password change, access-denied page.
- Donations: cause selection, amount, donor details, optional message, anonymity flag, simulated
  payment page with approve/decline, confirmation receipt with reference, member history, member
  detail view. Guests can donate and retrieve their receipt using the unguessable reference.
- Member dashboard: totals, recent activity, donations, interests with cancellation, queries with
  replies, invitations with accept/decline.
- Administration: dashboard with live aggregates and charts; management of causes, members,
  donations (including refund marking), NGOs, partners, programmes and programme categories,
  programme interests, gallery, About sections, invitations, contact messages, member queries with
  replies, and a read-only audit log.
- Database: SQL Server schema, EF Core migration, idempotent schema and seed scripts, backup and
  restore runbook.
- Security: role-based authorisation, antiforgery tokens on every state-changing request, request
  validation, image upload restrictions, security headers, audit logging.

### Out of scope

- Real payment processing, card storage, refunds to a real gateway or PCI-DSS obligations.
- Real email delivery (development uses a simulated email service that writes HTML files).
- Multi-tenancy, localisation, native mobile apps, public APIs and third-party SSO.
- Financial accounting integration, payroll, volunteer rostering and inventory.
- Production infrastructure (load balancing, CDN, secret management) beyond configuration guidance.

## 1.5 Significance

- **Donors** gain a permanent, referenceable record of their giving.
- **Members** can participate in programmes rather than only donating.
- **Administrators** work from one source of truth and can demonstrate accountability through the
  audit log.
- **The organisation** can report real totals and category breakdowns instead of estimates.
- **Students and reviewers** get a complete, runnable reference implementation of MVC, EF Core,
  relational design and web security.

## 1.6 Assumptions and limitations

- Microsoft SQL Server is the only supported database. No other provider is used or configured.
- Payments are simulated. The confirmation pages say so explicitly, and no real card data is
  requested or stored.
- In development, outbound email is replaced by files written to `App_Data/emails`, and the
  password-reset link is shown on screen because no SMTP server is configured. In production a real
  `IEmailService` implementation must be supplied.
- Notification emails (for example "your donation succeeded") are not sent; the confirmation is
  displayed in the application and stored in the database.
- The seeded administrator password comes from configuration. If it is blank, a random password is
  generated and written to `App_Data/admin-credentials.txt`.
- Content images are illustrative and were generated for the project; they are not photographs of
  real beneficiaries.
