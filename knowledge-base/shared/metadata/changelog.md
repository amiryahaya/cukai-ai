# Shared Knowledge Base Changelog

> Path: `knowledge-base/shared/`

## 2026-03-02 — Initial Budget 2026 Collection

### Phase 1: Budget 2026 Third-Party Analysis

**3 files created** in `budget/` from Big 4 firms:

| Source | Output |
|--------|--------|
| KPMG Budget 2026 Highlights | `budget/kpmg-budget-2026.md` |
| Deloitte Budget 2026 Analysis | `budget/deloitte-budget-2026.md` |
| EY Budget 2026 Analysis | `budget/ey-budget-2026.md` |

---

## 2026-03-02 — ITA 1967 Synthesized Reference & LHDN General Content

### Phase 2: ITA 1967 Synthesized Reference

**8 files created** in `ita-1967/` — synthesized from 11 Public Rulings, Nota Penerangan BE 2024, Explanatory Notes B 2024, and other primary LHDN sources across the personal-tax and business-tax domains:

| File | ITA Sections Covered | Primary Source Files |
|------|---------------------|---------------------|
| `ita-1967-overview-structure.md` | Full Act structure | All PR files (cross-reference map) |
| `sections-4-5-6-income-sources-and-charge.md` | 4, 4A, 5, 6, 6A | PR 5/2022, PR 3/2023, PR 12/2018, Nota Penerangan Part 1 |
| `section-7-residence-status.md` | 7(1)(a)-(d), 7(2) | PR 11/2017, residence-status.md |
| `sections-13-22-33-34-39-income-and-deductions.md` | 13, 22-24, 33, 34, 39 | PR 5/2019, PR 5/2022, allowable expenses, business income guide |
| `sections-44-46-49-reliefs-and-deductions.md` | 44, 45-49 | PR 7/2025, Nota Penerangan Part 2, reliefs files, PR 1/2022 |
| `section-110-51-tax-credits-and-mtd.md` | 51, 107A, 109, 110, 132-133 | PR 3/2023, Nota Penerangan Part 1, Explanatory Notes Part 3 |
| `sections-77-82-112-120-filing-and-penalties.md` | 77, 82, 89, 112-121 | FAQ files, filing programme, e-invoicing compliance |
| `schedules-1-3-6-rates-allowances-exemptions.md` | Schedules 1, 3, 6 | PR 3/2023, schedule-3-rates-table, PR 5/2019 |

### Phase 3: LHDN General Content

**5 files created** in `lhdn-general/` — fetched from LHDN website and synthesized from existing KB:

| File | Content | Source |
|------|---------|--------|
| `mytax-portal-guide.md` | Portal features, e-services, login, mandatory timeline | hasil.gov.my/en/e-services/ |
| `tin-registration-guide.md` | TIN format, e-Daftar, automatic registration, required docs | hasil.gov.my registration pages |
| `lhdn-contact-branches.md` | HQ address, phone numbers, operating hours, contact methods | hasil.gov.my/en/contact-us/ |
| `penalties-offences-summary.md` | Consolidated penalty table (all sections) | Synthesized from KB |
| `record-keeping-audit-process.md` | 7-year rule, audit types, process flow, voluntary disclosure | Synthesized from KB |

### Phase 4: Metadata

**3 metadata files** created in `metadata/`:

| File | Content |
|------|---------|
| `metadata/sources.json` | Registry of 18 sources — 3 budget (fetched), 8 ITA synthesis, 5 LHDN fetched, 2 synthesized |
| `metadata/last-updated.json` | Per-section verification dates and file counts |
| `metadata/changelog.md` | This file |

### Coverage Summary

- **budget/**: 3 files — KPMG, Deloitte, EY Budget 2026 analysis
- **ita-1967/**: 8 files — Synthesized ITA 1967 provisions covering all key Parts and Schedules
- **lhdn-general/**: 5 files — MyTax portal, TIN registration, contact info, penalties summary, record-keeping/audit
- **metadata/**: 3 files — sources.json, last-updated.json, changelog.md

**Totals: 16 markdown files + 3 metadata files = 19 files**
