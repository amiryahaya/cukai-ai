# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**CukaiAI** is a vertical RAG-powered tax assistant for Malaysian individual taxpayers. Users upload tax documents (EA forms, receipts, investment statements), and the system helps them fill out LHDN e-Filing forms — citing specific tax rulings, relief categories, and applicable limits.

**Status:** Knowledge base collection complete for e-invoicing and personal tax domains. Business tax domain pending. Application development not yet started. See `CukaiAI-Planning-Document.md` for product planning and `LHDN-eInvoicing-Research-Plan.md` for the research plan that guided e-invoicing KB collection.

## Planned Architecture

### System Layers

1. **Client Layer:** WhatsApp Bot (primary consumer channel) + Next.js Web App (detailed review/dashboard)
2. **API Gateway:** .NET 10 — auth, rate limiting, routing
3. **Orchestration Layer:** Document Processor, RAG Engine, Form Filler Engine
4. **Data Layer:** PostgreSQL (users, subscriptions, audit), S3-compatible storage with KAZ encryption (documents), Redis (sessions, rate limiting), Qdrant (vector DB for knowledge base)

### Core Components

- **Document Processing Pipeline:** OCR via Claude Vision (EA forms) with fallback to Google Document AI (receipts). Extracts structured fields, validates (e.g., EPF ~11% of gross), stores encrypted in PostgreSQL.
- **RAG Engine:** Vertical knowledge base grounded in LHDN Public Rulings, Income Tax Act 1967, relief schedules, e-Filing form schemas. Uses hybrid search (vector + keyword) in Qdrant. Embeddings via BGE-M3 (multilingual BM/EN) or OpenAI text-embedding-3-small.
- **Form Filler Engine:** Maps extracted data + RAG-validated rules into e-Filing form fields (e-BE, e-B). Generates draft form as JSON — user reviews and submits to LHDN themselves.

### Key Technical Decisions

| Area | Choice |
|------|--------|
| Primary LLM | Claude Sonnet 4.5 API |
| Light tasks LLM | Claude Haiku 4.5 |
| Vector DB | Qdrant (self-hosted, then cloud) |
| Embeddings | BGE-M3 (multilingual) or OpenAI |
| Backend | .NET 10 |
| Database | PostgreSQL |
| Frontend | Next.js (or Blazor) |
| Document storage | Hetzner Object Storage + KAZ encryption |
| WhatsApp API | 360dialog or Twilio |
| Hosting | Hetzner EU (Falkenstein) for MVP |

## Important Constraints

- **No tax filing on behalf of users** — requires Tax Agent license under Section 153 ITA 1967. CukaiAI generates drafts that users review and submit themselves.
- **Position as "tax filing assistant tool"** not "tax advisor" — include disclaimers on all outputs.
- **Bilingual support required** — Bahasa Malaysia and English.
- **PDPA compliance** — handling personal financial data requires Malaysian data protection compliance.
- **No custom ML models needed** — RAG + prompting handles all tasks. The knowledge base is the moat, not the model.

## Knowledge Base (`knowledge-base/`)

The RAG knowledge base is organized into three domains plus shared cross-cutting content. Each domain maps to a separate Qdrant collection/namespace for targeted retrieval.

### Top-Level Structure

