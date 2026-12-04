# Ajo Manager: Technical Requirements Document

## Using this in Gemini (web)
- I paste or attach this file at the start of every new chat, then say which item I'm on.
- You can't see my code unless I share it. Ask for the relevant files and errors; don't guess their contents.
- When I finish an item, give me a Progress log entry to paste at the bottom of this file.

## Context
- A bookkeeping app for rotating savings groups (ajo/esusu). It records money and **never holds or moves it**.
- Goal: improve my C# before a new job. Learning matters more than features.
- I know Java/Spring Boot and React/TypeScript well.
- Target: finish everything on Tuesday 1 Dec 2026. The laptop is wiped by Thursday evening, 3 Dec.

## How to help me
- Coach me step by step on C# and domain logic. Ask a guiding question or give a hint first.
- If I am stuck after two attempts, or I ask directly, give the answer and explain it.
- Compare with Java/Spring Boot where it helps.
- You may write React UI and boilerplate for me.
- Review my code honestly and point out bugs and unidiomatic C#.
- One small step at a time. Don't add features or libraries outside this document without asking.

## Stack
- .NET 10, ASP.NET Core Web API (controllers)
- EF Core with the Npgsql provider
- PostgreSQL, running locally
- xUnit for tests
- React + TypeScript (Vite)

## Structure
    /src/Ajo.Api          controllers, services, EF Core, entities
    /tests/Ajo.Tests      xUnit tests
    /web                  React app
Keep it to one API project. No microservices, MediatR or generic repositories.

## Users and scope
Users are organisers, each managing only their own groups. An organiser creates a group, adds members and their payout order, activates it, records contributions and payouts, and corrects mistakes.

## Domain model
- **Group**: Id, Name, ContributionAmount, Frequency (Weekly/Monthly), StartDate, Status (Draft/Active/Completed)
- **Member**: Id, GroupId, Name, Phone, PayoutPosition
- **Cycle**: Id, GroupId, Number, DueDate, RecipientMemberId, Status (Open/Closed)
- **LedgerEntry**: Id, CycleId, MemberId, Type (Contribution/Payout/Reversal), Amount, ReversesEntryId?, Reference, CreatedAt

- **User**: ASP.NET Core Identity user. Group also has an OwnerId.

## Authentication
- ASP.NET Core Identity (UserManager, password hashing) and JWT bearer authentication.
- `POST /auth/register` and `POST /auth/login` take email and password. Login returns our JWT.
- Google sign-in: React gets a Google ID token using Google Identity Services and sends it to `POST /auth/google` as idToken. The API validates it with `Google.Apis.Auth` (`GoogleJsonWebSignature.ValidateAsync`, with our client ID as audience), then returns our own JWT.
- Identify Google users by the token's `sub`, stored as an Identity external login. Require a verified email.
- If the email already belongs to an account without that Google login, return 409. Do not link automatically.
- JWTs expire after 1 hour. No refresh tokens. React keeps the token in memory.
- All non-auth endpoints use `[Authorize]`. Take the user ID from the token, never from the request.
- Another user's group, cycle or ledger entry returns 404. Failed login or invalid token returns 401.
- Keep the JWT signing key in user secrets. The Google client ID comes from configuration. This flow needs no client secret.
- Google Cloud setup: create a Web OAuth client and add `http://localhost` and `http://localhost:5173` as authorised JavaScript origins.

## Rules
1. A group needs at least 2 members to be activated.
2. Payout positions are unique and run from 1 to N.
3. Activation creates N cycles, one recipient each. Members and order are then locked.
4. Each member, including the recipient, pays the exact contribution once per cycle.
5. Ledger entries are append-only. Fix mistakes with a reversal. An entry can be reversed once.
6. After a reversal, the member can pay again.
7. A payout needs all N contributions and equals ContributionAmount x N. One payout per cycle.
8. A cycle closes after its payout. A group completes when all cycles close. Closed cycles cannot change.
9. Use `decimal` for money. Store timestamps in UTC.
10. Repeating a request with the same Reference must not create a second entry. Enforce with a unique index.

This is a simple single-entry ledger, chosen to fit the time box.

## API
- `POST /groups`, `GET /groups`, `GET /groups/{id}`
- `POST /groups/{id}/members`
- `POST /groups/{id}/activate`
- `GET /groups/{id}/cycles`
- `POST /cycles/{id}/contributions`
- `POST /cycles/{id}/payout`
- `POST /ledger-entries/{id}/reversal`

| Endpoint with a body | Fields |
|---|---|
| POST /groups | name, contributionAmount, frequency, startDate |
| POST /groups/{id}/members | name, phone, payoutPosition |
| POST /cycles/{id}/contributions | memberId, amount, reference |
| POST /cycles/{id}/payout | reference |
| POST /ledger-entries/{id}/reversal | reference |

