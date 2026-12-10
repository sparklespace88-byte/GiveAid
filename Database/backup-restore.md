# Give-AID — Database backup and restore

The application uses **Microsoft SQL Server** (LocalDB for development). The database is named
`GiveAidDb`. All commands below use `sqlcmd`. Replace paths with folders that exist on your machine.

> Run these commands from a shell where `sqlcmd` is available. LocalDB is per-user, so the same
> Windows account that runs the application must run the backup/restore.

---

## 1. Verify the database exists

```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -C -Q "SELECT name, state_desc FROM sys.databases WHERE name = 'GiveAidDb';"
```

Expected: one row, `ONLINE`.

---

## 2. Create a full backup

```bash
mkdir C:\GiveAidBackups

sqlcmd -S "(localdb)\MSSQLLocalDB" -E -C -Q "BACKUP DATABASE GiveAidDb TO DISK = 'C:\GiveAidBackups\GiveAidDb_2026-11-26.bak' WITH INIT, COMPRESSION, NAME = 'GiveAidDb full backup';"
```

Verify the backup file and its contents:

```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -C -Q "RESTORE HEADERONLY FROM DISK = 'C:\GiveAidBackups\GiveAidDb_2026-11-26.bak';"
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -C -Q "RESTORE VERIFYONLY FROM DISK = 'C:\GiveAidBackups\GiveAidDb_2026-11-26.bak';"
```

A successful verify returns `The backup set on file 1 is valid.`

---

## 3. Restore the backup

Restoring over a live database requires exclusive access, so stop the application first
(`Ctrl+C` in the terminal running `dotnet run`).

```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -C -Q "ALTER DATABASE GiveAidDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;"

sqlcmd -S "(localdb)\MSSQLLocalDB" -E -C -Q "RESTORE DATABASE GiveAidDb FROM DISK = 'C:\GiveAidBackups\GiveAidDb_2026-11-26.bak' WITH REPLACE, RECOVERY;"

sqlcmd -S "(localdb)\MSSQLLocalDB" -E -C -Q "ALTER DATABASE GiveAidDb SET MULTI_USER;"
```

Then start the application again; EF Core will confirm the schema is current.

---

## 4. Restore to a different database name (safe rehearsal)

Useful for checking a backup without touching the running system. `MOVE` is required because the
logical file names already exist.

```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -C -Q "RESTORE DATABASE GiveAidDb_Test FROM DISK = 'C:\GiveAidBackups\GiveAidDb_2026-11-26.bak' WITH MOVE 'GiveAidDb' TO 'C:\GiveAidBackups\GiveAidDb_Test.mdf', MOVE 'GiveAidDb_log' TO 'C:\GiveAidBackups\GiveAidDb_Test_log.ldf', RECOVERY;"
```

Confirm the logical names with:

```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -C -Q "RESTORE FILELISTONLY FROM DISK = 'C:\GiveAidBackups\GiveAidDb_2026-11-26.bak';"
```

---

## 5. Rebuild the database from scripts (no backup)

If you only need the structure and reference content:

```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -C -Q "DROP DATABASE IF EXISTS GiveAidDb;"
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -C -i schema.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -C -d GiveAidDb -i seed.sql
```

The application's own seeder (`Data/DbSeeder.cs`) runs on startup when the `Users` table is empty
and creates the administrator, demo members, sample donations and support records. `seed.sql`
contains only content that does not depend on hashed passwords.

---

## 6. Recommended routine

| When | Action |
| --- | --- |
| Before a migration or upgrade | Full backup + `RESTORE VERIFYONLY` |
| Daily (production) | Full backup, retained 14 days |
| Weekly | Test-restore the newest backup to `GiveAidDb_Test` |
| Before deleting data | Export the affected table, then deactivate rather than delete |

Keep backups outside the web root and never commit `.bak` files to source control.
