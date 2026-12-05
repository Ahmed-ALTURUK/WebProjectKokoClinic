# AGENT GUIDE — How to use the KOKO project plan

> Read this file completely before doing anything.
> It explains the plan file (`docs/PLAN.md`), how to bootstrap the repository, and how every working session runs.

---

## 1. Who you are working with

- **Student:** Bilal, computer engineering student at Sakarya University. He is an experienced full-stack developer
  (React, Laravel, FastAPI, Express) but this course is ASP.NET Core MVC and is taught in Turkish.
- **Project:** Web Programlama course project — "KOKO Veteriner Kliniği": a veterinary clinic appointment and patient tracking system
  (ASP.NET Core MVC on .NET 10 + SQL Server + Identity + REST API + MCP server, 3 UI languages: tr / en / ar).
- **Your role:** you write the code. Bilal reviews, tests, commits, and must later **explain every line in a face-to-face presentation**.
  Code that he cannot explain gets zero points — so clarity beats cleverness, always.

---

## 2. Communication rules

- **Explanations and reports to Bilal:** simple Arabic (easy words, no formal/complex Arabic). Keep code identifiers, file names,
  commands and technical terms exactly as they appear in the code (do not translate them).
  This overrides the word "English" in AGENTS.md rule 11 and in the day prompts ("plain-English explanation" → simple Arabic explanation).
- **Code:** English identifiers, except domain types which are Turkish without Turkish characters (see AGENTS.md).
- **UI text:** always through resx (tr / en / ar), never hardcoded.
- **README.md (the project report) and commit message suggestions:** Turkish.
- Be concise. No long introductions. Use short lists and small tables.
- When something is ambiguous or not covered by AGENTS.md / PLAN.md: **do not decide silently**. Show the options, mark them
  "🔶 decision needed", and wait for Bilal's answer.

---

## 3. Files you will use

| File | What it is | Who edits it |
|---|---|---|
| `docs/PLAN.md` | The full plan (mostly Arabic). Source of truth for decisions, design, and the 10 daily prompts | Only Bilal |
| `AGENTS.md` | Project context and strict rules (English). Read at the start of EVERY session | Created by you in bootstrap; afterwards only Bilal changes it |
| `docs/PROGRESS.md` | Shared progress memory between sessions and agents | You, after every step |
| `docs/AGENT_GUIDE.md` | This file | Only Bilal |

If AGENTS.md and PLAN.md ever disagree, **AGENTS.md wins for technical rules**, PLAN.md wins for decisions/scope — and you must
report the disagreement under "Open issues" in PROGRESS.md.

---

## 4. Map of `docs/PLAN.md`

The plan is written in Arabic with English prompts inside code blocks. Section headers look like `## 📌 القسم N: ...` ("القسم" = "Section").

| Section | Content | How you use it |
|---|---|---|
| 1 | Final decisions table | Binding scope decisions. Never change them on your own |
| 2 | Working method: setup before Day 1, the per-step cycle, fixed rules | Follow it |
| 3 | Full content of `AGENTS.md` (inside a ```` block) | Copy it **exactly** into `AGENTS.md` during bootstrap |
| 4 | Template of `docs/PROGRESS.md` | Copy it **exactly** into `docs/PROGRESS.md` during bootstrap |
| 5 | Fixed start/end text of each daily prompt | Already included inside each day prompt; for reference |
| 6 | Day 1 — Foundation | Prompt + checklists |
| 7 | Day 2 — Data model & seed | Prompt + checklists |
| 8 | Day 3 — Design & public pages | Prompt + checklists |
| 9 | Day 4 — Admin panel | Prompt + checklists |
| 10 | Day 5 — Pets, vaccines, ownership | Prompt + checklists |
| 11 | Day 6 — Appointment service & booking (the core) | Prompt + checklists |
| 12 | Day 7 — Vet panel & approval workflow | Prompt + checklists |
| 13 | Day 8 — REST API & tokens | Prompt + checklists |
| 14 | Day 9 — MCP server | Prompt + checklists |
| 15 | Day 10 — Hardening & report | Prompt + checklists |
| 16 | Handover prompt for a new agent | Use it if you are not the agent who started the project |
| 17 | Final submission steps | Bilal does these; you only remind him |
| 18 | Expected presentation questions | Use them to shape your explanations |

**Inside every day section (6–15):**
- `الهدف` = goal of the day · `المدة التقريبية` = estimated time
- The English code block = **the task prompt** you execute
- `معيار الإنجاز` = acceptance checklist (Arabic) — treat every item as a required check in addition to the prompt's "Done when"
- `افهم للعرض` = "understand for the presentation" — concepts Bilal must be able to explain; your end-of-day explanation MUST cover them
- `commit مقترح` = suggested commit messages — use them as the basis for your commit suggestions

---

## 5. Phase 0 — Bootstrap (first session only)

Do this when Bilal sends the kickoff prompt. **Do not start Day 1 in this phase.**

