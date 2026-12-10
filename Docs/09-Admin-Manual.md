# 9. Administrator manual

## 9.1 Getting in

1. Sign in at `/Account/Login` with an administrator account.
2. You are taken to `/Admin/Dashboard`. The public site remains available from **View public site** in
   the sidebar.
3. The sidebar groups functions into Overview, Content, People, Support and System. On a narrow
   screen, use the menu button in the top bar.

If you see "Access denied", the signed-in account does not have the `Admin` role.

## 9.2 Dashboard

The dashboard is entirely database-driven; there are no hard-coded numbers.

- **Members** — total member accounts and how many are active.
- **Donations received** — sum of successful donations, with successful and total counts.
- **Open queries** — queries with status Open or In Progress, plus unread contact messages.
- **Programmes** — total programmes and pending interest registrations.
- **Donations, last six months** — bar chart built from monthly totals.
- **Donations by cause category** — proportional bars per category.
- **Recent donations**, **Queries awaiting action** and **Newest members** — quick links.
- Four tiles for active causes, active NGOs, partners and gallery items.

## 9.3 Managing causes

**Content → Causes**

- Search by title or description; filter by category and active state.
- **New cause** opens the form: title, short description (card text), full description, category,
  target amount, raised amount, image, active and featured flags.
- **Edit** changes any field. Uploading a new image replaces the old uploaded file; images shipped
  with the site are never deleted.
- **Deactivate** hides the cause from the public site but keeps every donation and transaction. Use
  this instead of deleting.
- **Featured** causes appear first on the home page.
- The raised amount is normally maintained by successful donations. Edit it only to correct a
  historical import.

## 9.4 Members

**People → Members**

- Search by name or email, filter by role and status.
- **New account** creates a member or administrator with an initial password of at least eight
  characters.
- **Edit** changes name, email, phone, address, role and status. Leave the password blank to keep the
  current one; entering a new value resets it.
- **Deactivate** blocks sign-in without deleting donation history.
- **View** shows donation total, donation count, interest count and query count.
- Safeguards: you cannot deactivate your own account or remove your own administrator role.

## 9.5 Donations

**People → Donations**

- Search by donor name, email or reference; filter by status and cause.
- **View** shows the donor, linked member account (if any), cause, amount, message, anonymity,
  transaction reference, payment method and any failure reason.
- **Mark as refunded** is available only for a successful donation. It sets the status to `Refunded`,
  reduces the cause's raised amount and writes an audit entry. No record is deleted.

Members cannot edit or delete donations; this protects the integrity of the ledger.

## 9.6 NGOs and partners

**Content → NGOs** and **Content → Partners**

- NGOs: name, description, email, phone, address, website and logo; create, edit, deactivate.
- Partners: name, description, website, logo, display order and active flag.
- Deactivating an NGO hides it publicly but leaves its programmes in place.
- Display order controls the partner grid sequence (lower numbers first).

## 9.7 Programmes and categories

**Content → Programmes**

- Search by title or location; filter by category and status.
- The form captures title, description, category, delivery NGO (or "Delivered by Give-AID"), start
  and end dates, location, status and image. The end date cannot precede the start date.
- Use **View** to see the programme, its interests and a **Change status** control that moves it
  between Upcoming, Ongoing, Completed and Cancelled.

**Content → Programmes → Manage categories** opens the category screen:

- Categories with programme counts are listed.
- Enter a name and optional description and press **Save category** to add one.
- Press **Edit** on a row to load it into the form, change it and save.

## 9.8 Programme interests

**Content → Programme interests**

- Each row shows the member, programme, message and date.
- Choose a status — Pending, Confirmed or Cancelled — and press **Save**.
- Confirming tells the member (through their dashboard status) that they have been accepted.
- Search by member or programme; filter by status.

## 9.9 Gallery

**Content → Gallery**

- The grid shows the image, title, category, order and visibility.
- **Add image** requires a file (JPG, PNG, WEBP or GIF up to 5 MB), a title, optional caption,
  category and display order.
- **Edit** can replace the image; **Hide** removes it from the public gallery without deleting it.

## 9.10 About page

**Content → About page**

- Sections appear on the public About page in display order.
- Create or edit the title, subtitle, content, icon keyword and order.
- Supported icon keywords: `heart`, `target`, `eye`, `shield`, `book`, `users`, `chart`.
- **Hide** removes a section from the public page but keeps its text.

## 9.11 Contact messages

**Support → Contact messages**

- The header shows the unread count across all messages.
- Search by sender, subject or content; filter unread or read.
- Opening a message marks it read automatically.
- **Reply by email** opens your mail client with the recipient and subject filled in.
- **Internal notes** are visible only to administrators.
- **Mark read / Mark unread** toggles the state from the list.

## 9.12 Member queries

**Support → Queries**

- The header shows how many queries are Open.
- Search by subject, content, member name or email; filter by status.
- Opening a query shows the conversation. The reply box saves your message and sets the new status in
  one step; the member sees both immediately in their dashboard.
- The separate **Status** panel changes the status without adding a reply.
- Replies are attributed to the signed-in administrator.

## 9.13 Invitations

**People → Invitations**

- Create an invitation with title, description, event date and location.
- **Send to** chooses all active members (broadcast) or one member.
- Invitations begin as Pending. Members accept or decline from their dashboard.
- Broadcast invitations stay shared; when a member responds, a personal copy records their answer
  without affecting anyone else's.
- **Edit** changes the details or the status.

## 9.14 Audit log

**System → Audit log**

- Newest first, twenty per page.
- Search by action, administrator email or details; filter by entity.
- Entries include the actor, action, entity and id, details, IP address and UTC time.
- The log is append-only: there is no edit or delete function anywhere in the application.

## 9.15 Routine checklist

**Daily**

- Check the dashboard for unread messages and open queries.
- Reply to queries, then set the status.
- Review new donations and anything marked Failed.

**Weekly**

- Review pending programme interests.
- Publish new gallery images and update programme statuses.
- Check that active causes reflect current needs.

**Monthly**

- Reconcile successful donations against finance records.
- Take and verify a database backup (see `Database/backup-restore.md`).
- Review the audit log for unexpected account or content changes.

**Before any release**

1. Take a verified backup.
2. Apply migrations in a staging copy first.
3. Run the manual checklist in `Docs/07-Testing.md`.
4. Change any seeded demo passwords.

## 9.16 Guardrails

- Prefer **deactivate/hide** over deletion; the UI intentionally has no destructive delete for
  content, members or donations.
- You cannot deactivate yourself or remove your own admin role, which prevents accidental lockout.
- Every change you make is attributed to your account in the audit log.
- Never put real card details into the application; the payment step is a simulation.
- Do not share the generated administrator password file; delete it after the first login.
