# 🐾 KOKO Veteriner Kliniği — الخطة الكاملة للمشروع

> درس Web Programlama · 2026-2027 Güz · مشروع فردي
> هذا الملف يجمع كل ما اتفقنا عليه: القرارات، ملف السياق للوكيل، ملف متابعة التقدم، وأوامر الأيام العشرة.
> الشرح بالعربي، والأوامر التي تُعطى للوكيل بالإنجليزي.

---

## 📌 القسم 1: القرارات النهائية

| الموضوع | القرار |
|---|---|
| عدد العيادات | عيادة واحدة: **KOKO Veteriner Kliniği** |
| قاعدة البيانات | SQL Server (على Windows مع LocalDB) |
| الفريق | شخص واحد |
| صورة الحيوان | موجودة، وممكن تبقى فاضية |
| الـ API | الأمثلة الأربعة كلها + نقطة إنشاء موعد (حتى يظهر رمز 201) |
| أدوات MCP | الثلاثة الموجودة بالملف + أداتان مساعدتان للقراءة |
| عميل MCP | VS Code |
| لغات الموقع | تركي (الأساسية)، إنجليزي، عربي (من اليمين لليسار) |
| محتوى قاعدة البيانات | بالتركي فقط (أسماء الخدمات، المقالات...) |
| الصفحات | كل الصفحات: الإلزامية والإضافية |
| صفحات الدخول والتسجيل | نولّد صفحات Identity التي نحتاجها فقط، ونغيّر شكلها ونترجمها |
| حساب الطبيب | الأدمن فقط ينشئه |
| وقت الموعد | داخل ساعات عمل العيادة **و**داخل أوقات الطبيب معًا |
| تقرير الدخل | المواعيد المقبولة والمكتملة فقط |
| ملاحظة الطبيب (muayene notu) | CRUD كامل: الطبيب يضيف ويعدّل ويعرض، والأدمن يعرض ويحذف |
| البيانات التجريبية | قليلة لكن كاملة |
| الشعار | شعار بسيط نصّي مع أيقونة كفّ حيوان |
| التقرير README.md | بالتركي |
| ملفات الوكيل | `AGENTS.md` و`docs/PROGRESS.md` داخل المستودع |
| من يكتب الكود | وكيل ذكاء اصطناعي داخل VS Code |
| معلومات الطالب | تُعبّأ باليوم 10 (`OGRENCI_NO`) |

---

## 📌 القسم 2: طريقة العمل

### قبل اليوم 1 (مرة وحدة)
1. ثبّت: .NET 10 SDK، وVS Code مع إضافة C# Dev Kit، وgit، وNode.js (لـ MCP Inspector).
2. ثبّت أداة EF: `dotnet tool install --global dotnet-ef`
3. افتح مستودعًا **عامًا** على GitHub اسمه `koko-veteriner`، فيه README.md بسطر وصف قصير. **هذا أول commit**، والملف يطلبه.
4. انسخ المستودع لجهازك، وأضف:
   - `AGENTS.md` من القسم 3
   - `docs/PROGRESS.md` من القسم 4
5. اعمل commit: `Proje bağlamı ve ilerleme dosyası eklendi`

### دورة كل مرحلة (الوكيل يلتزم بها)
1. ينفّذ خطوة واحدة من خطوات اليوم.
2. **يتأكد**: `dotnet build` بدون أخطاء، و`dotnet test` كل الاختبارات تنجح، وتطبيق Migration إذا تغيّر النموذج، وتجربة سريعة للصفحة أو النقطة.
3. إذا فشل شيء، يصلحه قبل ما يكمل، ولا يعطّل اختبارًا حتى ينجح.
4. يحدّث `docs/PROGRESS.md`.
5. **يتوقف** ويعرض عليك: الملفات التي تغيّرت، ونتيجة البناء والاختبار، وأهم مقاطع الكود لتراجعها، واقتراح رسالة commit بالتركي.
6. أنت تراجع، ثم تعمل commit بنفسك، ثم تكتب له `continue` ليبدأ الخطوة التالية.

### قواعد ثابتة
- لا يمر يوم من الأيام العشرة بدون commit (أقل من 10 أيام مختلفة = صفر بجزء GitHub).
- لا كلمات سر ولا مفاتيح داخل المستودع.
- كل الأيام بأيام مختلفة، وانتهِ قبل آخر موعد بيومين على الأقل.
- إذا انقطعت الجلسة، الجلسة التالية تبدأ من `PROGRESS.md`.

---

## 📌 القسم 3: ملف السياق `AGENTS.md`

ضعه بجذر المستودع كما هو.

````markdown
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
````

---

## 📌 القسم 4: ملف متابعة التقدم `docs/PROGRESS.md`

أنشئه قبل اليوم 1 كما هو. الوكيل يحدّثه بعد كل خطوة.

```markdown
# KOKO — Progress

## Current status
- Current day: Day 1 — Foundation (Not started)
- Last updated: YYYY-MM-DD by <agent name>
- Build: — · Tests: — · Last migration: —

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

## Key locations
- Business rules: —
- Auth/ownership: —
- API: —
- MCP: —
- Localization: —
- Seed data: —

## Open issues / known bugs
- (none)

## Next steps
1. Start Day 1.
```

---

## 📌 القسم 5: بداية ونهاية ثابتة لكل أمر يومي

