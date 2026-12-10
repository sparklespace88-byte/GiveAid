# 6. Installation and configuration

## 6.1 Prerequisites

| Requirement | Version used | Notes |
| --- | --- | --- |
| .NET SDK | 9.0 or newer | `dotnet --list-sdks` |
| ASP.NET Core runtime | 9.0 | Included with the SDK |
| SQL Server | SQL Server 2025 Express LocalDB, instance `MSSQLLocalDB` | Any SQL Server 2019+ instance works |
| `sqlcmd` | Optional but recommended | For scripts, backups and inspection |
| Browser | Current Chrome, Edge, Firefox or Safari | |

No Node.js, npm, Docker, MySQL, PostgreSQL or SQLite is required or supported.

## 6.2 Get the code

Unzip the delivery archive (or clone the repository) and open a terminal at the folder that contains
`Give-Aids.slnx`.

```
Give-Aids.slnx
Database/
Docs/
GiveAid/
```

## 6.3 Start SQL Server LocalDB

```bash
sqllocaldb info MSSQLLocalDB
```

If the instance does not exist:

```bash
sqllocaldb create MSSQLLocalDB
```

Start it (the state must read `Running`):

```bash
sqllocaldb start MSSQLLocalDB
```

Verify connectivity:

```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -C -Q "SELECT @@VERSION;"
```

## 6.4 Configure the connection string

`GiveAid/appsettings.Development.json` contains the development connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=GiveAidDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

For a full SQL Server instance, replace `Server` with your instance name and use SQL authentication
if Windows authentication is not available:

```
Server=localhost;Database=GiveAidDb;User Id=giveaid;Password=***;TrustServerCertificate=True;MultipleActiveResultSets=true
```

Never commit real credentials. Use environment variables or a secret store in production:

```bash
export ConnectionStrings__DefaultConnection="Server=...;Database=GiveAidDb;..."
```

## 6.5 Configure seeding and the administrator account

```json
"Seed": {
  "AdminEmail": "giveaid.official0@gmail.com",
  "AdminPassword": "Admin@12345",
  "DemoMemberPassword": "Member@12345"
}
```

- `AdminPassword` is used **only** when the database has no users. Change it before any real use.
- If `AdminPassword` is empty, the application generates a strong random password and writes it to
  `GiveAid/App_Data/admin-credentials.txt`, logging a warning. Delete that file after the first login
  and change the password.
- `DemoMemberPassword` applies to the four seeded demo members. Remove or change these accounts
  before production use.
- Change the administrator password from **Profile → Change password** after first sign-in.

## 6.6 Restore packages and build

```bash
cd GiveAid
dotnet restore
dotnet build
```

A successful build ends with `Build succeeded.`

## 6.7 Create or update the database

The application applies migrations automatically at startup. To do it explicitly:

```bash
cd GiveAid
dotnet tool restore
dotnet ef database update
```

`dotnet-ef` is pinned in `GiveAid/dotnet-tools.json`. If the tool is missing:

```bash
dotnet tool install dotnet-ef --version 9.0.0
```

To rebuild from scripts instead:

```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -C -i ../Database/schema.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -C -d GiveAidDb -i ../Database/seed.sql
```

## 6.8 Run the application

With the HTTPS development certificate:

```bash
cd GiveAid
dotnet run
```

Then open <https://localhost:7080> (the HTTP port 5080 redirects to HTTPS outside Development).

For a loopback HTTP preview without trusting the developer certificate:

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet run --urls "http://localhost:5080"
```

Open <http://localhost:5080>. In Development only, HTTPS redirection is skipped; production always
redirects and sends HSTS.

On first start the application:

1. applies the EF Core migration (`InitialCreate`);
2. seeds roles, the administrator, demo members and sample content if `Users` is empty;
3. logs the administrator email.

## 6.9 Sign in for the first time

| Role | Email | Password |
| --- | --- | --- |
| Administrator | `giveaid.official0@gmail.com` | `Admin@12345` (development default) |
| Member | `amara.okafor@example.com` | `Member@12345` |
| Member | `daniel.mensah@example.com` | `Member@12345` |
| Member | `fatima.bello@example.com` | `Member@12345` |
| Member | `grace.achieng@example.com` | `Member@12345` |

These values come from `appsettings.Development.json`. If you change them before the first run, use
the new values. If the administrator password is blank, read it from `App_Data/admin-credentials.txt`.

## 6.10 Verify the installation

1. Home page loads and shows non-zero totals.
2. Register a new account and confirm you land on the member dashboard.
3. Make a donation, approve the simulated payment and confirm the receipt shows `Succeeded`.
4. Sign in as the administrator and confirm the dashboard totals changed.
5. Open a protected page while signed out and confirm you are redirected to login.

## 6.11 Configuration reference

| Key | Purpose | Default |
| --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | SQL Server connection | LocalDB `GiveAidDb` |
| `Seed:AdminEmail` | Administrator email | `giveaid.official0@gmail.com` |
| `Seed:AdminPassword` | Initial administrator password | empty in Production (generated) |
| `Seed:DemoMemberPassword` | Password for seeded demo members | `Member@12345` |
| `Logging:LogLevel:*` | Log verbosity | Information, warnings for EF SQL |

Uploaded images are written to `wwwroot/uploads/{causes|ngos|partners|programmes|gallery}`. Simulated
emails are written to `App_Data/emails`.

## 6.12 Troubleshooting

| Symptom | Cause | Fix |
| --- | --- | --- |
| `Invalid object name 'Roles'` at startup | Database exists but the migration was not applied to the running build | `dotnet ef database update`, then start again |
| `Cannot open database "GiveAidDb"` | LocalDB not running | `sqllocaldb start MSSQLLocalDB` |
| `The ASP.NET Core developer certificate is not trusted` | Dev certificate not trusted | `dotnet dev-certs https --trust`, or run over HTTP in Development |
| Login fails for seeded users | Seeder skipped because users already exist | Use the existing accounts, or reset a password through the admin panel |
| Port already in use | Another process holds 5080/7080 | `dotnet run --urls "http://localhost:5090"` |
| Images not shown after upload | `wwwroot/uploads` missing or not writable | Recreate the folder and check permissions |
| Email never arrives | Development uses a simulated email service | Read the HTML file in `App_Data/emails`, or the dev reset link on screen |
| Build error `file is locked by GiveAid` | The app is still running | Stop it, then rebuild |