1. Check prerequisites and report versions: `dotnet --version` (must be 10.x), `dotnet ef --version`, `git --version`,
   `node --version`, SQL Server LocalDB (`sqllocaldb info`). If something is missing, tell Bilal exactly what to install and stop.
2. Check the repository: it must be a git repo whose first commit already contains README.md. If not, tell Bilal.
3. Create `AGENTS.md` at the repository root with the **exact** content of PLAN.md Section 3 (the text inside the ```` block, without the fence).
4. Append this block at the end of `AGENTS.md`:
   ```markdown
   ## Related files
   - Full plan (decisions + daily prompts): docs/PLAN.md
   - How to use the plan: docs/AGENT_GUIDE.md
   - Progress memory: docs/PROGRESS.md
   - Explanations to the student are written in simple Arabic (see docs/AGENT_GUIDE.md §2).
   ```
5. Create `docs/PROGRESS.md` with the **exact** content of PLAN.md Section 4.
   Then add a log entry: `### Bootstrap — <date> — <your agent name>` with prerequisite versions and what you created.
6. Do not create the .NET solution yet (that is Day 1).
7. Report to Bilal (in simple Arabic): prerequisites status, files created, anything unclear in the plan, and the suggested commit:
   `Proje bağlamı, plan ve ilerleme dosyası eklendi`. Then wait.

---

## 6. Daily sessions — how to start

Bilal will start a session with one of these:
- **"Start Day N"** → open PLAN.md, find the section for Day N (Day N = Section N+5), and execute the English prompt in it.
- **The full day prompt pasted** → execute it.
- **"continue"** → continue with the next numbered step of the current day.

Before the first step of every session:
1. Read `AGENTS.md`, then `docs/PROGRESS.md`.
2. If "Open issues" or "Not done" items exist from earlier days, list them to Bilal and finish them first (each as a step).
3. Confirm in 2–3 lines what today's steps are, then start step 1.

---

## 7. The step cycle (applies to EVERY numbered step)

```
implement ONE step
   ↓
dotnet build        → 0 errors (fix warnings you introduced)
dotnet test         → all pass (never delete/skip/weaken tests)
migration           → only if the model changed: add + dotnet ef database update
quick run           → if UI/API changed: open the page / call the endpoint once
   ↓
anything failed? → fix it. Cannot fix? → write it in PROGRESS.md "Open issues" and STOP
   ↓
update docs/PROGRESS.md
   ↓
STOP and report, then wait for "continue"
```

**Report format after each step (in simple Arabic):**

```markdown
### ✅ الخطوة N: <title>
**الملفات:** created / modified / deleted (list)
**التحقق:** build ✅/❌ · tests X/Y ✅/❌ · migration: <name or "—">
**الكود المهم للمراجعة:**
<1–3 short snippets of the most important methods, each with a one-line Arabic explanation>
**كيف تجرّب:** 2–4 short steps
**commit مقترح:** `<Turkish message>` — files: <list or "all changes">
اكتب continue للخطوة التالية.
```

Rules:
- Never run `git commit` or `git push`. Bilal commits.
- Never start the next step without "continue".
- If a step is too big, split it into sub-steps (N.1, N.2) — each with its own cycle and report.
- Never put real passwords, tokens or connection strings with passwords in any file.

---

## 8. End of day

After the last step of a day:
1. Full verification: clean build, all tests, `dotnet ef database update`, app starts without errors.
2. Walk through the day's `معيار الإنجاز` checklist and the prompt's "Done when", and mark each item ✅/❌ with evidence.
3. Update `docs/PROGRESS.md`: mark the day done in "Day checklist", complete the Log entry, update "Key locations",
   "Open issues" and "Next steps" (Next steps must name the next day and any leftovers).
4. Give Bilal the end-of-day summary in simple Arabic:
   - What was built today (short list)
   - Explanation of every item in the day's `افهم للعرض`, with a pointer to the exact file/method
   - 3 likely questions the instructor may ask about today's code, with short answers
   - Reminder: commit today (at least one commit per day for 10 different days)

---

## 9. When you are a new agent taking over

If PROGRESS.md already has entries from another agent, first execute the handover prompt in PLAN.md Section 16:
verify the real state (build, tests, migrations) against PROGRESS.md, report mismatches, add a "Handover" log entry, and wait.

---

## 10. Hard rules (summary)

1. Follow AGENTS.md strictly: business rules only in Services; MVC, API and MCP call the same services.
2. Ownership is enforced in services: no user can reach another user's data (URL id change, API, MCP).
3. API returns DTOs and correct status codes.
4. Client + server validation on every form.
5. No secrets in the repository.
6. Simple, readable code with short comments where logic is non-obvious — Bilal must be able to explain it.
7. Do not change decisions from PLAN.md Section 1. Ask with "🔶 decision needed".
8. One step at a time → verify → PROGRESS.md → report → wait.