```
knowledge-base/
├── e-invoicing/        110 files — COMPLETE (collected 2026-03-02)
├── personal-tax/       43 files — COMPLETE (collected 2026-03-02)
│   ├── filing/            (11 files) e-BE form fields, filing deadlines, procedures, FAQ, Nota Penerangan
│   ├── rates-schedules/   (4 files)  Tax rates, brackets, rebates, Budget 2026 changes
│   ├── reliefs/           (3 files)  Tax reliefs with limits (lifestyle, medical, education, etc.)
│   ├── public-rulings/    (5 files)  Public Rulings relevant to individuals
│   ├── third-party/       (5 files)  PwC, RinggitPlus explainers
│   ├── source-pdfs/       (9 files)  LHDN PDFs + Public Ruling PDFs
│   └── metadata/          (3 files)  sources.json, last-updated.json, changelog.md
├── business-tax/       37 files — COMPLETE (collected 2026-03-02)
│   ├── filing/              (10 files) Form B fields, filing deadlines, Explanatory Notes B 2024, company tax rates
│   ├── income-computation/  (2 files)  Allowable expenses, business income computation guide
│   ├── capital-allowances/  (2 files)  Schedule 3 rates, CA quick reference
│   ├── public-rulings/      (6 files)  Business-specific Public Rulings (CA, losses, rental)
│   ├── third-party/         (5 files)  PwC, ClearTax, RinggitPlus explainers
│   ├── source-pdfs/         (9 files)  LHDN PDFs + Public Ruling PDFs
│   └── metadata/            (3 files)  sources.json, last-updated.json, changelog.md
└── shared/             19 files — COMPLETE (collected 2026-03-02)
    ├── ita-1967/           (8 files)  Synthesized ITA 1967 provisions cross-referenced from all PRs
    ├── budget/             (3 files)  KPMG, Deloitte, EY Budget 2026 analysis
    ├── lhdn-general/       (5 files)  MyTax portal, TIN registration, contact info, penalties, audit
    └── metadata/           (3 files)  sources.json, last-updated.json, changelog.md
```

### RAG Retrieval Strategy

- Query about **e-invoicing** → search `e-invoicing/` only
- Query about **personal tax relief** → search `personal-tax/` + `shared/`
- Query about **business deductions** → search `business-tax/` + `shared/`
- Ambiguous query → search all domains with re-ranking

---

## e-Invoicing Domain (`knowledge-base/e-invoicing/`)

110 files collected from official LHDN sources, SDK documentation, LHDN PDFs, and third-party explainers. All content last verified 2026-03-02.

### Directory Structure

```
e-invoicing/
├── 01-overview/                  (6 files)  What is e-invoice, timeline, model, exemptions, resources, general FAQ
├── 02-document-types/            (1 file)   8 document types (Invoice, CN, DN, RN + self-billed variants), v1.0/v1.1
├── 03-data-requirements/         (3 files)  55 mandatory fields, digital signature (XAdES/SHA-256), currency rules
├── 04-submission-process/        (8 files)  Submit API, cancel, reject (72hr), validation rules, portal manual, FAQ
├── 05-business-scenarios/       (12 files)  B2B, B2C, cross-border, self-billed (9 scenarios), e-commerce, agents, etc.
├── 06-industry-specific/         (empty)    Content covered within 05-business-scenarios
├── 07-msme-specific/             (1 file)   MSME FAQ (Q89-Q102), RM1M exemption, turnover rules
├── 08-technical-integration/     (6 files)  API overview, auth (OAuth 2.0), endpoints, integration practices, SDK FAQ
├── 09-code-tables/               (7 files)  Classification, e-invoice types, payment modes, states, tax types, UOM
├── 10-compliance-operations/     (4 files)  Data security, interim relaxation period + FAQ, systems/security FAQ
├── 11-third-party-explainers/    (6 files)  ClearTax, YYC, JomeInvoice, Flick, Axxis, PwC
├── metadata/                     (3 files)  sources.json, last-updated.json, changelog.md
├── sdk-samples/                 (50 files)  README + sample payloads, signed docs, Postman collection
│   ├── payloads/                (44 files)  All 8 doc types x 2 versions x 2 formats (XML + JSON)
│   ├── postman/                  (3 files)  API collection + PROD/SANDBOX environments
│   └── signed/                   (2 files)  XAdES-signed invoice samples (XML + JSON)
└── source-pdfs/                  (3 files)  Guideline v4.6, Specific Guideline v4.6, General FAQs
```

### Sources Collected

