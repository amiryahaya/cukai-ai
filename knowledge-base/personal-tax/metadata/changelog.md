# Personal Tax Knowledge Base Changelog

> Path: `knowledge-base/personal-tax/`

## 2026-03-02 — Initial Knowledge Base Collection

### Phase 1: LHDN Official HTML Pages

**12 files created** from ~15 LHDN pages (hasil.gov.my):

| Directory | File | Source Page(s) |
|-----------|------|---------------|
| `filing/` | `overview-individual-tax.md` | /en/individual/ |
| `filing/` | `intro-individual-income-tax.md` | what-is-income-tax, who-is-taxable, when-is-taxable |
| `filing/` | `how-to-file.md` | how-to-file-your-tax, how-to-submit-your-itrf |
| `filing/` | `residence-status.md` | section-7-ita-1967 |
| `filing/` | `itrf-deadlines.md` | itrf-deadlines |
| `filing/` | `type-of-assessment.md` | type-of-assessment |
| `filing/` | `faq-individual.md` | frequently-asked-question-individual (61 Q&As) |
| `rates-schedules/` | `tax-rates-resident.md` | tax-rate |
| `rates-schedules/` | `tax-rates-non-resident.md` | non-resident |
| `rates-schedules/` | `rebates.md` | rebates |
| `reliefs/` | `reliefs-overview-ya2025.md` | tax-reliefs (YA 2024 & 2025 tables) |
| `reliefs/` | `donations-gifts.md` | donations-gifts |

### Phase 2: LHDN PDF Processing

**5 files created** from 4 PDFs (downloaded to `source-pdfs/`):

| PDF | Pages | Output File(s) |
|-----|-------|----------------|
| Tax Relief Flyer YA 2025 (18.5MB) | 1 (infographic) | `reliefs/reliefs-detailed-ya2025.md` |
| RF Filing Programme 2025 (403KB) | 8 | `filing/filing-programme-2025.md` |
| Nota Penerangan BE 2024 (935KB) | 34 | `filing/nota-penerangan-be2024-part1-income.md`, `filing/nota-penerangan-be2024-part2-reliefs.md` |
| Borang BE 2024 (604KB) | 5 | `filing/borang-be-2024-field-reference.md` |

### Phase 3: Public Rulings

**5 files created** in `public-rulings/` from 5 Public Ruling PDFs:

| Ruling | Title | Output |
|--------|-------|--------|
| PR 7/2025 | Gifts/Contributions & Allowable Deductions | `pr-07-2025-gifts-contributions.md` |
| PR 5/2022 | Computation of Total Income & Chargeable Income | `pr-05-2022-total-income-computation.md` |
| PR 3/2023 | Computation of Income Tax & Tax Payable | `pr-03-2023-income-tax-computation.md` |
| PR 11/2017 | Residence Status of Individuals | `pr-11-2017-residence-status.md` |
| PR 5/2019 | Perquisites from Employment | `pr-05-2019-perquisites-employment.md` |

### Phase 4: Third-Party Explainers

**5 files created** in `third-party/`:

| Source | Output |
|--------|--------|
| PwC — Taxes on Personal Income | `pwc-personal-income.md` |
| PwC — Deductions | `pwc-deductions.md` |
| PwC — Income Determination | `pwc-income-determination.md` |
| PwC — Tax Administration | `pwc-tax-administration.md` |
| RinggitPlus Tax Guide 2025 (YA 2024) | `ringgitplus-tax-guide-2025.md` |

### Phase 5: Budget 2026 Changes

**4 files created** in `shared/budget/` and `rates-schedules/`:

| Source | Output |
|--------|--------|
| KPMG Budget 2026 | `shared/budget/kpmg-budget-2026.md` |
| Deloitte Budget 2026 | `shared/budget/deloitte-budget-2026.md` |
| EY Budget 2026 | `shared/budget/ey-budget-2026.md` |
| Personal tax summary | `rates-schedules/budget-2026-personal-tax-changes.md` |

### Phase 6: Metadata Finalization

**3 metadata files** finalized:

| File | Content |
|------|---------|
| `metadata/sources.json` | Registry of 32 sources — all statuses set to "fetched" |
| `metadata/last-updated.json` | Per-section verification dates and file counts |
| `metadata/changelog.md` | This file |

### Coverage Summary

- **filing/**: 11 files — overview, intro, how-to-file, residence status, deadlines, assessment types, FAQ (61 Q&As), filing programme, Nota Penerangan (2 parts), Borang BE reference
- **rates-schedules/**: 4 files — resident rates, non-resident rates, rebates, Budget 2026 summary
- **reliefs/**: 3 files — overview YA 2024/2025, detailed flyer YA 2025, donations/gifts
- **public-rulings/**: 5 files — PR 7/2025, PR 5/2022, PR 3/2023, PR 11/2017, PR 5/2019
- **third-party/**: 5 files — PwC (4), RinggitPlus (1)
- **source-pdfs/**: 9 PDFs — 4 LHDN PDFs + 5 Public Ruling PDFs
- **metadata/**: 3 files — sources.json, last-updated.json, changelog.md
- **shared/budget/**: 3 files — KPMG, Deloitte, EY Budget 2026 analysis

**Totals: 31 markdown files + 3 metadata files + 9 source PDFs = 43 files** (+ 3 budget files in shared/)