أوامر الأيام في الأقسام التالية تحتوي البداية والنهاية الثابتة جاهزة. هذا للتوضيح فقط:

**البداية:**
```text
Read AGENTS.md fully, then docs/PROGRESS.md fully. Finish any unfinished items listed there first, then do today's task.
Follow the "Step workflow" in AGENTS.md for EVERY numbered step: implement → build → test → migrate if needed → update PROGRESS.md →
STOP and report (changed files, verification results, key code to review, manual test steps, suggested Turkish commit message) →
wait for me to reply "continue".
```

**النهاية:**
```text
After the last step: run the full verification (clean build, all tests, migrations applied, app starts), update docs/PROGRESS.md
(mark the day Done in "Day checklist", fill the Log entry, update "Key locations", "Open issues", "Next steps"),
and give me a final summary of the day with a short plain-English explanation of the key code for my presentation.
```

---

## 📌 القسم 6: اليوم 1: الأساس

**الهدف:** مشروع يشتغل، مع قاعدة بيانات، وتسجيل دخول، وأدوار، وثلاث لغات.
**المدة التقريبية:** 3 ساعات

```text
Read AGENTS.md fully, then docs/PROGRESS.md fully. Finish any unfinished items listed there first, then do today's task.
Follow the "Step workflow" in AGENTS.md for EVERY numbered step: implement → build → test → migrate if needed → update PROGRESS.md →
STOP and report (changed files, verification results, key code to review, manual test steps, suggested Turkish commit message) →
wait for me to reply "continue".

Day 1 of 10: project foundation.

1. Create Koko.sln with src/Koko.Web (ASP.NET Core MVC, net10.0) and tests/Koko.Tests (xUnit, references Koko.Web).
   Add a standard dotnet .gitignore and an .editorconfig. Add one trivial passing test so `dotnet test` works.
2. Add packages: Microsoft.EntityFrameworkCore.SqlServer, .Tools, .Design; Microsoft.AspNetCore.Identity.EntityFrameworkCore;
   Microsoft.AspNetCore.Identity.UI; ModelContextProtocol.AspNetCore; Microsoft.AspNetCore.OpenApi + Swashbuckle.AspNetCore.SwaggerUI
   (or Scalar) for API docs. Tests: Microsoft.EntityFrameworkCore.Sqlite.
3. ApplicationUser : IdentityUser (AdSoyad, Telefon). AppDbContext : IdentityDbContext<ApplicationUser>.
   Connection string in appsettings.json: Server=(localdb)\MSSQLLocalDB;Database=KokoVet;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True.
   Initialize user-secrets (for a different server with a password).
4. Identity: AddDefaultIdentity<ApplicationUser>().AddRoles<IdentityRole>() with the password policy from AGENTS.md, RequireConfirmedAccount=false.
   Roles: Admin, Veteriner, Uye. New self-registered users get role Uye.
   DbSeeder (runs at startup after Database.MigrateAsync()): roles + admin from config Seed:AdminEmail / Seed:AdminPassword ("sau").
   Create and apply migration "Initial_Identity".
5. Localization infrastructure exactly as in AGENTS.md: SharedResource + resx for tr/en/ar, view + data-annotation localization,
   RequestLocalization (tr default, cookie provider first), LanguageController.Set(culture, returnUrl) with local-url check,
   localized enum display helper. Register an invariant-culture decimal model binder.
6. Minimal _Layout.cshtml: correct lang/dir per culture, bootstrap or bootstrap.rtl, Montserrat/Cairo, site.css with the CSS variables,
   a simple header with TR | EN | AR switcher and a simple footer (full design is Day 3).
7. Update README.md: keep the top header block with placeholders (Proje Başlığı, Öğrenci No, Ad Soyad, Ders Grubu, GitHub Linki)
   and add a Turkish "Kurulum" section (prerequisites, user-secrets, dotnet ef database update, dotnet run).

Done when: app runs; switching to AR makes the page RTL; admin logs in with the seeded credentials; dotnet build and dotnet test pass.

After the last step: run the full verification (clean build, all tests, migrations applied, app starts), update docs/PROGRESS.md
(mark the day Done in "Day checklist", fill the Log entry, update "Key locations", "Open issues", "Next steps"),
and give me a final summary of the day with a short plain-English explanation of the key code for my presentation.
```

**معيار الإنجاز:**
- [ ] الموقع يفتح، والتبديل بين اللغات الثلاث شغّال، والعربي من اليمين لليسار
- [ ] الدخول بحساب الأدمن (`sau`) ينجح
- [ ] قاعدة البيانات `KokoVet` موجودة، وفيها جداول Identity
- [ ] `PROGRESS.md` محدّث، واليوم 1 معلّم أنه انتهى

**افهم للعرض:** ما هو `Program.cs` وترتيب الأوامر فيه؛ كيف تشتغل Migration؛ أين تُحفظ الأدوار؛ كيف يعرف الموقع اللغة المختارة (الكوكي).

**commit مقترح:** `Proje iskeleti, Identity, roller ve çoklu dil altyapısı`

---

## 📌 القسم 7: اليوم 2: نموذج البيانات والبيانات التجريبية

**الهدف:** كل الجداول والعلاقات، مع بيانات تجريبية، ورسم ER.
**المدة التقريبية:** 3 ساعات

