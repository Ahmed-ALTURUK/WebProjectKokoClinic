# KOKO Veteriner Kliniği — Project Context (READ BEFORE EVERY TASK)

## What this is
University course project (Web Programlama, Sakarya University, 2026-2027 Fall).
Veterinary clinic appointment & patient tracking system for ONE clinic: "KOKO Veteriner Kliniği".
Solo student developer. Instructors will ask the student to explain any line of code in a face-to-face
presentation — keep code simple, idiomatic, consistent, and add short comments where logic is non-obvious.
No clever tricks, no unnecessary abstractions, no extra frameworks beyond the stack below.

## Mandatory stack
- ASP.NET Core MVC, .NET 10 (LTS), C#
- SQL Server via EF Core 10 (Code First + Migrations), LINQ
- ASP.NET Core Identity with roles
- ModelContextProtocol.AspNetCore (official MCP C# SDK), HTTP transport — verify API names against the package's current docs/README before using
- Bootstrap 5 (bootstrap.rtl.min.css for Arabic), HTML5, CSS3, JavaScript, jQuery, jQuery Validation Unobtrusive
- No paid AI APIs.

## Solution layout
- src/Koko.Web (single web project), tests/Koko.Tests (xUnit, EF Core SQLite in-memory for service tests)
- Koko.Web folders: Models/Entities, Models/Enums, Data (AppDbContext, Configurations, Seed), Services (interfaces + implementations),
  Dtos, ViewModels, Controllers (public + member), Areas/Admin, Areas/Veteriner, Api (API controllers), Mcp (MCP tool classes),
  Authentication (personal access token handler), Localization/Resources, wwwroot.

## Step workflow (MANDATORY for every numbered step of a task)
1. Implement ONE numbered step.
2. Verify:
   - `dotnet build` → 0 errors (fix warnings you introduced).
   - `dotnet test` → all tests pass. Never delete, skip or weaken a test to make it pass.
   - If the model changed: add a migration and apply it (`dotnet ef database update`).
   - If UI/API changed: run the app and check the affected page/endpoint once.
3. If anything fails, fix it before continuing. If you cannot fix it, record it in docs/PROGRESS.md "Open issues" and stop.
4. Update docs/PROGRESS.md (see "Progress tracking").
5. STOP and report to the student:
   - Files changed (created/modified/deleted)
   - Verification results (build, tests passed/failed counts, migration name)
   - The key code to review: short snippets (most important methods only) with a one-line explanation each
   - How to test manually (2–4 steps)
   - A suggested commit message in Turkish and which files to include
   Then WAIT for the student to reply "continue" before starting the next step.

## Architecture rules (STRICT)
1. ALL business rules live in Services. MVC controllers, API controllers and MCP tools are thin and call the SAME services. Never duplicate a rule.
2. Services get the current user through an `ICurrentUser` abstraction (UserId, IsAdmin, IsVeteriner, VeterinerId) and enforce ownership.
   A member must never read/modify another member's pets, vaccines, appointments or notes — not via MVC (changing ids in the URL), API or MCP.
   Unauthorized access to a specific resource returns NotFound (do not reveal existence).
3. Service methods return a `Result`/`Result<T>` type with an error code enum (e.g. RandevuHata) instead of throwing for business failures.
   Error codes are translated in the UI (resx) and returned as readable text by API/MCP.
4. API controllers return DTOs only (never entities), use correct status codes: 200, 201 (+Location), 204, 400 (ValidationProblemDetails),
   401, 403, 404, 409 (appointment conflict). Use ProblemDetails for errors.
5. Validation on BOTH sides: DataAnnotations + unobtrusive client validation, and server-side checks in services.
6. Async EF everywhere; AsNoTracking for reads; project to ViewModels/DTOs with Select.
7. Secrets never committed. Connection string default in appsettings.json is LocalDB with Trusted_Connection (no password);
   anything with a password goes to `dotnet user-secrets`. Personal tokens are stored hashed (SHA-256), shown once.
8. Naming: domain types in Turkish WITHOUT Turkish characters (Hizmet, Veteriner, EvcilHayvan, AsiKaydi, Randevu, MuayeneNotu...).
   Other identifiers may be English. UI text never hardcoded — always localized.
9. Deleting things with history: Hizmet/Veteriner that have appointments are deactivated (AktifMi=false), not hard-deleted; show a friendly message.
10. Do NOT run `git commit` or `git push`. The student commits manually.
11. At the end of every task: full verification (build, tests, migrations applied, app runs), list all changed files,
    write a short plain-English explanation of the key code written today, and update docs/PROGRESS.md.

## Roles
- Admin — seeded. Email from config `Seed:AdminEmail` (placeholder `OGRENCI_NO@sakarya.edu.tr`), password `sau`.
  Identity password policy must allow it: RequiredLength=3, RequireDigit/Uppercase/Lowercase/NonAlphanumeric=false. RequireConfirmedAccount=false.
- Veteriner — accounts are created ONLY by Admin (no self-registration). Approves/rejects own appointments, completes them,
  writes muayene notu, manages vaccine records of pets that have appointments with them.
- Uye (pet owner) — self-registers; manages own pets and appointments.

## Domain model
- ApplicationUser : IdentityUser — AdSoyad (req, ≤100), Telefon (≤20)
- KisiselErisimAnahtari — Id, KullaniciId, Ad, TokenHash, Onek (first 8 chars), OlusturmaTarihi, SonKullanimTarihi?, IptalMi
- KlinikBilgi (single row) — Ad, Adres, Telefon, AcilTelefon, Eposta, HakkimizdaMetni
- KlinikCalismaSaati — Gun (DayOfWeek, unique), AcilisSaati (TimeOnly), KapanisSaati (TimeOnly), KapaliMi
- Hizmet — Ad (req ≤100), Aciklama, SureDakika (5–480), Ucret (decimal(10,2) ≥0), IkonAdi, AktifMi
- UzmanlikAlani — Ad (unique)
- Veteriner — AdSoyad, Unvan, Biyografi, FotografYolu?, KullaniciId (1–1 ApplicationUser), AktifMi;
  many-to-many UzmanlikAlanlari; many-to-many Hizmetler (services this vet can perform)
- VeterinerMusaitlik — VeterinerId, Gun (DayOfWeek), BaslangicSaati, BitisSaati (TimeOnly); windows of the same vet/day must not overlap; Baslangic < Bitis
- EvcilHayvan — Ad, Tur (enum: Kedi, Kopek, Kus, Tavsan, Hamster, Surungen, Diger), Irk, DogumTarihi (DateOnly, not future),
  Kilo (decimal 0.01–200), FotografYolu? (optional), SahipId
- AsiKaydi — EvcilHayvanId, AsiAdi, YapildigiTarih (not future), SonrakiDozTarihi? (> YapildigiTarih), VeterinerId?, Notlar
- Randevu — EvcilHayvanId, HizmetId, VeterinerId, Baslangic, Bitis (DateTime, clinic local time), SureDakika & Ucret
  (snapshot copied from Hizmet at creation), Durum, SahipNotu?, RedNedeni?, OlusturmaTarihi, GuncellemeTarihi
- RandevuDurumu enum — Bekliyor, Onaylandi, Reddedildi, Tamamlandi
- MuayeneNotu — RandevuId (unique, 1–1), Bulgular, Tani, Tedavi, Notlar, Tarih
- Content: BlogYazisi (Baslik, Ozet, Icerik, GorselYolu, YayinTarihi), Sss (Soru, Cevap, Sira),
  MusteriYorumu (AdSoyad, Yorum, Puan 1–5, YayindaMi), GaleriFoto (Baslik, GorselYolu, Sira),
  IletisimMesaji (AdSoyad, Eposta, Konu, Mesaj, Tarih, OkunduMu)

## Appointment rules (RandevuService) — single source of truth
- Booking [Baslangic, Baslangic + Hizmet.SureDakika) is valid only if ALL hold:
  a) start is in the future; b) Hizmet and Veteriner are active and the vet offers this Hizmet;
  c) interval fully inside the clinic's working hours for that weekday (and the clinic is not closed);
  d) interval fully inside ONE of the vet's availability windows for that weekday;
  e) no overlap with the vet's Bekliyor/Onaylandi appointments (overlap: a.Start < b.End && b.Start < a.End);
  f) the pet belongs to the booking user and has no overlapping Bekliyor/Onaylandi appointment.
  Each failed rule returns its own error code (GecmisTarih, HizmetVerilmiyor, KlinikKapali, HekimMusaitDegil, HekimCakisma, HayvanCakisma, ...).
