# Give-AID

A complete NGO management and donation website built with **ASP.NET Core MVC (.NET 9)**,
**Entity Framework Core** and **Microsoft SQL Server**. It provides a public information site, a
simulated donation journey, a member dashboard and a full administrator panel with real database
statistics.

> Payments are **simulated** for this academic project. The application never asks for, collects or
> stores card numbers, expiry dates or CVV codes.

## Features

- Public: home, causes (search/category filter/pagination), programmes with interest registration,
  NGOs, partners, gallery with lightbox, seven-section About page, help centre and contact form.
- Accounts: registration, login, logout, profile and
  password change, cookie sessions, `Admin` and `Member` roles.
- Donations: cause selection, amount validation, reference generation, simulated approve/decline,
  receipt, member history, guest receipt access by reference.
- Member dashboard: totals, donation history, programme interests, queries with replies and
  invitations.
- Administration: live dashboard, CRUD plus deactivate for causes, members, NGOs, partners,
  programmes and categories, gallery, About sections, invitations, contact messages, query replies,
  refund marking and a read-only audit log.
- Security: PBKDF2 password hashing, global antiforgery validation, server-side role policies,
  validated image uploads and security headers.

## Quick start

```bash
# 1. Start SQL Server LocalDB
sqllocaldb start MSSQLLocalDB

# 2. Build and create the database
cd GiveAid
dotnet tool restore
dotnet ef database update
dotnet build

# 3. Run
dotnet run                     # https://localhost:7080
# or, without trusting the developer certificate:
ASPNETCORE_ENVIRONMENT=Development dotnet run --urls "http://localhost:5080"
```

On first start the app applies the migration and seeds roles, the administrator, demo members and
sample content.

| Role | Email | Password (development) |
| --- | --- | --- |
| Administrator | `giveaid.official0@gmail.com` | `Admin@12345` |
| Member | `amara.okafor@example.com` | `Member@12345` |

Change the seeded passwords before any real use. Credentials live in
`GiveAid/appsettings.Development.json`; if `Seed:AdminPassword` is blank, a random password is
written to `GiveAid/App_Data/admin-credentials.txt`.

## Documentation

Full documentation is in [`Docs/`](Docs/README.md):

- [Introduction, problem statement and scope](Docs/01-Introduction.md)
- [Requirements, actors and use cases](Docs/02-Requirements.md)
- [Architecture and security design](Docs/03-Architecture.md)
- [Database design and ER diagram](Docs/04-Database.md)
- [Module reference](Docs/05-Modules.md)
- [Installation and configuration](Docs/06-Installation.md)
- [Testing and verification results](Docs/07-Testing.md)
- [User manual](Docs/08-User-Manual.md) · [Admin manual](Docs/09-Admin-Manual.md)
- [Backup and restore](Database/backup-restore.md)

## Database scripts

| File | Purpose |
| --- | --- |
| `Database/schema.sql` | Idempotent DDL generated from the EF Core migration |
| `Database/seed.sql` | Idempotent reference content (roles, causes, NGOs, partners, programmes, About, gallery) |
| `Database/backup-restore.md` | Backup, verify, restore and rebuild runbook |

```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -C -i Database/schema.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -C -d GiveAidDb -i Database/seed.sql
```

## Technology

C# 13 · .NET 9 · ASP.NET Core MVC · Razor · EF Core 9 · Microsoft SQL Server · Bootstrap 5.3.3 ·
Bootstrap Icons 1.11.3 · HTML5 · CSS3 · vanilla JavaScript.

No Node.js, MySQL, PostgreSQL, SQLite, React, Angular or Vue is used.
