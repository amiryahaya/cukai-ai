# e-Invoicing Knowledge Base Changelog

> Path: `knowledge-base/e-invoicing/` (moved from `e-invoicing-kb/` on 2026-03-02)

## 2026-03-02 — Restructured into Multi-Domain Layout

### Changed
- Moved `e-invoicing-kb/` → `knowledge-base/e-invoicing/`
- New top-level `knowledge-base/` with three domains: `e-invoicing/`, `personal-tax/`, `business-tax/` + `shared/`
- All 110 e-invoicing files preserved unchanged

---

## 2026-03-02 — SDK Sample XML/JSON Templates Downloaded

### Added
- **sdk-samples/signed/**: 2 files — Signed document examples (XML with XAdES, JSON with digital signature)
- **sdk-samples/postman/**: 3 files — Postman collection + PROD and SANDBOX environment configs
- **sdk-samples/payloads/**: 44 files — All 8 document types in XML + JSON, versions 1.0 + 1.1
- **sdk-samples/README.md**: Index and documentation for all sample files

### Files Downloaded
- 49 total files from sdk.myinvois.hasil.gov.my
- Covers: Invoice (4 variants), Credit Note, Debit Note, Refund Note, Self-Billed Invoice, Self-Billed Credit, Self-Billed Debit, Self-Billed Refund
- Each document type available in XML and JSON for both v1.0 and v1.1

### Notes
- Self-billed credit/debit/refund note filenames use shortened form (e.g., `Self-Billed-Credit-Sample` not `Self-Billed-Credit-Note-Sample`)
- 12 files initially returned 301 redirects due to incorrect filenames — corrected and re-downloaded
- Invoice samples include extra variants: ForeignCurrency, MultiLineItem, Consolidated

---

## 2026-03-02 — Third-Party Explainer Pages

### Added
- **11-third-party-explainers/**: 6 files from 5 third-party sources + 1 Big 4 firm

### Sources Fetched
| Source | URL | Status | Notes |
|--------|-----|--------|-------|
| ClearTax MY | cleartax.com/my/en/e-invoicing-malaysia | Fetched | Comprehensive overview, penalties, tax incentives |
| YYC Advisors | yycadvisors.com | Fetched | Consolidated invoice restrictions, self-billed scenarios, AR/AP impact |
| JomeInvoice | jomeinvoice.my | Fetched | 59 FAQs across 5 parts |
| Flick Network | flick.network | Fetched | B2B/B2G focus, 7-year record retention, ERP integration |
| Axxis Consulting | axxis-consulting.com | Fetched | Phase 4 SME focus, RM10K consolidation rule, compliance methods comparison |
| PwC Malaysia | pwc.com/my | Fetched | Big 4 guide, middleware integration option, training programs, Phase 5 mention |
| BDO Malaysia | bdo.my | 403 Blocked | Access denied by server |
| VATUpdate | vatupdate.com | Failed | JS-heavy page, no content extracted |

### Key Third-Party Insights Not in Official Sources
- **Consolidated invoice prohibited industries** (YYC): 10 specific categories including automotive, aviation, luxury goods, construction, betting/gaming, telecom, electricity
- **RM10,000 consolidation rule** (Axxis, ClearTax): Transactions >RM10K require individual e-invoices effective Jan 2026
- **Phase 5 mention** (PwC): Jul 1, 2026 for businesses up to RM1M — differs from official LHDN 4-phase structure
- **Compliance methods comparison table** (Axxis): Portal vs API Middleware vs ERP by cost/automation/risk
- **Tax incentives detail** (ClearTax): RM50K annual deduction (2024–2027) + 2-year ACA for ICT equipment
- **Penalties specifics** (ClearTax, JomeInvoice): Section 120(1)(d) ITA 1967, RM200–RM20K fine or 6 months imprisonment
- **7-year record retention** (Flick): Required from end of applicable assessment year

---

## 2026-03-02 — LHDN PDF Processing (3 Documents)

### Added
- **01-overview/**: Exemptions (5 categories of exempted persons, 8 types of exempt transactions), General FAQ (Q1–Q17 with worked examples)
- **03-data-requirements/**: 55 mandatory fields reference (8 categories, conditional mandatoriness), Currency and exchange rates rules
- **04-submission-process/**: API integration overview (8-step workflow, 3 transmission methods), MyInvois Portal manual entry (9-step workflow), UID and QR code generation, Scope and process FAQ (Q18–Q88, 71 Q&As)
- **05-business-scenarios/**: B2B standard sale (Table 3.6, 9 per-transaction activities), B2C retail sale (4 issuance methods, consolidated e-invoices, Examples 1–5), Cross-border export, Cross-border import (self-billed, Table 10.1), Agent/dealer commission, Self-billed invoice scenarios (9 scenarios, Tables 8.1–8.3, Examples 11–20), E-commerce marketplace (3-way flow, Tables 14.1–14.3), Statements/periodic billing, Disbursement/reimbursement, Employment perquisites, Profit distribution/dividends, Foreign income
- **07-msme-specific/**: MSME FAQ (Q89–Q102, 14 Q&As with turnover calculation examples)
- **10-compliance-operations/**: Data security and privacy, Interim relaxation period (Table 16.1, items a–d), Interim relaxation FAQ (Q103–Q112), Systems security and privacy FAQ (Q113–Q126, system uptime 99.97%)

### Sources Processed
- **IRBM e-Invoice Guideline v4.6** (57 pages) → 6 KB files created
- **IRBM e-Invoice Specific Guideline v4.6** (132+ pages) → 14 KB files created
- **LHDNM e-Invoice General FAQs** (41 pages, 126 Q&As across 5 parts) → 5 KB files created
- Total: 25 new KB files from PDF processing

### Coverage Summary After PDF Processing
- 51 total KB files (48 markdown + 3 metadata JSON)
- All 10 sections now have content except 06-industry-specific/
- 126 official FAQs captured verbatim with worked examples

### Remaining Gaps
- 06-industry-specific/ — still empty (industry-specific scenarios not separately covered in current PDFs)
- SDK sample XML/JSON template files — not yet downloaded
- Third-party explainer pages — not yet fetched

---

## 2026-03-02 — LHDN Official HTML Pages Scrape

### Added
- **01-overview/**: What is e-Invoice, implementation timeline (4 phases + exemption), e-invoice model overview, LHDN resources directory

### Sources Scraped
- 10 LHDN official HTML pages fetched (hasil.gov.my)
- Implementation timeline with all 4 phases and RM1M exemption threshold captured
- Two transmission mechanisms documented (Portal vs API)
- Complete resources directory compiled with all official URLs

### Observations
- Most LHDN pages are navigation hubs — actual detailed content lives in downloadable PDFs
- Benefits page content is in an infographic image, not extractable as text
- Events page shows 200+ active webinar/briefing sessions across Malaysian states (March 2026)
- FAQ page is a directory pointing to PDF downloads and SDK FAQ

### Resolved in Later Update
- All pending sections populated from LHDN PDF processing (see entry above)

---

## 2026-03-02 — Initial SDK Documentation Scrape

### Added
- **08-technical-integration/**: API overview, authentication, endpoints reference, integration practices, FAQ, release notes
- **04-submission-process/**: Submit documents API, cancellation process, rejection process (72hr), validation rules
- **03-data-requirements/**: Digital signature requirements
- **02-document-types/**: Document types overview (8 types, v1.0/v1.1)
- **09-code-tables/**: All code tables — classification codes, e-invoice types, payment modes, state codes, tax types, unit of measurement
- **metadata/**: Sources registry, last-updated tracker

### Sources Scraped
- 20 SDK HTML pages successfully fetched
- All e-Invoice API endpoints documented
- All code tables captured
- Full FAQ (General, Signature, Postman, Integration) captured

### URL Structure Notes
The SDK site URL structure differs from what was documented in the original research plan:
- Old: `/einvoicingapi/03-get-submission/` → New: `/einvoicingapi/06-get-submission/`
- Old: `/einvoicingapi/04-get-document-details/` → New: `/einvoicingapi/08-get-document-details/`
- Old: `/einvoicingapi/05-search-documents/` → New: `/einvoicingapi/09-search-documents/`
- Old: `/einvoicingapi/06-cancel-document/` → New: `/einvoicingapi/03-cancel-document/`
- Old: `/einvoicingapi/08-reject-document/` → New: `/einvoicingapi/04-reject-document/`
- Old: `/einvoicingapi/01-validate-tin/` → New: `/einvoicingapi/01-validate-taxpayer-tin/`
- Old: `/einvoicingapi/validation-rules/` → New: `/document-validation-rules/`
- Old: `/einvoicingapi/signature/` → New: `/signature/`

### Resolved in Later Update
- All 3 PDFs downloaded and processed (see PDF processing entry above)
- SDK sample XML/JSON template files — still pending