- Available slots: 15-minute steps inside the intersection of clinic hours and vet windows, excluding conflicts and past times.
- New appointment → Bekliyor. Admin approves/rejects any; Veteriner only own. Approval re-checks conflicts. Rejection stores RedNedeni.
- Tamamlandi: only from Onaylandi, by its vet or Admin, only after Baslangic.
- MuayeneNotu: only for Tamamlandi appointments; created/edited by that appointment's vet; Admin can view/delete; owner can view.
- Owner can edit (re-validated) or delete own appointment only while Bekliyor.
- Revenue/report counts ONLY Onaylandi + Tamamlandi.

## Localization
- Cultures: tr (default), en, ar. Cookie-based switch (TR | EN | AR) in the top bar. All strings via IStringLocalizer/IViewLocalizer + resx
  (SharedResource). DataAnnotations messages localized. Enum display names localized.
- Arabic: <html dir="rtl" lang="ar">, bootstrap.rtl.min.css, font "Cairo"; Latin: font "Montserrat". Use logical spacing classes (ms-/me-).
- Decimal/date binding must work in all 3 cultures (invariant decimal model binder; input type=date/time).
- Database content (service names, blog...) is Turkish only.

## Design (inspired by a local vet clinic site — do NOT copy its name, logo, texts or images)
- CSS variables: --koko-primary #4091CA; --koko-dark #164A9E; --koko-green #8CC63F; --koko-red #FD2D2D; --koko-text #222222; --koko-light #F2F2F2.
- Top bar: email + search icon (left), language switcher (right).
- Logo in a white rounded card centered, overlapping the top of the hero. Red pill button "Acil: <phone>" on the right.
- Rounded pill-shaped blue navbar (white uppercase links) overlaying the hero; last item a green pill "Randevu Al" with paw icon.
- Home sections: hero carousel (2–3 slides, big quoted headline + white rounded CTA), quick appointment widget, "Neden KOKO?",
  services grid (icon cards), our vets (photo cards), testimonials, latest 3 blog posts, CTA banner, footer
  (logo, address, contacts, service links, help links: Blog/SSS/İletişim, social icons, copyright).