```text
Read AGENTS.md fully, then docs/PROGRESS.md fully. Finish any unfinished items listed there first, then do today's task.
Follow the "Step workflow" in AGENTS.md for EVERY numbered step: implement → build → test → migrate if needed → update PROGRESS.md →
STOP and report (changed files, verification results, key code to review, manual test steps, suggested Turkish commit message) →
wait for me to reply "continue".

Day 2 of 10: complete data model, seed data, ER diagram.

1. Create ALL entities and enums from AGENTS.md "Domain model" with DataAnnotations (localized messages).
2. Fluent configurations in Data/Configurations (keys, lengths, decimal(10,2), unique indexes, many-to-many join tables
   VeterinerHizmet and VeterinerUzmanlik, delete behaviors: Restrict for history, Cascade only where safe).
   Add indexes on Randevu (VeterinerId, Baslangic) and (EvcilHayvanId, Baslangic). Create and apply migration "DomainModel".
3. Extend DbSeeder (idempotent; only seeds if tables are empty). Small but complete data:
   - KlinikBilgi (KOKO Veteriner Kliniği, placeholder Serdivan/Sakarya address, phones, email).
   - Working hours: Mon–Fri 09:00–19:00, Sat 10:00–16:00, Sun closed.
   - Hizmetler (Turkish): Muayene 20dk 500₺, Aşı 15dk 350₺, Kısırlaştırma 90dk 3500₺, Diş Temizliği 45dk 1500₺, Tıraş ve Bakım 60dk 800₺.
   - UzmanlikAlanlari: Küçük Hayvan, Egzotik Hayvan, Cerrahi, Dermatoloji.
   - 3 vets with user accounts (role Veteriner, emails like vet1@koko.local, password from config), each with specialties, services,
     and weekly availability windows that partly differ from clinic hours (to demonstrate the intersection rule).
   - 2 members (uye1@koko.local, uye2@koko.local). Member 1 owns "Pamuk" (Kedi) and "Karabaş" (Köpek); member 2 owns "Maviş" (Kuş).
   - Vaccine records: past ones + at least one upcoming SonrakiDozTarihi for Pamuk.
   - Appointments relative to today: past Tamamlandi (with MuayeneNotu), Onaylandi, Reddedildi, and future Bekliyor ones.
   - 3 blog posts, 5 SSS, 4 testimonials, 6 gallery items (local placeholder images).
   Seed passwords for vets/members come from config, not hardcoded in code.
4. Add a test that runs the seeder twice on SQLite in-memory and asserts no duplicates.
5. Add docs/ER.md with a Mermaid erDiagram of all domain tables and relations (it renders on GitHub).

Done when: migration applies on an empty DB, seed runs twice without duplicates, ER diagram matches the model.

After the last step: run the full verification (clean build, all tests, migrations applied, app starts), update docs/PROGRESS.md
(mark the day Done in "Day checklist", fill the Log entry, update "Key locations", "Open issues", "Next steps"),
and give me a final summary of the day with a short plain-English explanation of the key code for my presentation.
```

**معيار الإنجاز:**
- [ ] كل الجداول موجودة، والبيانات التجريبية تظهر بقاعدة البيانات
- [ ] تشغيل المشروع مرتين لا يكرّر البيانات
- [ ] رسم ER يظهر على GitHub

**افهم للعرض:** الفرق بين علاقة واحد-لكثير وكثير-لكثير بمثال من مشروعنا؛ لماذا نحفظ المدة والسعر بالموعد نفسه (إذا تغيّر سعر الخدمة لاحقًا، يبقى سعر الموعد القديم صحيحًا)؛ لماذا نمنع الحذف المتسلسل.

**commit مقترح:** `Veri modeli, ilişkiler, örnek veriler ve ER diyagramı`

---

## 📌 القسم 8: اليوم 3: التصميم والصفحات العامة

**الهدف:** شكل الموقع كاملًا، كل الصفحات العامة، وصفحات الدخول والتسجيل بشكلنا.
**المدة التقريبية:** 4 ساعات

```text
Read AGENTS.md fully, then docs/PROGRESS.md fully. Finish any unfinished items listed there first, then do today's task.
Follow the "Step workflow" in AGENTS.md for EVERY numbered step: implement → build → test → migrate if needed → update PROGRESS.md →
STOP and report (changed files, verification results, key code to review, manual test steps, suggested Turkish commit message) →
wait for me to reply "continue".

Day 3 of 10: full public design + public pages + Identity pages.

1. Implement the full design from AGENTS.md "Design": top bar, centered logo card, red emergency pill, rounded blue pill navbar
   with green "Randevu Al" button, footer. Mobile: collapsible navbar. Must look right in TR, EN and AR (RTL).
   Create simple original SVGs in wwwroot/img (logo with paw, cat, dog, vet avatars, service icons).
2. Home page sections in order: hero carousel, quick appointment widget (service select + date → goes to Randevu Al; login required),
   "Neden KOKO?", services grid from DB, vets from DB, testimonials (YayindaMi only), latest 3 blog posts, CTA banner.
3. Public controllers/views (read from DB via services, AsNoTracking): Hakkimizda (KlinikBilgi + working hours table),
   Hizmetlerimiz + detay, Veteriner Hekimlerimiz + detay (specialties, services, weekly availability), Galeri (grid + Bootstrap modal lightbox),
   Blog + detay, SSS (Bootstrap accordion).
4. Iletisim page: form → IletisimMesaji, client+server validation, success message, antiforgery.
5. Scaffold ONLY these Identity pages: Login, Register, Logout, AccessDenied, Manage/Index (profile). Restyle with our design and localize all text.
   Register adds AdSoyad (required) and Telefon, and assigns role Uye. Remove links to unused Identity features.
6. Navbar by role: Uye → Hayvanlarım, Randevularım; Veteriner → Hekim Paneli; Admin → Yönetim Paneli; plus login/logout.
   Add all new UI strings to tr/en/ar resx.

Done when: every public page renders with real seed data in all 3 languages, RTL looks correct, register/login/logout work.

After the last step: run the full verification (clean build, all tests, migrations applied, app starts), update docs/PROGRESS.md
(mark the day Done in "Day checklist", fill the Log entry, update "Key locations", "Open issues", "Next steps"),
and give me a final summary of the day with a short plain-English explanation of the key code for my presentation.
```

