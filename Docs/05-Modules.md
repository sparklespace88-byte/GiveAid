# 5. Modules

Each module lists its routes, the data it reads or writes, and the rules it applies.

## 5.1 Public website

### Home (`/`)

- Live figures: total raised from successful donations, count of successful donations, active
  programmes, active partner NGOs and programme interest registrations.
- Featured causes (active, featured first), active programmes, active partners, published gallery
  items and the first active About section.
- Calls to action to donate, browse causes and join as a member.

### Causes (`/Causes`)

- Lists active causes, nine per page.
- Filters: category (six controlled values), free-text search across title and short description.
- Cards show image, category, funding progress and a direct donate link.
- Details page shows the full description, progress, remaining amount and related causes from the
  same category.

### Programmes (`/Programmes`)

- Lists all programmes with category, status and search filters.
- Details page shows dates, location, description, delivery NGO and the count of active interests.
- **Register interest** is a POST action restricted to members. It rejects duplicates, records an
  optional message with status `Pending`, and handles a race with the unique index by catching
  `DbUpdateException` and showing the same duplicate message.
- Anonymous visitors see a prompt to create an account; administrators see a note that registration
  is a member function.

### NGOs and Partners (`/Ngos`, `/Partners`)

- NGO list with programme counts and details page with contact information and its programmes.
- Partner grid ordered by `DisplayOrder` with logos and outbound links.
- Both hide inactive records.

### Gallery (`/Gallery`)

- Published items only, ordered by display order then newest.
- Category pills built from the distinct categories of published items.
- Images open in a lightbox with a caption; the lightbox closes on Escape or backdrop click.

### About (`/About`)

- Renders active sections in `DisplayOrder`, each with an icon tile, title, optional subtitle and
  content (line breaks preserved).
- Shows counts of partner NGOs, partners and programmes.

### Help centre (`/Help`)

- Eight frequently asked questions in an accessible accordion, contact details, and links to the
  contact form and member queries.

### Contact (`/Contact`)

- Validated form (name, email, subject, message).
- Stores a `ContactMessage` marked unread, logs the event and shows a confirmation.
- Does not send email; the administrator reads messages in the admin panel.

### Errors

- `/Home/Error` renders a branded page with a request reference; `?code=404` renders the not-found
  page with HTTP 404.
- `/Account/AccessDenied` explains that the account lacks permission.

## 5.2 Accounts

| Route | Method | Behaviour |
| --- | --- | --- |
| `/Account/Register` | GET/POST | Creates a member, signs in, writes audit |
| `/Account/Login` | GET/POST | Validates credentials, redirects admins to the admin dashboard and members to their return URL or dashboard |
| `/Account/Logout` | POST | Signs out and writes audit |
| `/Account/ForgotPassword` | GET/POST | Issues a reset token; neutral response either way |
| `/Account/ResetPassword` | GET/POST | Validates token and expiry, stores a new hash, clears the token |
| `/Account/Profile` | GET/POST | Updates name, phone, address; refreshes the cookie claims |
| `/Account/ChangePassword` | GET/POST | Requires the current password |
| `/Account/AccessDenied` | GET | Explains the refusal |

Rules:

- Email uniqueness is checked before insert and enforced by a unique index.
- Inactive accounts are refused at login with the same generic message as a wrong password.
- Registration requires explicit terms acceptance.
- Development shows the reset link on screen because SMTP is not configured; production shows only
  the neutral message.

## 5.3 Donations

| Route | Method | Access | Behaviour |
| --- | --- | --- | --- |
| `/Donations/Create` | GET | Anyone | Form with active causes; prefills member name and email |
| `/Donations/Create` | POST | Anyone | Validates cause and amount, creates a pending donation, redirects to payment |
| `/Donations/Pay/{id}` | GET | Owner, admin or matching reference | Simulated gateway page |
| `/Donations/Pay/{id}` | POST | same | Approves or declines, writes a transaction, updates the cause total on success |
| `/Donations/Confirmation/{id}` | GET | same | Receipt with reference and status |
| `/Donations/History` | GET | Member/Admin | All donations for the signed-in member |
| `/Donations/Details/{id}` | GET | Owner or admin | Read-only donation record |

