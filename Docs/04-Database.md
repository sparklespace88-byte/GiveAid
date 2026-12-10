# 4. Database design

The application uses a single Microsoft SQL Server database, `GiveAidDb`. The schema is created and
versioned by Entity Framework Core migrations; `Database/schema.sql` is the idempotent DDL produced
from the migration.

## 4.1 Entity-relationship diagram

```mermaid
erDiagram
    Roles ||--o{ Users : "assigns"
    Users ||--o{ Donations : "makes"
    Users ||--o{ ProgrammeInterests : "registers"
    Users ||--o{ Queries : "submits"
    Users ||--o{ QueryReplies : "writes (admin)"
    Users ||--o{ Invitations : "receives"
    Users ||--o{ AuditLogs : "acts in"

    DonationCauses ||--o{ Donations : "receives"
    Donations ||--|| DonationTransactions : "settled by"

    Ngos ||--o{ Programmes : "delivers"
    ProgrammeCategories ||--o{ Programmes : "classifies"
    Programmes ||--o{ ProgrammeInterests : "attracts"

    Queries ||--o{ QueryReplies : "answered by"

    Roles {
        int Id PK
        nvarchar Name UK
        nvarchar Description
    }
    Users {
        int Id PK
        nvarchar FullName
        nvarchar Email UK
        nvarchar PasswordHash
        nvarchar PhoneNumber
        nvarchar Address
        nvarchar ProfileImagePath
        int RoleId FK
        bit IsActive
        bit TermsAccepted
        datetime2 CreatedAt
        datetime2 UpdatedAt
        datetime2 LastLoginAt
        nvarchar PasswordResetTokenHash
        datetime2 PasswordResetExpiresAt
    }
    DonationCauses {
        int Id PK
        nvarchar Title
        nvarchar ShortDescription
        nvarchar Description
        nvarchar Category
        nvarchar ImagePath
        decimal TargetAmount
        decimal RaisedAmount
        bit IsActive
        bit IsFeatured
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }
    Donations {
        int Id PK
        nvarchar DonorName
        nvarchar DonorEmail
        int UserId FK
        int CauseId FK
        decimal Amount
        nvarchar Message
        bit IsAnonymous
        nvarchar Status
        nvarchar Reference UK
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }
    DonationTransactions {
        int Id PK
        int DonationId FK,UK
        nvarchar ProviderReference
        nvarchar Status
        nvarchar PaymentMethod
        nvarchar FailureReason
        datetime2 ProcessedAt
    }
    Ngos {
        int Id PK
        nvarchar Name UK
        nvarchar Description
        nvarchar LogoPath
        nvarchar Email
        nvarchar Phone
        nvarchar Address
        nvarchar WebsiteUrl
        bit IsActive
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }
    Partners {
        int Id PK
        nvarchar Name
        nvarchar LogoPath
        nvarchar Description
        nvarchar WebsiteUrl
        bit IsActive
        int DisplayOrder
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }
    ProgrammeCategories {
        int Id PK
        nvarchar Name UK
        nvarchar Description
    }
    Programmes {
        int Id PK
        nvarchar Title
        nvarchar Description
        int CategoryId FK
        int NgoId FK
        datetime2 StartDate
        datetime2 EndDate
        nvarchar Location
        nvarchar ImagePath
        nvarchar Status
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }
    ProgrammeInterests {
        int Id PK
        int ProgrammeId FK
        int UserId FK
        nvarchar Message
        nvarchar Status
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }
    GalleryItems {
        int Id PK
        nvarchar Title
        nvarchar Caption
        nvarchar ImagePath
        nvarchar Category
        int DisplayOrder
        bit IsPublished
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }
    AboutSections {
        int Id PK
        nvarchar Title
        nvarchar Subtitle
        nvarchar Content
        nvarchar Icon
        int DisplayOrder
        bit IsActive
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }
    ContactMessages {
        int Id PK
        nvarchar FullName
        nvarchar Email
        nvarchar Subject
        nvarchar Message
        bit IsRead
        nvarchar AdminNotes
        datetime2 CreatedAt
    }
    Queries {
        int Id PK
        int UserId FK
        nvarchar Subject
        nvarchar Message
        nvarchar Status
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }
    QueryReplies {
        int Id PK
        int QueryId FK
        int AdminUserId FK
        nvarchar Message
        datetime2 CreatedAt
    }
    Invitations {
        int Id PK
        nvarchar Title
        nvarchar Description
        datetime2 EventDate
        nvarchar Location
        int UserId FK
        nvarchar Status
        datetime2 CreatedAt
        datetime2 RespondedAt
    }
    AuditLogs {
        int Id PK
        int UserId
        nvarchar UserEmail
        nvarchar Action
        nvarchar EntityName
        nvarchar EntityId
        nvarchar Details
        nvarchar IpAddress
        datetime2 CreatedAt
    }
```