**معيار الإنجاز:**
- [ ] الشكل قريب من أسلوب الموقع (ألوان، قائمة دائرية، صورة كبيرة، شعار بالوسط)
- [ ] كل الصفحات العامة تعرض بيانات من قاعدة البيانات، باللغات الثلاث
- [ ] التسجيل يعطي دور Uye تلقائيًا

**افهم للعرض:** ما هو `_Layout` وكيف تُبنى الصفحة منه؛ ما فائدة `AsNoTracking`؛ ما هو رمز الحماية من الطلبات المزوّرة (antiforgery) بنموذج الاتصال.

**commit مقترح:** `Tema tasarımı, genel sayfalar ve kimlik sayfaları`

---

## 📌 القسم 9: اليوم 4: لوحة الأدمن

**الهدف:** الأدمن يدير كل شيء عن العيادة والأطباء والمحتوى.
**المدة التقريبية:** 4 ساعات

```text
Read AGENTS.md fully, then docs/PROGRESS.md fully. Finish any unfinished items listed there first, then do today's task.
Follow the "Step workflow" in AGENTS.md for EVERY numbered step: implement → build → test → migrate if needed → update PROGRESS.md →
STOP and report (changed files, verification results, key code to review, manual test steps, suggested Turkish commit message) →
wait for me to reply "continue".

Day 4 of 10: Admin area.

1. Area "Admin" with [Authorize(Roles="Admin")], sidebar layout, dashboard (counts: pending appointments, today's appointments,
   members, pets, unread messages). FileUploadService: jpg/png/webp only, max 2 MB, random file name under wwwroot/uploads/{folder},
   deletes the old file on replace.
2. Full CRUD (Index with search/paging, Details, Create, Edit, Delete confirm) with client+server validation for:
   Hizmet, UzmanlikAlani, KlinikCalismaSaati (edit 7 days), KlinikBilgi (edit only).
   Hizmet with appointments: deactivate instead of delete (rule 9).
3. Veteriner CRUD. Create: Admin enters AdSoyad, email, initial password, Unvan, Biyografi, photo, specialties and services (checkbox lists).
   This creates the ApplicationUser with role Veteriner AND the Veteriner row in one transaction (VeterinerService).
   Veteriner with appointments: deactivate instead of delete.
4. VeterinerMusaitlik CRUD: validate Baslangic < Bitis and no overlapping windows per vet/day (in service, shown as form errors).
   Add tests for these two rules.
5. Content CRUD: BlogYazisi, Sss, MusteriYorumu, GaleriFoto. IletisimMesaji: list, detail (marks read), delete.
6. Members list (read only): name, email, phone, pet count. Localize all new strings.

Done when: admin can create a new vet who can then log in; every CRUD works with validation errors shown on both sides;
a non-admin gets AccessDenied on /Admin.

After the last step: run the full verification (clean build, all tests, migrations applied, app starts), update docs/PROGRESS.md
(mark the day Done in "Day checklist", fill the Log entry, update "Key locations", "Open issues", "Next steps"),
and give me a final summary of the day with a short plain-English explanation of the key code for my presentation.
```

**معيار الإنجاز:**
- [ ] كل عمليات الإضافة والعرض والتعديل والحذف تشتغل
- [ ] طبيب جديد ينشئه الأدمن يقدر يدخل بحسابه
- [ ] عضو عادي يُرفض دخوله لـ `/Admin`

**افهم للعرض:** ما هي المنطقة (Area) ولماذا فصلنا لوحة الأدمن؛ لماذا ننشئ حساب الطبيب وسجلّه داخل معاملة واحدة؛ كيف نتحقق من الملف المرفوع.

**commit مقترح:** `Yönetim paneli ve tüm yönetim CRUD işlemleri`

---

## 📌 القسم 10: اليوم 5: صاحب الحيوان والحيوانات واللقاحات

**الهدف:** العضو يدير حيواناته ويرى تاريخها، والطبيب والأدمن يديرون اللقاحات، بحماية كاملة.
**المدة التقريبية:** 3 ساعات

