# ER Diagram — Give-AID

Rendered with Mermaid. The same model, with column detail and integrity rules, is documented in
[04-Database.md](04-Database.md).

```mermaid
erDiagram
    Roles ||--o{ Users : assigns
    Users ||--o{ Donations : makes
    Users ||--o{ ProgrammeInterests : registers
    Users ||--o{ Queries : submits
    Users ||--o{ QueryReplies : writes
    Users ||--o{ Invitations : receives
    DonationCauses ||--o{ Donations : receives
    Donations ||--|| DonationTransactions : settled_by
    Ngos ||--o{ Programmes : delivers
    ProgrammeCategories ||--o{ Programmes : classifies
    Programmes ||--o{ ProgrammeInterests : attracts
    Queries ||--o{ QueryReplies : answered_by
```

## Relationship summary

| Parent | Child | Cardinality | Optional? | Delete rule |
| --- | --- | --- | --- | --- |
| Roles | Users | 1 : N | No | Restrict |
| Users | Donations | 1 : N | Yes (`UserId` null for guests) | Restrict |
| DonationCauses | Donations | 1 : N | No | Restrict |
| Donations | DonationTransactions | 1 : 1 | Transaction created on payment | Cascade |
| Ngos | Programmes | 1 : N | Yes (`NgoId` null = delivered by Give-AID) | SetNull |
| ProgrammeCategories | Programmes | 1 : N | No | Restrict |
| Programmes | ProgrammeInterests | 1 : N | No | Cascade |
| Users | ProgrammeInterests | 1 : N | No | Cascade |
| Users | Queries | 1 : N | No | Cascade |
| Queries | QueryReplies | 1 : N | No | Cascade |
| Users (administrator) | QueryReplies | 1 : N | No | Restrict |
| Users | Invitations | 1 : N | Yes (`UserId` null = broadcast) | Cascade |

## Standalone content tables

`Partners`, `GalleryItems`, `AboutSections`, `ContactMessages` and `AuditLogs` have no outgoing
foreign keys. `AuditLogs.UserId` is stored as a plain value on purpose so that log history is not
affected by account changes.
