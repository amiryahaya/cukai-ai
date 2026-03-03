# Business Tax Knowledge Base Changelog

> Path: `knowledge-base/business-tax/`

## 2026-03-02 — Initial Knowledge Base Collection

### Phase 1: LHDN Official HTML Pages

**5 files created** from LHDN official web pages (hasil.gov.my):

| Directory | File | Content |
|-----------|------|---------|
| `filing/` | `overview-business-tax.md` | Business tax hub: Form B overview, filing deadlines (30 Jun/15 Jul), record keeping |
| `filing/` | `faq-company.md` | 35 FAQs covering business income, capital allowances, pioneer status, transfer pricing |
| `filing/` | `digital-business-registration.md` | Digital business obligations, 14 covered sectors, allowable expenses for digital businesses |
| `filing/` | `company-tax-rates.md` | SME rates (15%/17%/24% tiered), standard 24%, non-resident rates, CP204 |
| `filing/` | `non-resident-company-overview.md` | Non-resident WHT rates, Section 4A special income, REIT distributions |

### Phase 2: LHDN PDF Processing

**6 files created** from 3 PDFs (downloaded to `source-pdfs/`):

| PDF | Pages | Output File(s) |
|-----|-------|---------------|
| Explanatory Notes B 2024 | ~36 | `filing/explanatory-notes-b2024-part1-business-income.md` (Parts A–F, D6a/D6b) |
| | | `filing/explanatory-notes-b2024-part2-reliefs.md` (Parts G + H — shared with Form BE) |
| | | `filing/explanatory-notes-b2024-part3-computation.md` (Working sheets, tax schedule, worked example) |
| | | `filing/borang-b-2024-field-reference.md` (All 7 parts, 34 items in Part B) |
| Allowable & Non-Allowable Expenses | ~20 | `income-computation/allowable-non-allowable-expenses.md` (S.33/S.39 rules) |
| Schedule 3 ITA 1967 | ~65 | `capital-allowances/schedule-3-rates-table.md` (Full CA rates, motor vehicle caps) |

### Phase 3: Public Rulings

**6 files created** from 6 PDFs (all downloaded to `source-pdfs/`):

| Ruling | File | Key Content |
|--------|------|-------------|
| PR 6/2022 | `pr-06-2022-accelerated-capital-allowance.md` | 11 ACA categories, ICT equipment, automation, COVID stimulus |
| PR 12/2014 | `pr-12-2014-qualifying-plant-machinery-pt1.md` | What qualifies as "plant", Functional/Premise tests, 3 CA rate tiers |
| PR 6/2015 | `pr-06-2015-qualifying-plant-machinery-pt2.md` | QE computation, 10% incidental rule, vehicle caps, hire purchase, second-hand assets |
| PR 3/2021 | `pr-03-2021-small-value-assets.md` | RM2,000 threshold, SMC unlimited vs non-SMC RM20,000 cap, related company rules |
| PR 12/2018 | `pr-12-2018-rental-income.md` | Business vs non-business rental classification, comprehensive maintenance test, 2-year vacancy rule |
| PR 1/2022 | `pr-01-2022-unabsorbed-business-losses.md` | 10-year carry-forward limit, FIFO rule, shareholding test, pre-YA 2019 transitional provision |

### Phase 4: Third-Party Explainers

**5 files created** from third-party web sources:

| Source | File | Content |
|--------|------|---------|
| PwC Tax Summaries | `pwc-corporate-income-tax.md` | Corporate rates, SME tiered rates, QDMTT 15% |
| PwC Tax Summaries | `pwc-corporate-deductions.md` | CA rates, loss carry-forward (7 years for companies), ESR, group relief |
| ClearTax | `cleartax-capital-allowance.md` | Detailed CA rates by asset type, worked computation example |
| ClearTax | `cleartax-form-b-guide.md` | Who files Form B, 7-step e-Filing walkthrough, CP500, penalties |
| RinggitPlus | `ringgitplus-side-business-tax.md` | Freelancer/gig worker guide, RM37,333 threshold, home office expenses |

### Phase 5: Synthesized Content

**3 files created** consolidating content from Phases 1–4:

| File | Directory | Content |
|------|-----------|---------|
| `business-income-computation-guide.md` | `income-computation/` | Step-by-step: gross income → allowable deductions → adjusted income → CA → statutory income → aggregate income → tax payable. Includes worked example. |
| `capital-allowance-quick-reference.md` | `capital-allowances/` | Consolidated CA rates from Schedule 3 + all PRs. Decision tree for rate selection. Motor vehicle caps. Small value asset rules. |
| `form-b-vs-form-be-differences.md` | `filing/` | Side-by-side field comparison, computation flow, filing deadlines, working sheets, advance tax payments. |

### Phase 6: Metadata

**3 files created:**

| File | Content |
|------|---------|
| `metadata/sources.json` | Registry of all 19 sources with URLs, types, fetch status |
| `metadata/last-updated.json` | Per-section verification dates and file counts |
| `metadata/changelog.md` | This file — phase-by-phase creation log |

### Summary

| Directory | Markdown | PDFs | Total |
|-----------|----------|------|-------|
| filing/ | 10 | — | 10 |
| income-computation/ | 2 | — | 2 |
| capital-allowances/ | 2 | — | 2 |
| public-rulings/ | 6 | — | 6 |
| third-party/ | 5 | — | 5 |
| source-pdfs/ | — | 9 | 9 |
| metadata/ | 3 | — | 3 |
| **TOTAL** | **28** | **9** | **37** |