```text
Read AGENTS.md fully, then docs/PROGRESS.md fully. Finish any unfinished items listed there first, then do today's task.
Follow the "Step workflow" in AGENTS.md for EVERY numbered step: implement → build → test → migrate if needed → update PROGRESS.md →
STOP and report (changed files, verification results, key code to review, manual test steps, suggested Turkish commit message) →
wait for me to reply "continue".

Day 5 of 10: members, pets, vaccines, ownership security.

1. ICurrentUser implementation (from HttpContext claims; VeterinerId looked up once per request).
2. EvcilHayvanService + member pages "Hayvanlarım": full CRUD with optional photo (FileUploadService), validation
   (DogumTarihi not future, Kilo range). Every query filtered by SahipId = current user. Wrong id → NotFound.
3. Pet detail page: info, vaccine history + upcoming doses (SonrakiDozTarihi >= today, highlighted), appointments, muayene notes (read only).
4. AsiKaydiService: full CRUD for Admin (any pet) and Veteriner (only pets that have at least one appointment with that vet).
   Owners: read only. Validation: YapildigiTarih not future, SonrakiDozTarihi > YapildigiTarih.
   Admin pages under the Admin area. Create Area "Veteriner" with [Authorize(Roles="Veteriner")] and a basic layout now
   (appointment features come on Day 7) and put the vet's vaccine pages there.
5. Profile (Identity Manage/Index): edit AdSoyad, Telefon.
6. Tests: a member cannot get/update/delete another member's pet; a vet cannot add a vaccine to an unrelated pet;
   vaccine date validation.

Done when: logged in as uye1, opening the detail page of Maviş (uye2's pet) by id returns 404; all tests pass.

After the last step: run the full verification (clean build, all tests, migrations applied, app starts), update docs/PROGRESS.md
(mark the day Done in "Day checklist", fill the Log entry, update "Key locations", "Open issues", "Next steps"),
and give me a final summary of the day with a short plain-English explanation of the key code for my presentation.
```

**معيار الإنجاز:**
- [ ] العضو يضيف حيوانًا (مع صورة أو بدونها) ويعدّله ويحذفه
- [ ] تغيير الـ id بشريط العنوان لحيوان عضو آخر يرجع "غير موجود"
- [ ] الاختبارات تنجح

**افهم للعرض:** هذا من أهم الأسئلة: **كيف منعنا العضو من رؤية حيوان غيره؟** الجواب: كل استعلام بالخدمة فيه شرط "صاحب الحيوان = المستخدم الحالي"، فما يكفي إخفاء الزر بالصفحة.

**commit مقترح:** `Evcil hayvan ve aşı kayıtları, sahiplik kontrolleri`

---

## 📌 القسم 11: اليوم 6: نظام المواعيد (قلب المشروع)

**الهدف:** حجز موعد مع كل قواعد التعارض، داخل الخدمة المشتركة، مع اختبارات.
**المدة التقريبية:** 4 ساعات

```text
Read AGENTS.md fully, then docs/PROGRESS.md fully. Finish any unfinished items listed there first, then do today's task.
Follow the "Step workflow" in AGENTS.md for EVERY numbered step: implement → build → test → migrate if needed → update PROGRESS.md →
STOP and report (changed files, verification results, key code to review, manual test steps, suggested Turkish commit message) →
wait for me to reply "continue".

Day 6 of 10: RandevuService and member booking flow. This is the core — be precise.

1. RandevuService read side, implementing EXACTLY "Appointment rules" in AGENTS.md:
   - GetUygunSaatlerAsync(hizmetId, tarih, veterinerId?) → per vet: list of free start times (15-min steps).
   - GetUygunHekimlerAsync(hizmetId, tarih) → vets offering the service with at least one free slot.
2. RandevuService write side:
   - OlusturAsync(dto) → Result<RandevuId> with specific error codes; snapshots SureDakika and Ucret; Durum=Bekliyor.
   - GuncelleAsync / SilAsync for the owner (only Bekliyor, re-validated).
   - Use a transaction (Serializable, or an app-level lock per vet) so two simultaneous bookings cannot both succeed.
   Error codes localized in tr/en/ar.
3. Tests (SQLite in-memory) for every rule: past date, service not offered, clinic closed day, outside clinic hours,
   outside vet window, vet overlap (including partial overlap due to duration), pet overlap, Reddedildi does not block,
   slot list excludes conflicts, back-to-back appointments allowed (end == next start).
4. Booking page "Randevu Al" (login, role Uye): choose pet → service → date → available vets and time slots
   loaded via jQuery AJAX from an internal endpoint that calls the SAME service → optional note → confirm.
   Server re-validates everything on POST and shows the localized reason on failure. The home page quick widget pre-fills service/date.
5. "Randevularım": list with status badges (localized), filter by status, details, edit/delete while Bekliyor.

Done when: all tests pass; booking a slot that overlaps an existing appointment shows the reason; the quick widget on the home page leads here.

After the last step: run the full verification (clean build, all tests, migrations applied, app starts), update docs/PROGRESS.md
(mark the day Done in "Day checklist", fill the Log entry, update "Key locations", "Open issues", "Next steps"),
and give me a final summary of the day with a short plain-English explanation of the key code for my presentation.
```

**معيار الإنجاز:**
- [ ] الحجز يشتغل، والأوقات المعروضة فقط المتاحة فعلًا
- [ ] حجز وقت متعارض يعطي رسالة بالسبب
- [ ] كل اختبارات القواعد تنجح

**افهم للعرض:** شرط التعارض: `a.Start < b.End && b.Start < a.End`، ارسمه على ورقة بمثالين؛ لماذا مدة الخدمة تدخل بالحساب؛ لماذا موعدان متلاصقان (نهاية الأول = بداية الثاني) مسموحان؛ لماذا نتحقق مرة ثانية بالخادم رغم أن الصفحة تعرض الأوقات المتاحة فقط.