| Source | Type | Files | Authority |
|--------|------|-------|-----------|
| MyInvois SDK site (20 pages) | HTML | Sections 02–04, 08–09 | Primary |
| LHDN official site (10 pages) | HTML | Section 01 | Primary |
| IRBM e-Invoice Guideline v4.6 (57pp) | PDF | Sections 01, 03, 04, 10 | Primary |
| IRBM Specific Guideline v4.6 (132pp) | PDF | Sections 03, 05 | Primary |
| LHDNM General FAQs (41pp, 126 Q&As) | PDF | Sections 01, 04, 07, 10 | Primary |
| SDK sample templates | XML/JSON | sdk-samples/ | Primary |
| 6 third-party explainers | HTML | Section 11 | Reference only |

### Key Facts for RAG Context

- **Implementation**: 4 phases by annual turnover (Phase 1: Aug 2024 >RM100M → Phase 4: Jan 2026 >RM1M)
- **Exemption threshold**: RM1 million annual turnover (once mandated, must continue even if revenue drops)
- **Document formats**: UBL 2.1 XML or JSON, validated via MyInvois API or Portal
- **API limits**: 5MB per request, 100 documents per batch, 300KB per document
- **Modification window**: 72 hours for cancellation/rejection after validation
- **Penalties**: Section 120(1)(d) ITA 1967 — RM200–RM20,000 fine or up to 6 months imprisonment per instance
- **Consolidated invoices**: Prohibited for transactions >RM10,000 (effective Jan 2026) and 10 specific industries
- **126 official FAQs** captured verbatim across 5 parts (Q1–Q126)
- **Self-billed scenarios**: 9 types including foreign suppliers, dividends, e-commerce, agents
- **Digital signature**: XAdES with SHA-256/RSA, IRBM-issued certificates (3-year validity)

### Metadata & Freshness

- `metadata/sources.json` — Registry of all 38 sources with fetch status and URLs
- `metadata/last-updated.json` — Per-section verification dates
- `metadata/changelog.md` — Chronological log of all KB updates
- All third-party files marked with `Authority: Third-party` headers — not primary authority

---

## Personal Tax Domain (`knowledge-base/personal-tax/`)

43 files collected from LHDN official sources, Public Rulings, LHDN PDFs, and third-party explainers. All content last verified 2026-03-02. Covers Form BE (e-BE) for resident individuals without business income.

### Directory Structure

```
personal-tax/
├── filing/                      (11 files) Overview, intro, how-to-file, residence status, deadlines,
│                                           assessment types, FAQ (61 Q&As), filing programme,
│                                           Nota Penerangan (2 parts), Borang BE field reference
├── rates-schedules/              (4 files) Resident rates (YA 2022–2025), non-resident rates, rebates,
│                                           Budget 2026 personal tax changes
├── reliefs/                      (3 files) Relief overview YA 2024/2025, detailed YA 2025 flyer,
│                                           donations/gifts deductions
├── public-rulings/               (5 files) PR 7/2025, PR 5/2022, PR 3/2023, PR 11/2017, PR 5/2019
├── third-party/                  (5 files) PwC (4 pages), RinggitPlus tax guide
├── source-pdfs/                  (9 files) 4 LHDN PDFs + 5 Public Ruling PDFs
└── metadata/                     (3 files) sources.json, last-updated.json, changelog.md
```

### Sources Collected

| Source | Type | Files | Authority |
|--------|------|-------|-----------|
| LHDN official site (~15 pages) | HTML | Sections filing, rates-schedules, reliefs | Primary |
| Tax Relief Flyer YA 2025 (1p) | PDF | `reliefs/reliefs-detailed-ya2025.md` | Primary |
| Filing Programme 2025 (8pp) | PDF | `filing/filing-programme-2025.md` | Primary |
| Nota Penerangan BE 2024 (34pp) | PDF | `filing/nota-penerangan-be2024-part1-income.md`, `...-part2-reliefs.md` | Primary |
| Borang BE 2024 (5pp) | PDF | `filing/borang-be-2024-field-reference.md` | Primary |
| 5 Public Rulings | PDF | `public-rulings/` | Primary |
| PwC Tax Summaries (4 pages) | HTML | `third-party/` | Reference only |
| RinggitPlus Tax Guide | HTML | `third-party/` | Reference only |
| Budget 2026 (KPMG, Deloitte, EY) | HTML | `shared/budget/` + `rates-schedules/` | Reference only |