Rules:

- Amount must be between 1 and 1,000,000.
- The cause must exist and be active at the time of submission.
- A donation can be paid once; replaying redirects to the confirmation.
- Only a successful donation changes `RaisedAmount`.
- Members have no route that edits or deletes a donation.
- The payment screen states that payments are simulated and no card data is collected.

## 5.4 Member dashboard

| Route | Purpose |
| --- | --- |
| `/Dashboard` | Totals, recent donations, interests, invitations; admins are redirected to the admin dashboard |
| `/Dashboard/Donations` | Full donation list with a read-only detail link |
| `/Dashboard/Interests` | Interests with status and a cancel action |
| `/Dashboard/Queries` | Query list and a create form |
| `/Dashboard/QueryDetails/{id}` | The query and all administrator replies |
| `/Dashboard/Invitations` | Broadcast and personal invitations; accept/decline |
| `/Dashboard/CancelInterest/{id}` | POST; sets status `Cancelled` |
| `/Dashboard/RespondToInvitation/{id}` | POST; accepts or declines, creating a personal copy for broadcasts |

Every query and mutation is scoped by `UserId` from the authentication cookie, never by a value
supplied by the browser.

## 5.5 Administration

All routes live under `/Admin/{Controller}` and require the `Admin` role through
`AdminBaseController`. Each module shares a list screen with search, filters and pagination, a form
screen used for both create and edit, and a deactivate/publish toggle with a confirmation dialog.

### Dashboard

Real aggregates: members (total and active), donations (count, total amount and successful count),
active causes, NGOs, partners, programmes, pending queries, unread messages, gallery items and
pending interests. A six-month donations bar chart is rendered from server data, and donations by
cause category are shown as proportional bars. Recent donations, newest members and outstanding
queries are listed with links.

### Causes

- Search by title/description, filter by category and active state.
- Create and edit title, short description, full description, category, target, raised amount,
  image, active and featured flags.
- Image upload replaces the previous file safely.
- Deactivation hides the cause publicly and keeps its donations.

### Members

- Search by name/email, filter by role and active state.
- Create accounts with a chosen role and initial password; edit details, role, status and optionally
  reset the password.
- An administrator cannot deactivate their own account or remove their own administrator role.
- Member details page shows donation total, donation count, interest count and query count.

### Donations

- Search by donor, email or reference; filter by status and cause.
- Detail view shows donor, member link, cause, transaction, gateway reference and failure reason.
- A successful donation can be marked refunded; this reduces the cause total and is audited. No
  record is deleted.

### NGOs, partners, programmes, categories

- Full create/edit/toggle for NGOs and partners, with logo upload.
- Programmes: create/edit with category, NGO, dates, location, status and image; a separate action
  changes status; end date cannot precede start date.
- Programme categories: list with usage counts, plus add/update through one form.

### Programme interests

- Search by member or programme, filter by status.
- Set each registration to `Pending`, `Confirmed` or `Cancelled`.

### Gallery

- Grid of items with visibility; search and filter by published state.
- Create requires an image; edit can replace it; publish/hide is a single action.

### About sections

- Ordered list with visibility; create/edit title, subtitle, content, icon keyword and order.

### Contact messages

- Unread count, search, read/unread filter.
- Opening a message marks it read; internal notes can be saved; read state can be toggled from the
  list.

### Queries

- Search and status filter, open-query count.
- Detail page shows the member, the original message and the conversation; the administrator writes
  a reply and chooses the new status in one submission.
- Status can also be changed independently.

### Invitations

- Broadcast (all active members) or targeted to one member.
- Edit title, description, event date, location, audience and status.

### Audit log

- Newest first, 20 per page, searchable by action/email/details and filterable by entity.
- Read-only: there is no edit or delete route.