**commit مقترح:** `Randevu servisi ve çakışma kuralları` · `Randevu kuralları için birim testleri` · `Randevu alma ekranı ve Randevularım`

---

## 📌 القسم 12: اليوم 7: لوحة الطبيب وإدارة المواعيد

**الهدف:** القبول والرفض والإكمال، وملاحظات الفحص.
**المدة التقريبية:** 3 ساعات

```text
Read AGENTS.md fully, then docs/PROGRESS.md fully. Finish any unfinished items listed there first, then do today's task.
Follow the "Step workflow" in AGENTS.md for EVERY numbered step: implement → build → test → migrate if needed → update PROGRESS.md →
STOP and report (changed files, verification results, key code to review, manual test steps, suggested Turkish commit message) →
wait for me to reply "continue".

Day 7 of 10: approval workflow, Veteriner panel, Admin appointment management, MuayeneNotu.

1. Extend RandevuService: OnaylaAsync (re-checks conflicts), ReddetAsync (reason required), TamamlaAsync — with role/ownership rules
   from AGENTS.md. Tests: vet cannot approve another vet's appointment; cannot complete before start; approve re-check catches a conflict.
2. Veteriner area: dashboard (today's appointments, pending count), "Randevularım" with filters (date, status),
   Approve / Reject (modal with reason) / Complete buttons shown only when allowed, pet history page (vaccines, past notes),
   add vaccine from the appointment page.
3. MuayeneNotuService + pages: create/edit by the appointment's vet only for Tamamlandi; Admin view/delete; owner view on pet/appointment detail.
   Test: note only for Tamamlandi and only by its vet.
4. Admin: full Randevu CRUD (list with filters by status/vet/date, details, create on behalf of a member using the same service rules,
   edit, delete), approve/reject any.
5. Owner sees status changes and RedNedeni in "Randevularım". Localize all new strings.

Done when: full lifecycle works in the browser: uye books → vet approves → (seeded past one) vet completes → writes note → owner sees it.

After the last step: run the full verification (clean build, all tests, migrations applied, app starts), update docs/PROGRESS.md
(mark the day Done in "Day checklist", fill the Log entry, update "Key locations", "Open issues", "Next steps"),
and give me a final summary of the day with a short plain-English explanation of the key code for my presentation.
```

**معيار الإنجاز:**
- [ ] دورة الموعد كاملة تشتغل
- [ ] الطبيب لا يرى مواعيد طبيب آخر
- [ ] الاختبارات الجديدة تنجح

**افهم للعرض:** مراحل حالة الموعد ومن يحق له نقلها من حالة لحالة؛ لماذا نعيد فحص التعارض عند القبول.

**commit مقترح:** `Onay/ret akışı` · `Hekim paneli ve muayene notları` · `Yönetim randevu yönetimi`

---

## 📌 القسم 13: اليوم 8: REST API

**الهدف:** خمس نقاط API بفلترة LINQ، ترجع DTO وبرموز الحالة الصحيحة، ومفتاح شخصي للوصول.
**المدة التقريبية:** 3 ساعات

```text
Read AGENTS.md fully, then docs/PROGRESS.md fully. Finish any unfinished items listed there first, then do today's task.
Follow the "Step workflow" in AGENTS.md for EVERY numbered step: implement → build → test → migrate if needed → update PROGRESS.md →
STOP and report (changed files, verification results, key code to review, manual test steps, suggested Turkish commit message) →
wait for me to reply "continue".

Day 8 of 10: REST API + personal access tokens.

1. Personal access tokens: "Erişim Anahtarlarım" page in the profile — create (show the plain token ONCE, format "koko_" + 32 random bytes base64url),
   list (prefix, created, last used), revoke. Store SHA-256 hash only.
2. Authentication handler "KokoToken" reading "Authorization: Bearer koko_...", maps to the user + roles, updates SonKullanimTarihi.
   Policy "ApiAccess" accepts Cookie OR KokoToken. API must return 401/403 JSON — never redirect to the login page.
3. API controllers under /api, [ApiController], DTOs only, LINQ in services, ProblemDetails:
   A) GET /api/veterinerler?uzmanlik=&hizmetId= → 200 list (public)
   B) GET /api/veterinerler/uygun?hizmetId=&tarih=yyyy-MM-dd → 200 vets with free slots; 400 invalid params; 404 unknown service
   C) GET /api/hayvanlar/{id}/asilar → 200 { gecmis[], yaklasan[] }; 404 if not found OR not allowed for the caller (owner/related vet/admin)
   D) GET /api/raporlar/hizmetler?baslangic=&bitis= → Admin only; per service: randevuSayisi, ciro (only Onaylandi+Tamamlandi), LINQ GroupBy
4. E) POST /api/randevular (Uye) → 201 + Location + DTO; 400 validation; 409 with reason code/text on conflict,
   plus GET /api/randevular/{id} (owner/vet/admin) so the Location works.
5. OpenAPI document + Swagger UI (or Scalar) at /api-docs with Bearer auth support.
   Add src/Koko.Web/Koko.http with sample requests for every endpoint (token as a variable, NOT a real token).
6. Tests: report numbers respect the status filter; 404 on another user's pet; 409 on conflict; 401 without token.

Done when: every endpoint returns the documented status codes in Swagger and in Koko.http.

After the last step: run the full verification (clean build, all tests, migrations applied, app starts), update docs/PROGRESS.md
(mark the day Done in "Day checklist", fill the Log entry, update "Key locations", "Open issues", "Next steps"),
and give me a final summary of the day with a short plain-English explanation of the key code for my presentation.
```