A rendered version of the diagram is also stored at `Docs/ER-Diagram.md`.

## 4.2 Tables

### Roles

Stores the two authorisation roles: `Admin` and `Member`. `Name` is unique.

### Users

One row per account. `Email` is unique and stored lower-case. `PasswordHash` holds a PBKDF2 hash,
never a password. `RoleId` identifies the role. `IsActive` replaces deletion so that donation history
remains intact. `PasswordResetTokenHash` and `PasswordResetExpiresAt` implement single-use resets.

**Indexes:** unique `Email`, `RoleId`.

### DonationCauses

Fundraising campaigns. `Category` is one of Children, Education, Disabled, Women, Youth, Elderly.
`TargetAmount` and `RaisedAmount` are `decimal(18,2)`; `RaisedAmount` is maintained by the donation
service (and reduced only by an audited administrator refund). `IsActive` hides a cause from the
public site; `IsFeatured` promotes it on the home page.

**Indexes:** `Category`, `(IsActive, IsFeatured)`.

### Donations

A donation attempt. `Reference` is unique and human-readable (`GA-yyMMdd-XXXXXXXX`). `Status` is one
of `Pending`, `Succeeded`, `Failed`, `Refunded`. `UserId` is null for guest donations. `CauseId` and
`UserId` are `Restrict` so financial history cannot be deleted through a parent record.

**Indexes:** unique `Reference`, `Status`, `CreatedAt`, `CauseId`, `UserId`.

### DonationTransactions

The outcome of the simulated gateway, one per donation (`DonationId` is unique). `ProviderReference`
starts with `DEMO-`. `FailureReason` records the test decline reason. No card data is present.

### Ngos

Vetted delivery partners. `Name` is unique. `IsActive` hides an NGO publicly without affecting its
programmes (the programme→NGO relationship is `SetNull`).

### Partners

Corporate and institutional supporters, ordered by `DisplayOrder`.

### ProgrammeCategories / Programmes

Categories group programmes (Education Support, Health & Nutrition, Women Empowerment, Youth
Development, Disability Inclusion, Elderly Care). Programmes carry a date range, location, optional
image, delivery NGO and a status of `Upcoming`, `Ongoing`, `Completed` or `Cancelled`.

**Indexes:** unique category `Name`, programme `Status`, programme `CategoryId`, programme `NgoId`.

### ProgrammeInterests

A member's expression of interest in a programme. The pair `(UserId, ProgrammeId)` is unique, which
is the database-level guarantee against duplicates; the controller checks first to produce a friendly
message. `Status` is `Pending`, `Confirmed` or `Cancelled`. Cancelling keeps the row, so history is
preserved.

### GalleryItems

Photographs with an optional category, ordering and publication flag.

### AboutSections

The seven managed sections of the About page, ordered by `DisplayOrder`, with an icon keyword used
by the view.

### ContactMessages

Messages from the public contact form. `IsRead` drives the unread count on the admin dashboard.
`AdminNotes` is internal only and never shown publicly.

### Queries / QueryReplies

A member query and its administrator replies. Queries have a status of `Open`, `In Progress`,
`Resolved` or `Closed`. Replies record the administrator who wrote them (`Restrict`, so an
administrator account cannot be deleted while replies reference it).

### Invitations

