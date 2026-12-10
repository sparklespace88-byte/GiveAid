# Give-AID — Project Documentation

Give-AID is a complete NGO management and donation website built with **ASP.NET Core MVC (.NET 9)**,
**Entity Framework Core** and **Microsoft SQL Server**. It includes a public information site, a
simulated donation journey, a member area and a full administrator panel.

| Document | Contents |
| --- | --- |
| [01-Introduction.md](01-Introduction.md) | Background, problem statement, objectives, scope, significance, limitations |
| [02-Requirements.md](02-Requirements.md) | Actors, functional requirements, non-functional requirements, use cases |
| [03-Architecture.md](03-Architecture.md) | System architecture, layers, folder structure, request flows, security design |
| [04-Database.md](04-Database.md) | ER diagram, table dictionary, relationships, integrity, normalisation |
| [05-Modules.md](05-Modules.md) | Module-by-module description of screens and behaviour |
| [06-Installation.md](06-Installation.md) | Prerequisites, setup, configuration, migrations, running, troubleshooting |
| [07-Testing.md](07-Testing.md) | Test strategy, executed checks with results, manual test checklist |
| [08-User-Manual.md](08-User-Manual.md) | Guide for visitors and members |
| [09-Admin-Manual.md](09-Admin-Manual.md) | Guide for administrators |
| [../Database/backup-restore.md](../Database/backup-restore.md) | Backup, verify, restore and rebuild procedures |

## Technology summary

| Area | Choice |
| --- | --- |
| Language / runtime | C# 13, .NET 9 |
| Web framework | ASP.NET Core MVC with Razor views |
| Data access | Entity Framework Core 10 (code-first migrations) |
| Database | Microsoft SQL Server (LocalDB for development) |
| Authentication | Cookie authentication + `PasswordHasher<User>` (PBKDF2) |
| Authorisation | Role policies `AdminOnly` and `MemberArea`, server-side |
| UI | HTML5, CSS3, Bootstrap 5.3.3, Bootstrap Icons 1.11.3, vanilla JavaScript |
| Design system | Navy `#0B2545`, Emerald `#10B981`, Amber `#F59E0B`, off-white `#F8FAFB`, white |

## Repository layout

```
Give-Aids.slnx                 solution file
Database/
  schema.sql                   idempotent DDL generated from EF migrations
  seed.sql                     idempotent reference content
  backup-restore.md            backup / restore runbook
Docs/                          this documentation set
GiveAid/
  Program.cs                   composition root, auth, routing, migrate + seed
  Controllers/                 public, account, donation and member controllers
  Areas/Admin/                 administrator controllers and views
  Data/                        DbContext, model configuration, seeder
  Migrations/                  EF Core migration (InitialCreate)
  Models/                      entities and shared constants
  Services/                    auth, donations, uploads, audit, dashboard, paging
  ViewModels/                  screen models and validation rules
  Views/                       Razor views and shared layout
  wwwroot/                     CSS, JS, Bootstrap, images, uploads
```

## Status legend

Every feature in these documents is marked with the highest level of verification it actually reached:

- **Written** — code exists but has not been compiled.
- **Compiled** — the project builds with no errors (`dotnet build`).
- **Tested** — the behaviour was exercised against a running instance and a real SQL Server database.
- **Verified** — tested plus the expected database state and authorisation outcome were confirmed.

The current status of every feature is recorded in [07-Testing.md](07-Testing.md).