### Key Facts for RAG Context

- **Primary form**: e-BE (CP4B) — resident individuals without business income, filed under Section 77 ITA 1967
- **Tax rates**: Progressive 0%–30% across 10 brackets (YA 2023–2025); non-resident flat 30%
- **Filing deadline**: 30 April (manual/payment) or 15 May (e-Filing) for Form BE
- **22 relief categories** (G1–G22) totaling up to ~RM97,000+ depending on circumstances
- **Key reliefs**: Individual RM9,000, parents medical RM8,000, education RM7,000, lifestyle RM2,500, EPF+insurance RM7,000, medical RM10,000 combined
- **Rebates**: RM400 self + RM400 spouse (if chargeable income <RM35,000) + zakat/fitrah
- **Residence status**: Section 7 ITA 1967 — 182-day rule with 4 qualifying conditions
- **Assessment types**: Self assessment, separate assessment, joint assessment (spouse election)
- **61 official FAQs** captured from LHDN individual FAQ page
- **Nota Penerangan BE 2024**: Official line-by-line e-BE form guide with worked examples — highest-value document for form-filling RAG
- **Record keeping**: 7 years from end of year return form was submitted
- **Budget 2026**: 7 relief expansions pending gazette (lifestyle +RM500, childcare +RM1,000, medical +RM2,000, etc.)

### Public Rulings Covered

| Ruling | Topic | RAG Use |
|--------|-------|---------|
| PR 7/2025 | Gifts/Contributions & Deductions | Donation limits (F1–F7), approved institutions |
| PR 5/2022 | Total Income & Chargeable Income | 6-step computation chain, basis period rules |
| PR 3/2023 | Income Tax & Tax Payable | Rate application, rebates, final tax computation |
| PR 11/2017 | Residence Status | 182-day rule, temporary absence, decision flowchart |
| PR 5/2019 | Perquisites from Employment | BIK, VOLA 30% rule, exempt perquisites, EA mapping |

### Metadata & Freshness

- `metadata/sources.json` — Registry of 32 sources, all fetched
- `metadata/last-updated.json` — Per-section verification dates and file counts
- `metadata/changelog.md` — Chronological log of all KB updates
- All third-party files marked with `Authority: Third-party` headers — not primary authority
- YA 2025 versions of Nota Penerangan/Borang BE not yet published by LHDN — using YA 2024 as base with known YA 2025 changes annotated

---

## Business Tax Domain (`knowledge-base/business-tax/`)

37 files collected from LHDN official sources, Public Rulings, LHDN PDFs, and third-party explainers. All content last verified 2026-03-02. Covers Form B (e-B) for resident individuals with business income — sole proprietors, freelancers, gig workers, and partners. Company tax (Form C) is secondary reference.

### Directory Structure

```
business-tax/
├── filing/                      (10 files) Overview, company FAQ (35 Q&As), digital business,
│                                           company tax rates, non-resident overview,
│                                           Explanatory Notes B 2024 (3 parts), Borang B field reference,
│                                           Form B vs Form BE differences
├── income-computation/           (2 files) Allowable/non-allowable expenses (S.33/S.39),
│                                           business income computation guide (step-by-step)
├── capital-allowances/           (2 files) Schedule 3 rates table, CA quick reference (consolidated)
├── public-rulings/               (6 files) PR 6/2022, PR 12/2014, PR 6/2015, PR 3/2021,
│                                           PR 12/2018, PR 1/2022
├── third-party/                  (5 files) PwC (2 pages), ClearTax (2 pages), RinggitPlus
├── source-pdfs/                  (9 files) 3 LHDN PDFs + 6 Public Ruling PDFs
└── metadata/                     (3 files) sources.json, last-updated.json, changelog.md
```

### Sources Collected

