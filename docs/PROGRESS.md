# KOKO — Progress

## Current status
- Current day: Day 1 — Foundation (In progress: steps 1-2 of 7 done)
- Last updated: 2026-12-06 by Antigravity
- Build: OK (0 warnings) · Tests: 1/1 · Last migration: —

## Day checklist
- [ ] Day 1 — Foundation
- [ ] Day 2 — Data model & seed
- [ ] Day 3 — Design & public pages
- [ ] Day 4 — Admin panel
- [ ] Day 5 — Pets, vaccines, ownership
- [ ] Day 6 — Appointment service & booking
- [ ] Day 7 — Vet panel & approval workflow
- [ ] Day 8 — REST API & tokens
- [ ] Day 9 — MCP server
- [ ] Day 10 — Hardening & report

## Log
<!-- One entry per day (and per handover). Template:
### Day N — <title> — YYYY-MM-DD
- Done: <step-by-step what was implemented, with file/class names>
- Not done: <unfinished steps>
- Verification: build OK/FAIL, tests X/Y, migration <name>
- Decisions: <choices made + short reason>
- Changes to earlier work: <what and why>
- How to test: <short manual steps>
- Suggested commit message(s): <Turkish>
-->

### Bootstrap — 2026-12-06 — Antigravity
- Prerequisites: dotnet 10.0.401 OK · dotnet ef 10.0.7 OK · git 2.52.0 OK · node NOT FOUND · SQL Server LocalDB: `sqllocaldb info` fails (registry configuration error).
- Repository: git repo exists but has NO commits and no README.md (guide expects README.md in the first commit).
- Created: `AGENTS.md` (exact PLAN Section 3 + "Related files" block), `docs/PROGRESS.md` (exact PLAN Section 4 + this entry).
- Decision (Bilal): plan files stay at the repository root: `KOKO_Veteriner_Proje_Plani.md` (= PLAN.md) and `AGENT_GUIDE.md`. The "Related files" block in AGENTS.md points to these real paths.
- No .NET solution created (Day 1).

### Day 1 — Foundation — 2026-12-06 (in progress)
- Done:
  - Prerequisites fixed: Node.js LTS v26.14.0 installed (winget). LocalDB works (instance `MSSQLLocalDB`, SQL 2019/2025); `SqlLocalDB.exe` is not on PATH — use `C:\Program Files\Microsoft SQL Server\170\Tools\Binn\SqlLocalDB.exe`.
  - `README.md` created with the header placeholders (student must make the first commit).
  - Step 1: `Koko.sln` (classic .sln format, not .slnx) with `src/Koko.Web` (ASP.NET Core MVC, net10.0) and `tests/Koko.Tests` (xUnit, references Koko.Web). Added `.gitignore`, `.editorconfig`, and `tests/Koko.Tests/SmokeTests.cs` (`Math_Works`).
  - Step 2: NuGet packages added. Koko.Web: Microsoft.EntityFrameworkCore.SqlServer/Tools/Design, Microsoft.AspNetCore.Identity.EntityFrameworkCore, Microsoft.AspNetCore.Identity.UI, Microsoft.AspNetCore.OpenApi (all 10.0.15), ModelContextProtocol.AspNetCore 2.4.1, Swashbuckle.AspNetCore.SwaggerUI 11.0.1 (Swagger UI chosen for API docs). Koko.Tests: Microsoft.EntityFrameworkCore.Sqlite 10.0.15.
- Not done: steps 3–7.
- Verification: build OK (0 warnings), tests 1/1, no migration yet.
- Decisions: `dotnet add package` picked EF Core 11.0.0 (needs net11.0) — all EF/Identity/OpenApi packages were pinned to 10.0.15 to match net10.0 (AGENTS.md says EF Core 10). Also used `dotnet new sln --format sln` because .NET 10 defaults to .slnx and the plan says Koko.sln.
- Notes: in this agent's sandbox, restore/test/EF/LocalDB need to run outside the sandbox (NuGet and LocalDB access).
- How to test: `dotnet build Koko.sln` then `dotnet test Koko.sln`.
- Suggested commit message(s): `Proje iskeleti ve test projesi eklendi` · `NuGet paketleri eklendi`

## Key locations
- Business rules: —
- Auth/ownership: —
- API: —
- MCP: —
- Localization: —
- Seed data: —

## Open issues / known bugs
- Student must make the first commit (README.md now exists).
- (Resolved 2026-12-06: Node.js installed; LocalDB works via full path.)

## Next steps
1. Day 1 step 3: ApplicationUser, AppDbContext, connection string (LocalDB) in appsettings.json, user-secrets init.
2. Then steps 4–7 of Day 1.