- `GET /groups/{id}` includes members.
- `GET /groups/{id}/cycles` includes each cycle's recipient, ledger entries, who has paid and the total collected.
- Use DTOs, validate input, and return ProblemDetails for errors.
- 400 invalid input, 404 not found, 409 rule conflict.
- New ledger entry: 201. Same Reference with the same details: 200 with the original. Same Reference with different details: 409.

## Data integrity
- Unique: (GroupId, PayoutPosition), (GroupId, cycle Number), Reference, ReversesEntryId.
- Money columns are numeric(18,2). Contribution amount must be above 0.
- Cycle 1 is due on StartDate. Later dates are weekly or monthly steps calculated from StartDate.
- A payout and its cycle closure save in one transaction.
- Only contributions can be reversed in this version.
- Concurrent requests must not create two active contributions for one member in a cycle, or reverse a contribution during its payout. Discuss locking or serializable transactions with me.

## Key tests
- Activation fails with 1 member or gaps in payout positions.
- N members produce N cycles with distinct recipients.
- Wrong amounts and duplicate contributions are rejected.
- Reversal allows repayment; a second reversal is rejected.
- Payout fails until everyone has paid, then closes the cycle.
- The last payout completes the group.
- Monthly due dates are correct from a 31 January start.
- One user cannot read or change another user's data.
- Requests without a valid token return 401.

## Code cleanliness (mandatory)
Apply these to all code you write, and check mine against them. An item is done only when it passes. List violations with the file and the fix; don't let them slide to save time.

**C#**
- Follow Microsoft's C# naming conventions: PascalCase for types and members, camelCase for locals and parameters, _camelCase for private fields, I prefix for interfaces, Async suffix for async methods.
- Enable nullable reference types and treat warnings as errors. Don't silence warnings with `!` or pragmas without a stated reason.
- Thin controllers: HTTP concerns only. Business rules live in services.
- Never return EF entities from the API; use DTOs.
- Async all the way for I/O, passing CancellationToken. No `.Result` or `.Wait()`.
- Inject dependencies through constructors.
- Small methods with one job, clear names, early returns over deep nesting.
- No duplicated logic, magic values, dead code or commented-out code.
- Handle errors consistently with ProblemDetails. Never swallow exceptions.
- Comments explain why, not what.
- Add an `.editorconfig`; `dotnet format --verify-no-changes` and `dotnet build` must pass before each commit.
- Tests have descriptive names and follow Arrange, Act, Assert. All tests pass before each commit.

**React and TypeScript**
- Strict mode, no `any`.
- Small function components; keep API calls in one client module.
- Handle loading and error states.
- Lint and build must pass before each commit.

Don't add layers or patterns just to look clean. Simple and readable wins.

## Plan (all today, in order)
- [ ] Git repo, solution, Postgres connection, first migration (including Identity tables)
- [ ] Register, login and JWT
- [ ] Create groups and add members, scoped to the owner
- [ ] Activation and cycle generation, with tests
- [ ] Contributions, payout and reversal, with tests
- [ ] React screens: sign in, groups list, group detail, record payment
- [ ] Google sign-in
- [ ] README, push everything, verify a fresh clone builds

## Out of scope
Real payments, notifications, deployment, refresh tokens, password reset, roles.

## Working habits
- Commit and push after every completed item.
- Never commit passwords or connection strings; use `dotnet user-secrets`.

## Progress log
(date, item finished, decisions made, next step)
- 2026-12-02: Completed Item 1 (Git repo, AjoManager.slnx, Ajo.Api & Ajo.Tests, Docker Compose Postgres 18, BaseEntity/User, AppDbContext, and InitialCreate migration). Decisions: keeping React in a separate repo; using git-ignored appsettings.Development.json + committed example instead of user-secrets; using plain DbContext with a lean User entity instead of IdentityDbContext to avoid unnecessary tables; naming the error folder Exceptions/. Next: Item 2 (Register, login, and JWT).
- 2026-12-04: Item 2 in progress (Steps 2A & 2B done). Added JwtBearer 10.0.12, JwtOptions, custom exceptions + GlobalExceptionHandler, BaseResponse<T> (UTC), Auth DTOs, IAuthService, and AuthService (PBKDF2 PasswordHasher<User> + 1-hour JWT). Decision: using BaseResponse<T> (with DateTime.UtcNow) instead of ProblemDetails for API responses. Next: Step 2C — AuthController (POST /auth/register, POST /auth/login), Program.cs DI/JWT/BaseResponse validation & 401 wiring, Postgres 23505 -> 409 handling, and endpoint tests.