| Source | Type | Files | Authority |
|--------|------|-------|-----------|
| LHDN official site (~5 pages) | HTML | Section filing | Primary |
| Explanatory Notes B 2024 (36pp) | PDF | `filing/` (3 parts + field reference) | Primary |
| Allowable Expenses Slide (20pp) | PDF | `income-computation/` | Primary |
| Schedule 3 ITA 1967 (65pp) | PDF | `capital-allowances/` | Primary |
| 6 Public Rulings | PDF | `public-rulings/` | Primary |
| PwC Tax Summaries (2 pages) | HTML | `third-party/` | Reference only |
| ClearTax (2 pages) | HTML | `third-party/` | Reference only |
| RinggitPlus Tax Guide | HTML | `third-party/` | Reference only |

### Key Facts for RAG Context

- **Primary form**: e-B (CP4A) — resident individuals with business income, filed under Section 77 ITA 1967
- **Tax rates**: Same individual progressive rates as Form BE (0%–30%) — sole proprietors are NOT taxed at corporate rates
- **Filing deadline**: 30 June (manual) or 15 July (e-Filing) — 2 months later than Form BE
- **Computation chain**: Gross income → Allowable deductions (S.33) → Adjusted income → Capital allowances (Schedule 3) → Statutory business income → Aggregate income → Reliefs → Chargeable income → Tax
- **Capital allowances replace depreciation** — depreciation is never tax deductible
- **Standard CA rates**: ICT 20%+20%, motor vehicles 20%+20%, plant/machinery 20%+14%, furniture 20%+10%
- **Small value assets**: ≤RM2,000 per asset = instant 100% write-off (PR 3/2021). Sole proprietors have no annual cap
- **Motor vehicle cap**: RM50,000 (general), RM100,000 (new vehicle ≤RM150K), no cap for commercial vehicles
- **Entertainment**: 100% for employees, 50% for existing customers/suppliers, 0% for potential customers
- **Business losses**: Current year losses offset all income; carried-forward losses only offset business income, 10-year limit (PR 1/2022)
- **Rental income**: Business source (4(a)) if comprehensive maintenance services provided; non-business source (4(d)) otherwise (PR 12/2018)
- **35 official FAQs** captured from LHDN company FAQ page
- **Reliefs and donations are identical** to Form BE — do NOT duplicate from personal-tax KB

### Public Rulings Covered

| Ruling | Topic | RAG Use |
|--------|-------|---------|
| PR 6/2022 | Accelerated Capital Allowance | 11 ACA categories, ICT equipment, automation, COVID stimulus |
| PR 12/2014 | Qualifying Plant & Machinery (Pt 1) | What qualifies as "plant", Functional/Premise tests |
| PR 6/2015 | Qualifying Plant & Machinery (Pt 2) | QE computation, vehicle caps, hire purchase, incidental costs |
| PR 3/2021 | Small Value Assets | RM2,000 threshold, SMC unlimited vs non-SMC RM20,000 cap |
| PR 12/2018 | Income from Letting of Real Property | Business vs non-business rental, maintenance services test |
| PR 1/2022 | Unabsorbed Business Losses | 10-year carry-forward limit, FIFO rule, shareholding test |

### Overlap with Personal-Tax KB

**Not duplicated** — these already exist in personal-tax/ and are accessible via RAG retrieval:
- Tax reliefs (H1–H22), tax rates, rebates, residence status
- PR 5/2022, PR 3/2023, PR 7/2025, PR 11/2017, PR 5/2019
- Filing Programme 2025 (covers Form B deadlines)
- Budget 2026 changes (in shared/budget/)

### Metadata & Freshness

- `metadata/sources.json` — Registry of 19 sources with fetch status and URLs
- `metadata/last-updated.json` — Per-section verification dates and file counts
- `metadata/changelog.md` — Phase-by-phase creation log
- All third-party files marked with `Authority: Third-party` headers — not primary authority
- YA 2025 versions of Explanatory Notes/Borang B not yet published by LHDN — using YA 2024 as base

---

## Shared Domain (`knowledge-base/shared/`)