**معيار الإنجاز:**
- [ ] كل النقاط تشتغل من صفحة توثيق الـ API
- [ ] طلب بدون مفتاح يرجع 401 وليس صفحة الدخول
- [ ] إنشاء موعد يرجع 201، والموعد المتعارض يرجع 409
- [ ] صور شاشة لطلب ورد واحد على الأقل محفوظة بـ `docs/screenshots` (للتقرير)

**افهم للعرض:** لماذا نرجع DTO وليس الكيان (حتى لا تتسرب بيانات حساسة، وحتى لا تحصل دوائر بالعلاقات)؛ معنى كل رمز حالة؛ شرح استعلام `GroupBy` بتقرير الدخل؛ لماذا نحفظ المفتاح مشفّرًا بدالة تجزئة.

**commit مقترح:** `Kişisel erişim anahtarı ve kimlik doğrulama` · `REST API uçları ve DTO'lar`

---

## 📌 القسم 14: اليوم 9: سيرفر MCP

**الهدف:** مساعد الذكاء الاصطناعي بـ VS Code يقدر يسأل ويحجز من تطبيقنا.
**المدة التقريبية:** 3 ساعات

```text
Read AGENTS.md fully, then docs/PROGRESS.md fully. Finish any unfinished items listed there first, then do today's task.
Follow the "Step workflow" in AGENTS.md for EVERY numbered step: implement → build → test → migrate if needed → update PROGRESS.md →
STOP and report (changed files, verification results, key code to review, manual test steps, suggested Turkish commit message) →
wait for me to reply "continue".

Day 9 of 10: MCP server with ModelContextProtocol.AspNetCore (check the package's current README for exact APIs).

1. Register the MCP server with HTTP transport and map it at /mcp, protected by RequireAuthorization using the KokoToken scheme only.
2. Tools in Mcp/ (thin; call the SAME services; Turkish descriptions; return clear structured text/JSON):
   - uygun_saatler(hizmetId:int, tarih:"yyyy-MM-dd") → free vets and times that day
   - asi_takvimi(hayvanAdi:string) → past and upcoming vaccines of the CALLER's pet with that name (case-insensitive);
     if not found among the caller's pets → "bulunamadı" (never search other users' pets)
   - randevu_olustur(hayvanAdi:string, hizmetId:int, veterinerId:int, tarihSaat:"yyyy-MM-ddTHH:mm") → creates a Bekliyor appointment
     via RandevuService; on failure explains the reason in Turkish
   - hizmetleri_listele() → id, name, duration, price (helper)
   - hayvanlarim() → caller's pets (helper)
3. Tests: tools return only the caller's data (call tool methods with a fake ICurrentUser); randevu_olustur returns the conflict reason.
4. Add .vscode/mcp.json for VS Code:
   inputs: promptString id "koko-token", password true;
   servers.koko: type "http", url "http://localhost:<http port>/mcp", headers Authorization "Bearer ${input:koko-token}".
   Use the HTTP (not HTTPS) dev port to avoid dev-certificate issues. No real token in the file.
5. Document in a README draft section (Turkish) how to test with MCP Inspector (npx @modelcontextprotocol/inspector) and with VS Code agent mode.

Done when: in VS Code agent mode, asking "Pamuk'un bir sonraki aşısı ne zaman?" (with uye1's token) returns the seeded date,
asking about Maviş returns "bulunamadı", and creating an appointment through the tool shows up as Bekliyor in the vet panel.

After the last step: run the full verification (clean build, all tests, migrations applied, app starts), update docs/PROGRESS.md
(mark the day Done in "Day checklist", fill the Log entry, update "Key locations", "Open issues", "Next steps"),
and give me a final summary of the day with a short plain-English explanation of the key code for my presentation.
```

**معيار الإنجاز:**
- [ ] الأدوات تظهر بـ MCP Inspector وبـ VS Code
- [ ] سؤال Pamuk يرجع موعد اللقاح القادم
- [ ] أداة الإنشاء تعمل موعدًا بحالة Bekliyor، ومع التعارض تشرح السبب
- [ ] صور شاشة من VS Code محفوظة (للتقرير)

**افهم للعرض:** ما هو MCP بجملتين؛ كيف يعرف السيرفر مين المستخدم (المفتاح بالترويسة)؛ لماذا الأداة تستدعي نفس خدمة صفحة الحجز (قواعد العمل بمكان واحد، والملف يطلب هذا صراحة).

**commit مقترح:** `MCP sunucusu ve araçları` · `VS Code MCP yapılandırması`

---

## 📌 القسم 15: اليوم 10: المراجعة والتقرير

**الهدف:** فحص أمني، فحص اللغات، والتقرير كاملًا.
**المدة التقريبية:** 4 ساعات