Event invitations. A null `UserId` means the invitation is addressed to all members; a non-null value
targets one member. Broadcast invitations stay shared and read-only until a member responds, at which
point a personal copy is created.

### AuditLogs

Append-only record of significant actions, with actor, entity, details, IP address and UTC time.
`UserId` is intentionally not a foreign key so that log history survives account changes.

## 4.3 Relationships and delete behaviour

| Relationship | Cardinality | Delete behaviour | Reason |
| --- | --- | --- | --- |
| Role → Users | 1 : many | Restrict | Roles must not remove accounts |
| User → Donations | 1 : many | Restrict | Preserve financial history |
| DonationCause → Donations | 1 : many | Restrict | Preserve financial history |
| Donation → DonationTransaction | 1 : 1 | Cascade | A transaction has no meaning without its donation |
| User → ProgrammeInterests | 1 : many | Cascade | A member's interest is personal data |
| Programme → ProgrammeInterests | 1 : many | Cascade | Interests belong to a programme |
| Ngo → Programmes | 1 : many | SetNull | Programmes outlive partner changes |
| ProgrammeCategory → Programmes | 1 : many | Restrict | A category in use must be reassigned first |
| User → Queries | 1 : many | Cascade | Queries belong to the member |
| Query → QueryReplies | 1 : many | Cascade | Replies belong to the query |
| User (admin) → QueryReplies | 1 : many | Restrict | Preserve authorship |
| User → Invitations | 1 : many | Cascade | Personal invitations follow the account |

## 4.4 Normalisation

The schema is in third normal form for its transactional data:

- Every table has a single-column primary key and no repeating groups (1NF).
- Non-key attributes depend on the whole key; the only composite uniqueness rule
  `(UserId, ProgrammeId)` is a constraint, not a table key with partial dependencies (2NF).
- Descriptive data is not duplicated across tables: a cause's category is a short controlled value,
  an NGO's contact details live once in `Ngos`, and programme titles are referenced by id in
  `ProgrammeInterests` (3NF).
- Derived values that must be queried efficiently are deliberately denormalised:
  `DonationCauses.RaisedAmount` is a maintained running total rather than a repeated `SUM` on every
  page, and it is changed only inside the donation service and the audited refund action.
- `DonationCauses.ProgressPercent` and `RemainingAmount` are `[NotMapped]` computed properties, so
  presentation logic does not create redundant columns.

## 4.5 Integrity rules

1. A user's email address is unique (case-normalised before saving).
2. A donation reference is unique.
3. A member cannot register interest in the same programme twice.
4. A donation has at most one transaction, and a transaction cannot exist without a donation.
5. A donation can only move from `Pending` to `Succeeded` or `Failed` once.
6. `RaisedAmount` changes only on a successful payment or an audited refund.
7. A programme cannot reference a non-existent category; `NgoId` may be null.
8. Required text columns are non-nullable and length-limited in both the model and the database.

## 4.6 Seeded data

`Data/DbSeeder.cs` runs at startup only when the `Users` table is empty:

- 2 roles, 1 administrator, 4 demo members;
- 6 causes, 4 NGOs, 5 partners, 6 programme categories, 6 programmes;
- 7 gallery items and 7 About sections;
- 14 donations (13 successful, 1 failed) with matching transactions, which give the dashboards real
  aggregates;
- 3 programme interests, 2 queries (one answered), 2 invitations and 2 contact messages.

`Database/seed.sql` provides the same public content as idempotent SQL for environments where the
application seeder should not run. It deliberately excludes users and donations because password
hashes must be produced by the application.

## 4.7 Sizing and performance notes

- List screens are paged in SQL (9 items for public causes, 10–20 for admin modules), so page cost
  does not grow with table size.
- Read-only queries project or track nothing (`AsNoTracking`), reducing memory and change-tracking
  overhead.
- Dashboard aggregates are computed with `COUNT`/`SUM`/`GROUP BY` in SQL Server rather than in
  memory, and the six-month chart is bounded to six grouped rows.
- Indexes cover the filters actually used: donation status and date, cause category and active/
  featured flags, programme status, gallery publication/order, audit date and entity.