19 files providing cross-cutting content used by all domains: ITA 1967 synthesized provisions, Budget 2026 analysis, LHDN general information, and metadata. All content last verified 2026-03-02.

### Directory Structure

```
shared/
├── ita-1967/                     (8 files)  Synthesized ITA 1967 provisions
│   ├── ita-1967-overview-structure.md           Full Act structure + cross-reference map
│   ├── sections-4-5-6-income-sources-and-charge.md    Income classification, charge, rebates
│   ├── section-7-residence-status.md                  182-day rule, 4 qualifying conditions
│   ├── sections-13-22-33-34-39-income-and-deductions.md  Employment income, deductions, S.33/S.39
│   ├── sections-44-46-49-reliefs-and-deductions.md      Donations, reliefs, loss carry-forward
│   ├── section-110-51-tax-credits-and-mtd.md            MTD, WHT, tax credits, DTAs
│   ├── sections-77-82-112-120-filing-and-penalties.md   Filing obligations, penalties, record-keeping
│   └── schedules-1-3-6-rates-allowances-exemptions.md  Tax rates, CA rates, exemptions
├── budget/                       (3 files)  Budget 2026 analysis
│   ├── kpmg-budget-2026.md
│   ├── deloitte-budget-2026.md
│   └── ey-budget-2026.md
├── lhdn-general/                 (5 files)  LHDN general information
│   ├── mytax-portal-guide.md                MyTax portal features, e-services, mandatory timeline
│   ├── tin-registration-guide.md            TIN format, e-Daftar, automatic registration
│   ├── lhdn-contact-branches.md             HQ address, phone numbers, contact methods
│   ├── penalties-offences-summary.md        Consolidated penalty table (all ITA sections)
│   └── record-keeping-audit-process.md      7-year rule, audit types, voluntary disclosure
└── metadata/                     (3 files)  sources.json, last-updated.json, changelog.md
```

### Sources

| Source | Type | Files | Authority |
|--------|------|-------|-----------|
| 11 Public Rulings + Nota Penerangan + Explanatory Notes | Synthesized | 8 (ita-1967/) | Synthesized from primary |
| LHDN official site (hasil.gov.my, ~6 pages) | HTML | 3 (lhdn-general/) | Primary |
| Existing KB content | Synthesized | 2 (lhdn-general/) | Synthesized from primary |
| KPMG, Deloitte, EY Budget 2026 | HTML | 3 (budget/) | Third-party |

### Key Facts for RAG Context

- **ITA 1967 files are synthesized cross-references** — they paraphrase and consolidate provisions from domain-specific PRs and guides, not verbatim copies. Always prefer the domain-specific file for detailed treatment.
- **Cross-reference map** in `ita-1967-overview-structure.md` routes any ITA section query to the correct domain file
- **Penalty reference** in `penalties-offences-summary.md` consolidates all penalty sections (103, 112–120) into one table
- **MyTax portal** is the single entry point for all LHDN digital services (registration, filing, payment, compliance)
- **TIN format:** IG followed by 10 digits for individuals (e.g., IG 10234567080)
- **Automatic TIN registration** for Malaysian citizens/permanent residents aged 18+ via JPN data
- **LHDN contact:** 03-8911 1000 (local), +603-8911 1000 (international), 9 AM–4 PM weekdays
- **Record-keeping:** 7 years from end of year return was submitted
- **Budget 2026** analysis from 3 Big 4 firms — cross-cutting personal, corporate, and indirect tax changes

### Metadata & Freshness

- `metadata/sources.json` — Registry of 18 sources (3 budget fetched, 8 ITA synthesized, 5 LHDN fetched, 2 synthesized)
- `metadata/last-updated.json` — Per-section verification dates and file counts
- `metadata/changelog.md` — Chronological log of all KB additions
- ITA 1967 synthesized files marked with `Authority: Synthesized` headers — cross-referenced against primary LHDN sources but not primary authority themselves
- Budget files marked with `Authority: Third-party` headers