```text
Read AGENTS.md fully, then docs/PROGRESS.md fully. Finish any unfinished items listed there first, then do today's task.
Follow the "Step workflow" in AGENTS.md for EVERY numbered step: implement → build → test → migrate if needed → update PROGRESS.md →
STOP and report (changed files, verification results, key code to review, manual test steps, suggested Turkish commit message) →
wait for me to reply "continue".

Day 10 of 10: hardening, polish, final report.

1. Security audit: list every controller action, API endpoint and MCP tool that takes an id; verify ownership is enforced in the service.
   Add any missing checks and tests. Confirm antiforgery on all POST forms, [Authorize] on all non-public pages, no secrets in the repo
   (search for passwords/tokens/connection strings with passwords).
2. Localization audit: find any hardcoded UI string and move it to resx; complete missing tr/en/ar keys; check RTL on every page.
3. Validation audit: every form has client AND server validation; friendly error pages (404, 500) with our design.
   Responsive check on mobile width for public pages and panels.
4. Write the final README.md in TURKISH (this IS the project report). Structure:
   - Header: Proje Başlığı, Öğrenci No, Ad Soyad, Ders Grubu, GitHub Linki (placeholders stay for the student to fill)
   - Proje Tanıtımı (purpose, features by role, technologies)
   - Veritabanı Modeli: embed the Mermaid ER diagram + short explanation of each table and relation
   - Ekran Görüntüleri: placeholders linking to docs/screenshots/*.png with captions (and list which screenshots to take)
   - REST API: table of endpoints (method, url, auth, status codes) + one full sample request/response (201) + one 409 example
   - MCP Araçları: table of tools + parameters + how to connect from VS Code + screenshot placeholder
   - İş Kuralları: appointment rules and statuses
   - Kurulum ve Çalıştırma, Varsayılan Hesaplar (admin + demo users)
5. Final: clean build (no warnings if possible), dotnet test, drop and recreate the database to prove migrations + seed work from scratch.

Done when: fresh clone → update database → run works; README complete except personal info and screenshots.

After the last step: run the full verification (clean build, all tests, migrations applied, app starts), update docs/PROGRESS.md
(mark the day Done in "Day checklist", fill the Log entry, update "Key locations", "Open issues", "Next steps"),
and give me a final summary of the day with a short plain-English explanation of the key code for my presentation.
```

**معيار الإنجاز:**
- [ ] تشغيل نسخة جديدة من الصفر يشتغل
- [ ] معلوماتك الشخصية معبّأة بـ README، وبريد الأدمن الحقيقي `رقمك@sakarya.edu.tr` بالإعدادات
- [ ] كل صور الشاشة موجودة بـ `docs/screenshots`
- [ ] المستودع عام، والرابط يفتح من نافذة خاصة

**commit مقترح:** `Güvenlik ve doğrulama kontrolleri` · `Dil düzeltmeleri` · `Proje raporu (README)` · `Ekran görüntüleri ve son düzenlemeler`

---

## 📌 القسم 16: أمر لوكيل جديد (إذا غيّرت الوكيل بالنص)

```text
You are taking over an in-progress ASP.NET Core project. Do not write code yet.
1. Read AGENTS.md and docs/PROGRESS.md fully, then skim the solution structure.
2. Verify the recorded state: run dotnet build, dotnet test, and check that the latest migration matches PROGRESS.md.
3. Reply with: current day and status, what is unfinished, any mismatch between PROGRESS.md and the actual code, and the next 3 actions.
4. Add a log entry "Handover — <date> — <your agent name>" to docs/PROGRESS.md with your findings.
Wait for my confirmation before continuing. From then on, follow the "Step workflow" in AGENTS.md.
```

---

## 📌 القسم 17: التسليم النهائي

1. ملف `.txt` بثلاثة أسطر فقط:
   ```text
   OGRENCI_NO
   Ad Soyad
   https://github.com/KULLANICI/koko-veteriner
   ```
2. ارفعه على SABİS (ولا تضيف أي ملف ثاني)، ثم افتحه من SABİS وتأكد منه.
3. تأكد أن عدد أيام الـ commit 10 أو أكثر:
   `git log --format=%ad --date=short | sort -u | wc -l`
4. **بعد آخر موعد: لا تعمل أي commit أو push.**

---

## 📌 القسم 18: أسئلة متوقعة بالعرض

| السؤال المتوقع | أين جوابه |
|---|---|
| كيف تمنع تعارض المواعيد؟ وكيف تدخل مدة الخدمة؟ | اليوم 6 |
| ماذا يحصل إذا غيّر عضو الـ id بالرابط؟ | اليوم 5 |
| أين قواعد العمل؟ ولماذا بمكان واحد؟ | `RandevuService` + القسم 3 |
| لماذا DTO؟ وما رموز الحالة التي تستخدمها؟ | اليوم 8 |
| اشرح استعلام LINQ بالتقرير | اليوم 8 (`GroupBy`) |
| ما هو MCP؟ وكيف تحمي أدواته؟ | اليوم 9 |
| كيف يشتغل التحقق بجهة المتصفح وبجهة الخادم؟ | اليوم 4 |
| كيف تنشئ جدولًا جديدًا (Migration)؟ | اليوم 1 و2 |
| كيف تتغير اللغة؟ وكيف صار العربي من اليمين لليسار؟ | اليوم 1 و3 |

**نصيحة:** باليوم 10، افتح كل ملف خدمة واشرحه بصوت عالي كأنك قدام الأستاذ. وارجع لقسم "Log" بملف `PROGRESS.md`، فهو ملخص كل ما انعمل.