- Images: local files under wwwroot/img only (simple SVG illustrations/placeholders you create: logo, paw, cat, dog, vets). No hotlinking.
- Fully responsive. Admin and Veteriner panels: clean Bootstrap sidebar layout using the same colors.

## Public pages
Anasayfa, Hakkimizda, Hizmetlerimiz (+detay), Veteriner Hekimlerimiz (+detay), Galeri, Blog (+detay), SSS,
Iletisim (form saved to DB), Randevu Al (login required).

## Progress tracking (MANDATORY — docs/PROGRESS.md)
docs/PROGRESS.md is the shared memory between sessions and between different AI agents. Any agent must be able to
continue the work by reading AGENTS.md + docs/PROGRESS.md only.

### At the START of every session
1. Read AGENTS.md, then docs/PROGRESS.md fully.
2. Check "Open issues" and "Next steps" — finish unfinished items from previous days BEFORE starting today's task.
3. Do not redo or rewrite completed work unless it is broken; if you change something done earlier, log it under "Changes to earlier work".

### Update it
- After finishing each numbered step (part of the Step workflow), and
- At the end of the session, even if the task is incomplete (mark what is unfinished), and
- Whenever you make a decision not covered by AGENTS.md.

### Rules
- Append; never delete history. Keep entries short and factual.
- Use exact names: files, classes, methods, routes, migrations, test names.
- Never write secrets, real passwords or tokens.
- If AGENTS.md and the code disagree, write it under "Open issues" instead of silently choosing.
- Keep the structure defined in docs/PROGRESS.md.

## Related files
- Full plan (decisions + daily prompts): KOKO_Veteriner_Proje_Plani.md (repository root)
- How to use the plan: AGENT_GUIDE.md (repository root)
- Progress memory: docs/PROGRESS.md
- Explanations to the student are written in simple Arabic (see AGENT_GUIDE.md section 2).
